using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Orchestration.Derivation;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>Generates and exports one brewery for each enriched city.</summary>
public sealed partial class BreweryStage(
    PipelineServices services,
    PipelineStrategies strategies,
    BatchRunner batches,
    Random random,
    ILogger<BreweryStage> logger
)
{
    private const string PlaceholderAddressLine1 = "Address unavailable";

    /// <summary>Runs the brewery batch.</summary>
    /// <param name="users">The exported users. The owner strategy selects each owner from this list.</param>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <paramref name="cities" /> is not empty and <paramref name="users" /> is empty.
    /// </exception>
    public async Task<BreweryStageResult> RunAsync(
        IReadOnlyList<EnrichedCity> cities,
        IReadOnlyList<UserRecord> users,
        CancellationToken cancellationToken
    )
    {
        List<ExportedBrewery> breweries = [];
        BatchCounts counts = await batches.RunAsync(
            "Brewery",
            services.Generator.BrewerySystemPrompt,
            cities.Count,
            batchId => GenerateAsync(cities, users, breweries, batchId, cancellationToken),
            cancellationToken
        );
        return new BreweryStageResult(breweries, counts);
    }

    private async Task<BatchCounts> GenerateAsync(
        IReadOnlyList<EnrichedCity> cities,
        IReadOnlyList<UserRecord> users,
        List<ExportedBrewery> exportedBreweries,
        Guid batchId,
        CancellationToken cancellationToken
    )
    {
        if (cities.Count > 0 && users.Count == 0)
            throw new InvalidOperationException(
                $"Cannot generate breweries for {cities.Count} cities: this run exported no users "
                    + "to own them."
            );

        BreweryBriefSelector briefs = new(random, strategies.FoundedYear, strategies.BreweryType);
        int generated = 0;
        int skipped = 0;

        foreach (EnrichedCity city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            UserRecord owner = strategies.BreweryOwner.SelectOwner(users, generated);
            try
            {
                BreweryBrief brief = briefs.Next();
                ExportedBrewery exported = await batches.RunRequestAsync(
                    batchId,
                    services.Generator.PrepareBrewery(city, brief),
                    async (brewery, requestId) =>
                    {
                        BreweryAddress address = await ResolveAddressAsync(
                            city.City,
                            cancellationToken
                        );
                        int breweryId = await services.Exporter.ProcessBreweryAsync(
                            new BreweryRecord(
                                address,
                                brewery,
                                owner.UserAccountId,
                                requestId,
                                brief.FoundedYear,
                                brief.BreweryType,
                                BreweryWebsite.For(brewery.NameEn)
                            ),
                            cancellationToken
                        );
                        return new ExportedBrewery(breweryId, city.City, brewery);
                    },
                    cancellationToken
                );
                exportedBreweries.Add(exported);
                generated++;
                LogBreweryGenerated(
                    exported.Brewery.NameEn,
                    city.City.CityName,
                    city.City.Country,
                    generated
                );
            }
            catch (Exception exception) when (BatchRunner.IsSkippable(exception))
            {
                skipped++;
                LogBreweryFailed(exception, city.City.CityName, city.City.Country);
            }
        }

        return new BatchCounts(generated, skipped);
    }

    /// <summary>
    ///     Picks a point near the city centre and looks up its address. A failed reverse geocode
    ///     gives a placeholder address, and the run logs a warning.
    /// </summary>
    private async Task<BreweryAddress> ResolveAddressAsync(
        City city,
        CancellationToken cancellationToken
    )
    {
        GeoCoordinates coordinates = CoordinateJitter.WithinRange(
            new GeoCoordinates(city.Longitude, city.Latitude),
            CoordinateJitter.MaxDistanceFromCentreKm,
            random
        );
        AddressLookupResult? geocoded = await services.Addresses.ReverseGeocodeAsync(
            coordinates.Longitude,
            coordinates.Latitude,
            cancellationToken
        );
        if (geocoded is null)
            LogGeocodeMissing(city.CityName, coordinates.Latitude, coordinates.Longitude);

        return new BreweryAddress(
            city,
            coordinates.Longitude,
            coordinates.Latitude,
            geocoded?.AddressLine1 ?? PlaceholderAddressLine1,
            geocoded?.PostalCode ?? string.Empty
        );
    }

    [LoggerMessage(
        LogLevel.Warning,
        "Could not reverse geocode a brewery in {City} ({Latitude}, {Longitude}); "
            + "using a placeholder address"
    )]
    private partial void LogGeocodeMissing(string city, double latitude, double longitude);

    [LoggerMessage(
        LogLevel.Information,
        "Generated brewery {Brewery} for {City} ({Country}) [{Count}]"
    )]
    private partial void LogBreweryGenerated(
        string brewery,
        string city,
        string country,
        int count
    );

    [LoggerMessage(LogLevel.Warning, "Skipping {City} ({Country}): brewery generation failed")]
    private partial void LogBreweryFailed(Exception exception, string city, string country);
}
