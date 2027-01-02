using System.ClientModel;
using System.CommandLine;
using Biergarten.Data;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.Cli;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Biergarten.Pipeline.Orchestration;
using Biergarten.Security;
using Biergarten.Storage;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenAI;
using Spectre.Console;

namespace Biergarten.Pipeline;

internal static partial class Program
{
    private const int ExitSuccess = 0;
    private const int ExitFailure = 1;

    public static async Task<int> Main(string[] args)
    {
        AnsiConsole.MarkupLineInterpolated(
            $"[green]Biergarten Pipeline[/] [dim]v{typeof(Program).Assembly.GetName().Version}[/]"
        );

        RootCommand root = PipelineCommand.Create();
        root.SetAction(RunPipelineAsync);

        return await root.Parse(args).InvokeAsync();
    }

    private static async Task<int> RunPipelineAsync(
        ParseResult parseResult,
        CancellationToken cancellationToken
    )
    {
        (ApplicationOptions? options, string? bindError) = PipelineCommand.Bind(parseResult);

        if (options is null)
        {
            AnsiConsole.MarkupLineInterpolated($"[red]Invalid arguments:[/] {bindError}");
            return ExitFailure;
        }

        string? connectionStringOverride = parseResult.GetValue(PipelineCommand.ConnectionString);

        HostApplicationBuilder builder = Host.CreateApplicationBuilder();
        builder.AddPipelineServices(options, connectionStringOverride);

        using IHost host = builder.Build();

        ILogger logger = host
            .Services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Biergarten.Pipeline");

        LogStartup(logger, options);

        await using IExportService exporter = host.Services.GetRequiredService<IExportService>();

        try
        {
            PipelineOrchestrator orchestrator =
                host.Services.GetRequiredService<PipelineOrchestrator>();

            PipelineResult result = await orchestrator.RunAsync(cancellationToken);

            RenderSummary(result);
            return ExitSuccess;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            LogCancelled(logger);
            return ExitFailure;
        }
        catch (Exception exception)
        {
            LogFailed(logger, exception);
            return ExitFailure;
        }
    }

    private static void LogStartup(ILogger logger, ApplicationOptions options)
    {
        bool mocked = options.Generator.Backend == GeneratorBackend.Mock;

        LogStartupSummary(
            logger,
            options.Generator.Backend,
            mocked ? "none" : options.Generator.ResolvedEndpoint.ToString(),
            mocked ? "none" : options.Generator.Model,
            options.Pipeline.LocationCount,
            options.Pipeline.Seed?.ToString() ?? "random"
        );
    }

    private static void RenderSummary(PipelineResult result) =>
        AnsiConsole.Write(
            new Table()
                .AddColumn("Stage")
                .AddColumn(new TableColumn("Count").RightAligned())
                .AddRow("Cities sampled", result.CitiesSampled.ToString())
                .AddRow("Cities enriched", result.CitiesEnriched.ToString())
                .AddRow("Breweries generated", result.BreweriesGenerated.ToString())
                .AddRow("Users generated", result.UsersGenerated.ToString())
                .AddRow("Beers generated", result.BeersGenerated.ToString())
                .AddRow("Skipped", result.Skipped.ToString())
        );

    extension(HostApplicationBuilder builder)
    {
        /// <summary>Registers the services of the pipeline.</summary>
        /// <remarks>
        ///     The backend in <paramref name="options" /> selects the mock or the real generation,
        ///     enrichment and address services.
        /// </remarks>
        private void AddPipelineServices(
            ApplicationOptions options,
            string? connectionStringOverride
        )
        {
            if (!string.IsNullOrWhiteSpace(connectionStringOverride))
            {
                builder.Configuration.AddInMemoryCollection([
                    new KeyValuePair<string, string?>(
                        "DB_CONNECTION_STRING",
                        connectionStringOverride
                    ),
                ]);
            }

            builder.Logging.ClearProviders();
            builder.Logging.AddSimpleConsole(console =>
            {
                console.SingleLine = true;
                console.TimestampFormat = "HH:mm:ss ";
            });

            builder.AddCommonServices(options);

            if (options.Generator.Backend == GeneratorBackend.Mock)
                builder.AddMockedServices();
            else
                builder.AddGenerationServices(options);

            builder.Services.AddSingleton<IBreweryOwnerStrategy, RoundRobinBreweryOwnerStrategy>();
            // One Random for the run, so a seed makes every selection repeatable.
            builder.Services.AddSingleton(_ =>
                options.Pipeline.Seed is int seed ? new Random(seed) : Random.Shared
            );
            builder.Services.AddSingleton<ICitySamplingStrategy>(
                provider => new RandomCitySamplingStrategy(provider.GetRequiredService<Random>())
            );
            builder.Services.AddSingleton<IUserPersonaStrategy>(
                provider => new RandomUserPersonaStrategy(provider.GetRequiredService<Random>())
            );
            builder.Services.AddSingleton<IBeerStyleStrategy>(
                provider => new RandomBeerStyleStrategy(provider.GetRequiredService<Random>())
            );
            builder.Services.AddSingleton<IFoundedYearStrategy>(
                provider => new RandomFoundedYearStrategy(provider.GetRequiredService<Random>())
            );
            builder.Services.AddSingleton<IBreweryTypeStrategy>(
                provider => new ShuffledBreweryTypeStrategy(provider.GetRequiredService<Random>())
            );
            builder.Services.AddSingleton<PipelineStrategies>();
            builder.Services.AddSingleton<PipelineOrchestrator>();
        }

        private void AddCommonServices(ApplicationOptions options)
        {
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
        }

        private void AddMockedServices()
        {
            builder.Services.AddSingleton<IEnrichmentService, MockEnrichmentService>();
            builder.Services.AddSingleton<IAddressService, MockAddressService>();
            builder.Services.AddSingleton<IDataGenerator, MockDataGenerator>();
        }

        private void AddGenerationServices(ApplicationOptions options)
        {
            builder.Services.AddSingleton(
                new RequestThrottle(TimeSpan.FromSeconds(1), TimeProvider.System)
            );
            builder
                .Services.AddHttpClient(
                    HttpClientNames.RateLimited,
                    client =>
                    {
                        client.DefaultRequestHeaders.Add("Accept", "application/json");
                        client.DefaultRequestHeaders.Add("User-Agent", HttpClientNames.UserAgent);
                    }
                )
                .AddHttpMessageHandler(_ => new RetryHandler(TimeProvider.System))
                .AddHttpMessageHandler(services => new RateLimitingHandler(
                    services.GetRequiredService<RequestThrottle>()
                ));

            builder.Services.AddSingleton(WikipediaCacheOptions.Default);
            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddSingleton<IEnrichmentService, WikipediaEnrichmentService>();
            builder.Services.AddSingleton<IAddressService, NominatimAddressService>();
            builder.Services.AddSingleton<IPromptDirectory>(_ => new PromptDirectory(
                options.Pipeline.PromptDirectory
            ));

            builder.Services.AddSingleton(_ =>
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
    }

    [LoggerMessage(LogLevel.Warning, "Pipeline execution cancelled")]
    private static partial void LogCancelled(ILogger logger);

    [LoggerMessage(LogLevel.Error, "Pipeline execution failed")]
    private static partial void LogFailed(ILogger logger, Exception exception);

    [LoggerMessage(
        LogLevel.Information,
        "Backend {Backend} | endpoint {Endpoint} | model {Model} | {Count} locations | seed {Seed}"
    )]
    private static partial void LogStartupSummary(
        ILogger logger,
        GeneratorBackend backend,
        string endpoint,
        string? model,
        int count,
        string seed
    );
}
