using System.Data.Common;
using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Biergarten.Pipeline.Orchestration.Stages;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>
///     Runs the full pipeline: samples cities, gets their context, generates content and exports
///     the results.
/// </summary>
/// <remarks>
///     If a failure affects one record, the run logs the failure and skips that record. Examples
///     are an absent source, an invalid model reply and a rejected row. If a failure affects all
///     later records, the run stops. Examples are a failure of the chat endpoint, the database or
///     the owner strategy, and a run with no exported users.
/// </remarks>
public sealed partial class PipelineOrchestrator(
    PipelineServices services,
    PipelineStrategies strategies,
    ApplicationOptions options,
    UserStage userStage,
    BreweryStage breweryStage,
    BeerStage beerStage,
    ILogger<PipelineOrchestrator> logger
)
{
    /// <summary>Runs the pipeline and exports beer styles, users, breweries and beers.</summary>
    /// <returns>The numbers of exported and skipped records.</returns>
    public async Task<PipelineResult> RunAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BeerStyle> beerStyles = services.CuratedData.LoadBeerStyles();

        if (beerStyles.Count < options.Pipeline.BeersPerBrewery)
            throw new InvalidOperationException(
                $"--beers-per-brewery is {options.Pipeline.BeersPerBrewery}, but only "
                    + $"{beerStyles.Count} beer styles are available."
            );

        await services.Exporter.InitializeAsync(cancellationToken);
        await services.Exporter.ExportBeerStylesAsync(beerStyles, cancellationToken);

        IReadOnlyList<City> sampled = SampleCities();
        EnrichedCities enrichedCities = await EnrichCitiesAsync(sampled, cancellationToken);
        IReadOnlyList<EnrichedCity> enriched = enrichedCities.Cities;

        // Each city in the sample gets users, also when its enrichment failed. The user prompt
        // does not use the source text.
        UserStageResult users = await userStage.RunAsync(sampled, cancellationToken);
        BreweryStageResult breweries = await breweryStage.RunAsync(
            enriched,
            users.Users,
            cancellationToken
        );
        BatchCounts beers = await beerStage.RunAsync(
            breweries.Breweries,
            beerStyles,
            options.Pipeline.BeersPerBrewery,
            cancellationToken
        );

        await services.Exporter.FinalizeAsync(cancellationToken);

        PipelineResult result = new(
            sampled.Count,
            enriched.Count,
            breweries.Counts.Generated,
            users.Counts.Generated,
            beers.Generated,
            enrichedCities.Skipped + users.Counts.Skipped + breweries.Counts.Skipped,
            beers.Skipped
        );

        LogRunSummary(
            result.BreweriesGenerated,
            result.UsersGenerated,
            result.BeersGenerated,
            result.CitiesEnriched,
            result.CitiesSampled,
            result.Skipped,
            result.BeersSkipped
        );

        return result;
    }

    /// <summary>
    ///     Gets the source context of each city. A city with a failed lookup is logged and skipped.
    /// </summary>
    private async Task<EnrichedCities> EnrichCitiesAsync(
        IReadOnlyList<City> cities,
        CancellationToken cancellationToken
    )
    {
        List<EnrichedCity> enriched = [];
        int skipped = 0;

        foreach (City city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                IReadOnlyList<SourceExtract> context =
                    await services.Enrichment.GetLocationContextAsync(city, cancellationToken);
                enriched.Add(new EnrichedCity(city, context));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                skipped++;
                LogContextLookupFailed(exception, city.CityName, city.Country);
            }
        }

        return new EnrichedCities(enriched, skipped);
    }

    private IReadOnlyList<City> SampleCities()
    {
        IReadOnlyList<City> all = services.CuratedData.LoadCities();
        IReadOnlyList<City> sampled = strategies.CitySampling.Sample(
            all,
            options.Pipeline.LocationCount
        );

        LogSampled(sampled.Count, all.Count);
        return sampled;
    }

    [LoggerMessage(
        LogLevel.Warning,
        "Skipping breweries for {City} ({Country}): context lookup failed"
    )]
    private partial void LogContextLookupFailed(Exception exception, string city, string country);

    [LoggerMessage(
        LogLevel.Information,
        "Generated {Breweries} breweries, {Users} users and {Beers} beers from {Enriched} of "
            + "{Sampled} cities ({Skipped} skipped) and skipped {BeersSkipped} beers"
    )]
    private partial void LogRunSummary(
        int breweries,
        int users,
        int beers,
        int enriched,
        int sampled,
        int skipped,
        int beersSkipped
    );

    [LoggerMessage(LogLevel.Information, "Sampled {Sampled} of {Available} curated cities")]
    private partial void LogSampled(int sampled, int available);
}
