using System.ClientModel;
using Biergarten.Data;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Biergarten.Pipeline.Orchestration;
using Biergarten.Pipeline.Orchestration.Stages;
using Biergarten.Pipeline.Orchestration.Strategies;
using Biergarten.Security;
using Biergarten.Storage;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenAI;

namespace Biergarten.Pipeline.Infrastructure.Hosting;

/// <summary>Registers the services of the pipeline on the host builder.</summary>
internal static class HostApplicationBuilderExtensions
{
    extension(HostApplicationBuilder builder)
    {
        /// <summary>Registers the services of the pipeline.</summary>
        /// <remarks>
        ///     The backend in <paramref name="options" /> selects the mock or the real generation,
        ///     enrichment and address services.
        /// </remarks>
        internal void AddPipelineServices(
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
            builder.Services.AddSingleton<PipelineServices>();
            builder.Services.AddSingleton<BatchRunner>();
            builder.Services.AddSingleton<UserStage>();
            builder.Services.AddSingleton<BreweryStage>();
            builder.Services.AddSingleton<BeerStage>();
            builder.Services.AddSingleton<PipelineStrategies>();
            builder.Services.AddSingleton<PipelineOrchestrator>();
        }

        private void AddCommonServices(ApplicationOptions options)
        {
            builder.Services.AddSingleton(options);
            builder.Services.AddSingleton(TimeProvider.System);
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
}
