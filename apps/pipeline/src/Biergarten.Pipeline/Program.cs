using System.CommandLine;
using Biergarten.Pipeline.Infrastructure.Cli;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Hosting;
using Biergarten.Pipeline.Infrastructure.Options;
using Biergarten.Pipeline.Orchestration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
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
