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
    ICuratedDataService curatedData,
    IEnrichmentService enrichment,
    IDataGenerator generator,
    IAddressService addressService,
    IExportService exporter,
    IUserAccountProvisioner userAccountProvisioner,
    IBreweryOwnerStrategy breweryOwnerStrategy,
    IFoundedYearStrategy foundedYearStrategy,
    IBreweryTypeStrategy breweryTypeStrategy,
    ApplicationOptions options,
    ILogger<PipelineOrchestrator> logger,
    TimeProvider? timeProvider = null,
    Random? random = null
)
{
    private const string PlaceholderAddressLine1 = "Address unavailable";
    private readonly Random _random =
        random ?? (options.Pipeline.Seed is int seed ? new Random(seed) : Random.Shared);
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    /// <summary>Runs the pipeline and exports beer styles, users, breweries and beers.</summary>
    /// <returns>The numbers of exported and skipped records.</returns>
    public async Task<PipelineResult> RunAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BeerStyle> beerStyles = curatedData.LoadBeerStyles();
        if (beerStyles.Count < options.Pipeline.BeersPerBrewery)
            throw new InvalidOperationException(
                $"--beers-per-brewery is {options.Pipeline.BeersPerBrewery}, but only "
                    + $"{beerStyles.Count} beer styles are available."
            );

        await exporter.InitializeAsync(cancellationToken);
        await exporter.ExportBeerStylesAsync(beerStyles, cancellationToken);

        IReadOnlyList<City> sampled = SampleCities();
        List<EnrichedCity> enriched = [];
        int skipped = 0;
        foreach (City city in sampled)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                IReadOnlyList<SourceExtract> context = await enrichment.GetLocationContextAsync(
                    city,
                    cancellationToken
                );
                enriched.Add(new EnrichedCity(city, context));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                skipped++;
                LogContextLookupFailed(exception, city.CityName, city.Country);
            }
        }

        List<UserRecord> exportedUsers = [];
        (int users, int userSkips) = await RunGenerationBatchAsync(
            "User",
            generator.UserSystemPrompt,
            sampled.Count,
            // Each city in the sample gets users, also when its enrichment failed. The user prompt
            // does not use the source text.
            batchId => GenerateUsersAsync(sampled, exportedUsers, batchId, cancellationToken),
            cancellationToken
        );

        List<ExportedBrewery> exportedBreweries = [];
        (int breweries, int brewerySkips) = await RunGenerationBatchAsync(
            "Brewery",
            generator.BrewerySystemPrompt,
            enriched.Count,
            batchId =>
                GenerateBreweriesAsync(
                    enriched,
                    exportedUsers,
                    exportedBreweries,
                    batchId,
                    cancellationToken
                ),
            cancellationToken
        );

        (int beers, int beerSkips) = await RunGenerationBatchAsync(
            "Beer",
            generator.BeerSystemPrompt,
            exportedBreweries.Count * options.Pipeline.BeersPerBrewery,
            batchId =>
                GenerateBeersAsync(exportedBreweries, beerStyles, batchId, cancellationToken),
            cancellationToken
        );

        await exporter.FinalizeAsync(cancellationToken);

        PipelineResult result = new(
            sampled.Count,
            enriched.Count,
            breweries,
            users,
            beers,
            skipped + userSkips + brewerySkips,
            beerSkips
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

    private async Task<(int Generated, int Skipped)> RunGenerationBatchAsync(
        string entityType,
        string? systemPrompt,
        int recordsRequested,
        Func<Guid, Task<(int Generated, int Skipped)>> generate,
        CancellationToken cancellationToken
    )
    {
        Guid batchId = await exporter.BeginGenerationBatchAsync(
            entityType,
            generator.ModelName,
            systemPrompt,
            recordsRequested,
            cancellationToken
        );

        try
        {
            (int generated, int skipped) = await generate(batchId);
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

    /// <summary>
    ///     Saves the request before the model call, so that a failed request keeps its prompt.
    /// </summary>
    /// <remarks>
    ///     The method does not record a database failure on the request, because that write would
    ///     use the same connection.
    /// </remarks>
    private async Task<TResult> RunRequestAsync<T, TResult>(
        Guid batchId,
        GenerationCall<T> call,
        Func<T, Guid, Task<TResult>> export,
        CancellationToken cancellationToken
    )
    {
        Guid requestId = await exporter.BeginGenerationRequestAsync(
            batchId,
            call.UserPrompt,
            cancellationToken
        );
        try
        {
            T generated = await call.RunAsync(cancellationToken);
            return await export(generated, requestId);
        }
        catch (Exception exception)
            when (exception is not (OperationCanceledException or DbException))
        {
            await exporter.FailGenerationRequestAsync(
                requestId,
                exception.Message,
                cancellationToken
            );
            throw;
        }
    }

    /// <summary>
    ///     Returns <see langword="true" /> if the run can skip one record and continue.
    /// </summary>
    /// <remarks>
    ///     All records use the chat endpoint and the database, so a failure of one of them ends the
    ///     run.
    /// </remarks>
    private static bool IsSkippable(Exception exception) =>
        exception is not (OperationCanceledException or GenerationEndpointException or DbException);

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

        LogSampled(sampled.Count, all.Count);
        return sampled;
    }

    private async Task<(int Generated, int Skipped)> GenerateUsersAsync(
        IReadOnlyList<City> cities,
        List<UserRecord> exportedUsers,
        Guid batchId,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<UserPersona> personas = curatedData.LoadPersonas();
        if (personas.Count == 0)
            throw new InvalidDataException("No personas are available for user generation.");

        var forenames = curatedData.LoadForenamesByCountry();
        var surnames = curatedData.LoadSurnamesByCountry();
        IReadOnlyList<ExportedUserIdentity> existing = await exporter.GetUserIdentitiesAsync(
            cancellationToken
        );
        // The database collation is not case-sensitive, so its unique constraints ignore case.
        HashSet<string> usedEmails = new(
            existing.Select(user => user.Email),
            StringComparer.OrdinalIgnoreCase
        );
        HashSet<string> usedUsernames = new(
            existing.Select(user => user.Username),
            StringComparer.OrdinalIgnoreCase
        );
        DateOnly today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        int generated = 0;
        int skipped = 0;

        foreach (City city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SampledName? name = NameSampler.Sample(forenames, surnames, city.Iso31661, _random);
            if (name is null)
            {
                skipped++;
                LogNoNames(city.CityName, city.Country, city.Iso31661);
                continue;
            }

            UserPersona persona = personas[_random.Next(personas.Count)];

            try
            {
                UserRecord record = await RunRequestAsync(
                    batchId,
                    generator.PrepareUser(city, persona, name),
                    async (profile, requestId) =>
                    {
                        profile = profile with
                        {
                            Username = UserIdentity.BuildUsername(profile.Username, usedUsernames),
                        };
                        ProvisionedUserAccount account =
                            await userAccountProvisioner.ProvisionAsync(cancellationToken);
                        UserRecord user = new(
                            city,
                            name,
                            profile,
                            UserIdentity.BuildEmail(name, usedEmails),
                            UserIdentity.GenerateDateOfBirth(_random, today),
                            requestId,
                            account.UserAccountId,
                            account.AvatarPhotoId,
                            account.AvatarKey,
                            account.PasswordHash
                        );
                        await exporter.ProcessUserAsync(user, cancellationToken);
                        return user;
                    },
                    cancellationToken
                );
                exportedUsers.Add(record);
                generated++;
                LogUserGenerated(record.Profile.Username, city.CityName, city.Country, generated);
            }
            catch (Exception exception) when (IsSkippable(exception))
            {
                skipped++;
                LogUserFailed(exception, city.CityName, city.Country);
            }
        }

        return (generated, skipped);
    }

    private async Task<(int Generated, int Skipped)> GenerateBreweriesAsync(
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

        BreweryBriefSelector briefs = new(_random, foundedYearStrategy, breweryTypeStrategy);
        int generated = 0;
        int skipped = 0;

        foreach (EnrichedCity city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            UserRecord owner = breweryOwnerStrategy.SelectOwner(users, generated);
            try
            {
                BreweryBrief brief = briefs.Next();
                ExportedBrewery exported = await RunRequestAsync(
                    batchId,
                    generator.PrepareBrewery(city, brief),
                    async (brewery, requestId) =>
                    {
                        BreweryAddress address = await ResolveAddressAsync(
                            city.City,
                            cancellationToken
                        );
                        int breweryId = await exporter.ProcessBreweryAsync(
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
            catch (Exception exception) when (IsSkippable(exception))
            {
                skipped++;
                LogBreweryFailed(exception, city.City.CityName, city.City.Country);
            }
        }

        return (generated, skipped);
    }

    private async Task<BreweryAddress> ResolveAddressAsync(
        City city,
        CancellationToken cancellationToken
    )
    {
        GeoCoordinates coordinates = CoordinateJitter.WithinRange(
            new GeoCoordinates(city.Longitude, city.Latitude),
            CoordinateJitter.MaxDistanceFromCentreKm,
            _random
        );
        AddressLookupResult? geocoded = await addressService.ReverseGeocodeAsync(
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

    private async Task<(int Generated, int Skipped)> GenerateBeersAsync(
        IReadOnlyList<ExportedBrewery> breweries,
        IReadOnlyList<BeerStyle> styles,
        Guid batchId,
        CancellationToken cancellationToken
    )
    {
        int generated = 0;
        int skipped = 0;

        foreach (ExportedBrewery brewery in breweries)
        {
            IReadOnlyList<BeerStyle> selected = BeerSelectionStrategy.SelectStyles(
                styles,
                options.Pipeline.BeersPerBrewery,
                _random
            );
            List<string> usedNames = [];

            foreach (BeerStyle style in selected)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    GeneratedBeer beer = await RunRequestAsync(
                        batchId,
                        generator.PrepareBeer(brewery, style, usedNames),
                        async (payload, requestId) =>
                        {
                            await exporter.ProcessBeerAsync(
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
                catch (Exception exception) when (IsSkippable(exception))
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

        return (generated, skipped);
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

    [LoggerMessage(
        LogLevel.Warning,
        "Skipping {City} ({Country}): no names available for country {Code}"
    )]
    private partial void LogNoNames(string city, string country, string code);

    [LoggerMessage(
        LogLevel.Information,
        "Generated user {Username} for {City} ({Country}) [{Count}]"
    )]
    private partial void LogUserGenerated(string username, string city, string country, int count);

    [LoggerMessage(LogLevel.Warning, "Skipping {City} ({Country}): user generation failed")]
    private partial void LogUserFailed(Exception exception, string city, string country);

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

    [LoggerMessage(LogLevel.Information, "Generated beer {Beer} ({Style}) for {Brewery} [{Count}]")]
    private partial void LogBeerGenerated(string beer, string style, string brewery, int count);

    [LoggerMessage(
        LogLevel.Warning,
        "Skipping a {Style} beer for {Brewery}: beer generation failed"
    )]
    private partial void LogBeerFailed(Exception exception, string style, string brewery);
}
