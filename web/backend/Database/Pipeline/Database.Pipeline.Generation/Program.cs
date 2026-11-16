using System.ClientModel;
using System.CommandLine;
using Biergarten.Pipeline.Addresses;
using Biergarten.Pipeline.Cli;
using Biergarten.Pipeline.CuratedData;
using Biergarten.Pipeline.Enrichment;
using Biergarten.Pipeline.Export;
using Biergarten.Pipeline.Generation;
using Biergarten.Pipeline.Options;
using Biergarten.Pipeline.Orchestration;
using Database.Connection;
using Features.PhotoUpload.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenAI;
using Shared.Security;
using Spectre.Console;

RootCommand root = PipelineCommand.Create();
root.SetAction(
    async (parseResult, cancellationToken) =>
    {
        (ApplicationOptions? options, string? bindError) = PipelineCommand.Bind(parseResult);
        if (options is null)
        {
            AnsiConsole.MarkupLineInterpolated($"[red]Invalid arguments:[/] {bindError}");
            return 1;
        }
        string? connectionStringOverride = parseResult.GetValue(PipelineCommand.ConnectionString);
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddEnvironmentVariables();
        if (string.IsNullOrWhiteSpace(connectionStringOverride) is false)
            builder.Configuration.AddInMemoryCollection([
                new KeyValuePair<string, string?>("DB_CONNECTION_STRING", connectionStringOverride),
            ]);
        builder.Logging.ClearProviders();
        builder.Logging.AddSimpleConsole(console =>
        {
            console.SingleLine = true;
            console.TimestampFormat = "HH:mm:ss ";
        });
        builder.Services.AddSingleton(options);
        builder.Services.AddSingleton(options.Generator);
        builder.Services.AddSingleton(options.Pipeline);
        builder.Services.AddSingleton<ISqlConnectionFactory, DefaultSqlConnectionFactory>();
        builder.Services.AddSingleton<IExportService>(provider => new SqlServerExportService(
            provider.GetRequiredService<ISqlConnectionFactory>(),
            provider.GetRequiredService<ILogger<SqlServerExportService>>(),
            options.Pipeline.Truncate
        ));
        builder.Services.AddSingleton<ICuratedDataService>(_ => new CuratedJsonDataService(
            CuratedDataFilePaths.Default
        ));
        builder.Services.AddSingleton<IPasswordInfrastructure, Argon2Infrastructure>();
        builder.Services.AddSingleton<IFileStorageProvider>(provider =>
            options.Pipeline.SkipAvatarUpload
                ? new NullFileStorageProvider()
                : new S3FileStorageProvider(provider.GetRequiredService<IConfiguration>())
        );
        builder.Services.AddSingleton<IUserAccountProvisioner, UserAccountProvisioner>();
        if (options.Generator.Backend == GeneratorBackend.Mock)
        {
            builder.Services.AddSingleton<IEnrichmentService, MockEnrichmentService>();
            builder.Services.AddSingleton<IAddressService, MockAddressService>();
            builder.Services.AddSingleton<IDataGenerator, MockDataGenerator>();
        }
        else
        {
            builder
                .Services.AddHttpClient(
                    HttpClientNames.RateLimited,
                    client =>
                    {
                        client.DefaultRequestHeaders.Add("Accept", "application/json");
                        client.DefaultRequestHeaders.Add("User-Agent", HttpClientNames.UserAgent);
                    }
                )
                .AddHttpMessageHandler(() =>
                    new RateLimitingHandler(TimeSpan.FromSeconds(1), TimeProvider.System)
                );
            builder.Services.AddSingleton<IEnrichmentService, WikipediaEnrichmentService>();
            builder.Services.AddSingleton<IAddressService, NominatimAddressService>();
            builder.Services.AddSingleton<IPromptDirectory>(_ => new PromptDirectory(
                options.Pipeline.PromptDirectory
            ));
            builder.Services.AddSingleton<IChatClient>(_ =>
            {
                ApiKeyCredential credential = new(options.Generator.ApiKey ?? "not-required");
                OpenAIClient client = new(
                    credential,
                    new OpenAIClientOptions { Endpoint = options.Generator.ResolvedEndpoint }
                );
                return client.GetChatClient(options.Generator.Model).AsIChatClient();
            });
            builder.Services.AddSingleton<IDataGenerator, ChatClientDataGenerator>();
        }
        builder.Services.AddSingleton<PipelineOrchestrator>();
        using IHost host = builder.Build();
        ILogger logger = host
            .Services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Biergarten.Pipeline");
        bool mocked = options.Generator.Backend == GeneratorBackend.Mock;
        logger.LogInformation(
            "Backend {Backend} | endpoint {Endpoint} | model {Model} | {Count} locations | seed {Seed}",
            options.Generator.Backend,
            mocked ? "none" : options.Generator.ResolvedEndpoint.ToString(),
            mocked ? "none" : options.Generator.Model,
            options.Pipeline.LocationCount,
            options.Pipeline.Seed?.ToString() ?? "random"
        );
        IExportService exporter = host.Services.GetRequiredService<IExportService>();
        try
        {
            PipelineOrchestrator orchestrator =
                host.Services.GetRequiredService<PipelineOrchestrator>();
            PipelineResult result = await orchestrator.RunAsync(cancellationToken);
            Table table = new Table()
                .AddColumn("Stage")
                .AddColumn(new TableColumn("Count").RightAligned());
            table.AddRow("Cities sampled", result.CitiesSampled.ToString());
            table.AddRow("Cities enriched", result.CitiesEnriched.ToString());
            table.AddRow("Breweries generated", result.BreweriesGenerated.ToString());
            table.AddRow("Users generated", result.UsersGenerated.ToString());
            table.AddRow("Skipped", result.Skipped.ToString());
            AnsiConsole.Write(table);
            return 0;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Pipeline execution failed");
            return 1;
        }
        finally
        {
            await exporter.DisposeAsync();
        }
    }
);
return await root.Parse(args).InvokeAsync();
