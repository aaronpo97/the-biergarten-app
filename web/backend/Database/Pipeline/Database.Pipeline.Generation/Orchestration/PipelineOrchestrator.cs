using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>
///     Drives one end-to-end pipeline run: sampling cities, enriching them with context, generating
///     brewery and user content, and exporting the results. City enrichment or generation failures
///     are logged and the city is skipped rather than failing the run.
/// </summary>
public sealed class PipelineOrchestrator(
    ICuratedDataService curatedData,
    IEnrichmentService enrichment,
    IDataGenerator generator,
    IAddressService addressService,
    IExportService exporter,
    IUserAccountProvisioner userAccountProvisioner,
    ApplicationOptions options,
    ILogger<PipelineOrchestrator> logger,
    TimeProvider? timeProvider = null
)
{
    private const string PlaceholderAddressLine1 = "Address unavailable";
    private readonly Random _random = options.Pipeline.Seed is int seed
        ? new Random(seed)
        : Random.Shared;
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    /// <summary>Runs the pipeline to completion, exporting beer styles, generated users, and generated breweries.</summary>
    /// <returns>Counts of what the run produced and skipped.</returns>
    public async Task<PipelineResult> RunAsync(CancellationToken cancellationToken = default)
    {
        await exporter.InitializeAsync(cancellationToken);
        await exporter.ExportBeerStylesAsync(curatedData.LoadBeerStyles(), cancellationToken);

        IReadOnlyList<City> sampled = SampleCities();
        List<EnrichedCity> enriched = [];
        int skipped = 0;
        foreach (City city in sampled)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                string context = await enrichment.GetLocationContextAsync(city, cancellationToken);
                enriched.Add(new EnrichedCity(city, context));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                skipped++;
                logger.LogWarning(
                    exception,
                    "Skipping {City} ({Country}): context lookup failed",
                    city.CityName,
                    city.Country
                );
            }
        }

        (int users, int userSkips) = await RunGenerationBatchAsync(
            "User",
            generator.UserPromptVersion,
            enriched.Count,
            metadata => GenerateUsersAsync(enriched, metadata, cancellationToken),
            cancellationToken
        );

        (int breweries, int brewerySkips) = await RunGenerationBatchAsync(
            "Brewery",
            generator.BreweryPromptVersion,
            enriched.Count,
            metadata => GenerateBreweriesAsync(enriched, metadata, cancellationToken),
            cancellationToken
        );

        await exporter.FinalizeAsync(cancellationToken);

        PipelineResult result = new(
            sampled.Count,
            enriched.Count,
            breweries,
            users,
            skipped + userSkips + brewerySkips
        );

        logger.LogInformation(
            "Generated {Breweries} breweries and {Users} users from {Enriched} of {Sampled} cities "
                + "({Skipped} skipped)",
            result.BreweriesGenerated,
            result.UsersGenerated,
            result.CitiesEnriched,
            result.CitiesSampled,
            result.Skipped
        );

        return result;
    }

    private async Task<(int Generated, int Skipped)> RunGenerationBatchAsync(
        string entityType,
        string promptVersion,
        int recordsRequested,
        Func<GenerationMetadata, Task<(int Generated, int Skipped)>> generate,
        CancellationToken cancellationToken
    )
    {
        Guid batchId = await exporter.BeginGenerationBatchAsync(
            entityType,
            generator.ModelName,
            promptVersion,
            recordsRequested,
            cancellationToken
        );
        GenerationMetadata metadata = new(batchId, generator.ModelName, promptVersion);

        try
        {
            (int generated, int skipped) = await generate(metadata);
            await exporter.CompleteGenerationBatchAsync(
                batchId,
                generated + skipped,
                generated,
                skipped,
                cancellationToken
            );
            return (generated, skipped);
        }
        catch (Exception exception)
        {
            await exporter.FailGenerationBatchAsync(batchId, exception.Message, cancellationToken);
            throw;
        }
    }

    private IReadOnlyList<City> SampleCities()
    {
        IReadOnlyList<City> all = curatedData.LoadCities();
        int count = Math.Min(options.Pipeline.LocationCount, all.Count);
        List<City> pool = [.. all];
        List<City> sampled = new(count);

        for (int index = 0; index < count; index++)
        {
            int pick = _random.Next(pool.Count);
            sampled.Add(pool[pick]);
            pool.RemoveAt(pick);
        }

        logger.LogInformation(
            "Sampled {Sampled} of {Available} curated cities",
            sampled.Count,
            all.Count
        );
        return sampled;
    }

    private async Task<(int Generated, int Skipped)> GenerateUsersAsync(
        IReadOnlyList<EnrichedCity> cities,
        GenerationMetadata metadata,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<UserPersona> personas = curatedData.LoadPersonas();
        if (personas.Count == 0)
            throw new InvalidDataException("No personas are available for user generation.");

        var forenames = curatedData.LoadForenamesByCountry();
        var surnames = curatedData.LoadSurnamesByCountry();
        HashSet<string> usedEmailLocalParts = [];
        HashSet<string> usedUsernames = [];
        DateOnly today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        int generated = 0;
        int skipped = 0;

        foreach (EnrichedCity city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SampledName? name = NameSampler.Sample(
                forenames,
                surnames,
                city.City.Iso31661,
                _random
            );
            if (name is null)
            {
                skipped++;
                logger.LogWarning(
                    "Skipping {City} ({Country}): no names available for country {Code}",
                    city.City.CityName,
                    city.City.Country,
                    city.City.Iso31661
                );
                continue;
            }

            UserPersona persona = personas[_random.Next(personas.Count)];

            try
            {
                GeneratedUser profile = await generator.GenerateUserAsync(
                    city,
                    persona,
                    name,
                    cancellationToken
                );
                profile = profile with
                {
                    Username = UserIdentity.BuildUsername(profile.Username, usedUsernames),
                };
                ProvisionedUserAccount account = await userAccountProvisioner.ProvisionAsync(
                    cancellationToken
                );
                UserRecord record = new(
                    city.City,
                    name,
                    profile,
                    UserIdentity.BuildEmail(name, usedEmailLocalParts),
                    UserIdentity.GenerateDateOfBirth(_random, today),
                    metadata,
                    account.UserAccountId,
                    account.AvatarPhotoId,
                    account.AvatarKey,
                    account.PasswordHash
                );
                await exporter.ProcessUserAsync(record, cancellationToken);
                generated++;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                skipped++;
                logger.LogWarning(
                    exception,
                    "Skipping {City} ({Country}): user generation failed",
                    city.City.CityName,
                    city.City.Country
                );
            }
        }

        return (generated, skipped);
    }

    private async Task<(int Generated, int Skipped)> GenerateBreweriesAsync(
        IReadOnlyList<EnrichedCity> cities,
        GenerationMetadata metadata,
        CancellationToken cancellationToken
    )
    {
        int generated = 0;
        int skipped = 0;

        foreach (EnrichedCity city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                GeneratedBrewery brewery = await generator.GenerateBreweryAsync(
                    city,
                    cancellationToken
                );
                GeoCoordinates coordinates = CoordinateJitter.WithinRange(
                    new GeoCoordinates(city.City.Longitude, city.City.Latitude),
                    CoordinateJitter.MaxDistanceFromCentreKm,
                    _random
                );
                AddressLookupResult? geocoded = await addressService.ReverseGeocodeAsync(
                    coordinates.Longitude,
                    coordinates.Latitude,
                    cancellationToken
                );
                if (geocoded is null)
                    logger.LogWarning(
                        "Could not reverse geocode a brewery in {City} ({Latitude}, {Longitude}); "
                            + "using a placeholder address",
                        city.City.CityName,
                        coordinates.Latitude,
                        coordinates.Longitude
                    );

                BreweryRecord record = new(
                    new BreweryAddress(
                        city.City,
                        coordinates.Longitude,
                        coordinates.Latitude,
                        geocoded?.AddressLine1 ?? PlaceholderAddressLine1,
                        geocoded?.PostalCode ?? string.Empty
                    ),
                    brewery,
                    metadata
                );
                await exporter.ProcessBreweryAsync(record, cancellationToken);
                generated++;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                skipped++;
                logger.LogWarning(
                    exception,
                    "Skipping {City} ({Country}): brewery generation failed",
                    city.City.CityName,
                    city.City.Country
                );
            }
        }

        return (generated, skipped);
    }
}
