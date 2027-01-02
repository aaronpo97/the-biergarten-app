using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Orchestration.Derivation;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>Generates and exports one user for each sampled city.</summary>
public sealed partial class UserStage(
    PipelineServices services,
    PipelineStrategies strategies,
    BatchRunner batches,
    Random random,
    TimeProvider timeProvider,
    ILogger<UserStage> logger
)
{
    /// <summary>Runs the user batch.</summary>
    /// <param name="cities">
    ///     The sampled cities. A city with a failed source lookup is also in this list, because
    ///     the user prompt does not use the source text.
    /// </param>
    /// <exception cref="InvalidDataException">Thrown when no personas are available.</exception>
    public async Task<UserStageResult> RunAsync(
        IReadOnlyList<City> cities,
        CancellationToken cancellationToken
    )
    {
        List<UserRecord> users = [];
        BatchCounts counts = await batches.RunAsync(
            "User",
            services.Generator.UserSystemPrompt,
            cities.Count,
            batchId => GenerateAsync(cities, users, batchId, cancellationToken),
            cancellationToken
        );
        return new UserStageResult(users, counts);
    }

    private async Task<BatchCounts> GenerateAsync(
        IReadOnlyList<City> cities,
        List<UserRecord> exportedUsers,
        Guid batchId,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<UserPersona> personas = services.CuratedData.LoadPersonas();
        if (personas.Count == 0)
            throw new InvalidDataException("No personas are available for user generation.");

        IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> forenames =
            services.CuratedData.LoadForenamesByCountry();
        IReadOnlyDictionary<string, IReadOnlyList<string>> surnames =
            services.CuratedData.LoadSurnamesByCountry();

        IReadOnlyList<ExportedUserIdentity> existing =
            await services.Exporter.GetUserIdentitiesAsync(cancellationToken);

        HashSet<string> usedEmails = new(
            existing.Select(user => user.Email),
            StringComparer.OrdinalIgnoreCase
        );

        HashSet<string> usedUsernames = new(
            existing.Select(user => user.Username),
            StringComparer.OrdinalIgnoreCase
        );

        DateOnly today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        int generated = 0;
        int skipped = 0;

        foreach (City city in cities)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SampledName? name = NameSampler.Sample(forenames, surnames, city.Iso31661, random);
            if (name is null)
            {
                skipped++;
                LogNoNames(city.CityName, city.Country, city.Iso31661);
                continue;
            }

            UserPersona persona = strategies.UserPersona.Select(personas);

            try
            {
                UserRecord record = await batches.RunRequestAsync(
                    batchId,
                    services.Generator.PrepareUser(city, persona, name),
                    async (profile, requestId) =>
                    {
                        profile = profile with
                        {
                            Username = UserIdentity.BuildUsername(profile.Username, usedUsernames),
                        };
                        ProvisionedUserAccount account = await services.UserAccounts.ProvisionAsync(
                            cancellationToken
                        );
                        UserRecord user = new(
                            city,
                            name,
                            profile,
                            UserIdentity.BuildEmail(name, usedEmails),
                            UserIdentity.GenerateDateOfBirth(random, today),
                            requestId,
                            account.UserAccountId,
                            account.AvatarPhotoId,
                            account.AvatarKey,
                            account.PasswordHash
                        );
                        await services.Exporter.ProcessUserAsync(user, cancellationToken);
                        return user;
                    },
                    cancellationToken
                );
                exportedUsers.Add(record);
                generated++;
                LogUserGenerated(record.Profile.Username, city.CityName, city.Country, generated);
            }
            catch (Exception exception) when (BatchRunner.IsSkippable(exception))
            {
                skipped++;
                LogUserFailed(exception, city.CityName, city.Country);
            }
        }

        return new BatchCounts(generated, skipped);
    }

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
}
