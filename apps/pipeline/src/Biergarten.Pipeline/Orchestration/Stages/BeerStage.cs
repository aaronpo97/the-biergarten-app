using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>Generates and exports the beers of each exported brewery.</summary>
public sealed partial class BeerStage(
    PipelineServices services,
    PipelineStrategies strategies,
    BatchRunner batches,
    ILogger<BeerStage> logger
)
{
    /// <summary>Runs the beer batch.</summary>
    /// <param name="beersPerBrewery">The number of beers to generate for each brewery.</param>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when every requested beer fails.
    /// </exception>
    public Task<BatchCounts> RunAsync(
        IReadOnlyList<ExportedBrewery> breweries,
        IReadOnlyList<BeerStyle> styles,
        int beersPerBrewery,
        CancellationToken cancellationToken
    ) =>
        batches.RunAsync(
            "Beer",
            services.Generator.BeerSystemPrompt,
            breweries.Count * beersPerBrewery,
            batchId =>
                GenerateAsync(breweries, styles, beersPerBrewery, batchId, cancellationToken),
            cancellationToken
        );

    private async Task<BatchCounts> GenerateAsync(
        IReadOnlyList<ExportedBrewery> breweries,
        IReadOnlyList<BeerStyle> styles,
        int beersPerBrewery,
        Guid batchId,
        CancellationToken cancellationToken
    )
    {
        int generated = 0;
        int skipped = 0;

        foreach (ExportedBrewery brewery in breweries)
        {
            IReadOnlyList<BeerStyle> selected = strategies.BeerStyle.SelectStyles(
                styles,
                beersPerBrewery
            );
            List<string> usedNames = [];

            foreach (BeerStyle style in selected)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    GeneratedBeer beer = await batches.RunRequestAsync(
                        batchId,
                        services.Generator.PrepareBeer(brewery, style, usedNames),
                        async (payload, requestId) =>
                        {
                            await services.Exporter.ProcessBeerAsync(
                                new BeerRecord(brewery.BreweryId, style, payload, requestId),
                                cancellationToken
                            );
                            return payload;
                        },
                        cancellationToken
                    );
                    usedNames.Add(beer.Name);
                    generated++;
                    LogBeerGenerated(beer.Name, style.StyleName, brewery.Brewery.NameEn, generated);
                }
                catch (Exception exception) when (BatchRunner.IsSkippable(exception))
                {
                    skipped++;
                    LogBeerFailed(exception, style.StyleName, brewery.Brewery.NameEn);
                }
            }
        }

        if (generated == 0 && skipped > 0)
            throw new InvalidOperationException(
                $"Beer generation failed for all {skipped} requested beers. See the warnings above."
            );

        return new BatchCounts(generated, skipped);
    }

    [LoggerMessage(LogLevel.Information, "Generated beer {Beer} ({Style}) for {Brewery} [{Count}]")]
    private partial void LogBeerGenerated(string beer, string style, string brewery, int count);

    [LoggerMessage(
        LogLevel.Warning,
        "Skipping a {Style} beer for {Brewery}: beer generation failed"
    )]
    private partial void LogBeerFailed(Exception exception, string style, string brewery);
}
