using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Biergarten.Data;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Dapper;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Export;

/// <summary>
///     Exports the generated records to the staging database through one connection, which stays
///     open during the run.
/// </summary>
/// <remarks>
///     The service caches the city reference rows, because many breweries and users have the same
///     city.
/// </remarks>
/// <param name="truncateBeforeRun">
///     If the value is <see langword="true" />, <see cref="InitializeAsync" /> deletes all
///     generated data and city reference data before the run. The beer styles and system prompts
///     stay.
/// </param>
public sealed partial class SqlServerExportService(
    ISqlConnectionFactory connectionFactory,
    ILogger<SqlServerExportService> logger,
    bool truncateBeforeRun
) : DapperRepository(connectionFactory), IExportService
{
    private const int StatusPending = 1000;
    private const int StatusRunning = 2000;
    private const int StatusCompleted = 3000;
    private const int StatusFailed = 4000;
    private static readonly BatchStatusSeed[] BatchStatuses =
    [
        new(StatusPending, "Pending", "Batch has been created but generation has not started."),
        new(StatusRunning, "Running", "Generation is actively producing records for this batch."),
        new(StatusCompleted, "Completed", "Generation finished and all records were processed."),
        new(StatusFailed, "Failed", "Generation stopped because of an unrecoverable error."),
    ];
    private readonly Dictionary<CityKey, int> _cityIds = [];
    private DbConnection? _connection;
    private DbConnection Connection =>
        _connection
        ?? throw new InvalidOperationException(
            $"{nameof(InitializeAsync)} must be called before records are processed."
        );

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        DapperConfiguration.EnsureRegistered();
        _connection = await CreateConnection(cancellationToken);
        await EnsureGenerationBatchStatusesSeededAsync(cancellationToken);
        if (truncateBeforeRun is false)
            return;

        LogClearing();
        await ClearAsync(cancellationToken);
        _cityIds.Clear();
    }

    /// <inheritdoc />
    public async Task ExportBeerStylesAsync(
        IReadOnlyList<BeerStyle> styles,
        CancellationToken cancellationToken = default
    )
    {
        if (styles.Count == 0)
            return;
        const string upsert = """
            IF NOT EXISTS (SELECT 1 FROM [Reference].[BeerStyle] WHERE [StyleName] = @StyleName)
                INSERT INTO [Reference].[BeerStyle]
                    ([StyleName], [Description], [WikipediaLink], [MinAbv], [MaxAbv], [MinIbu], [MaxIbu])
                VALUES
                    (@StyleName, @Description, @WikipediaLink, @MinAbv, @MaxAbv, @MinIbu, @MaxIbu);
            """;
        await Connection.ExecuteAsync(
            new CommandDefinition(upsert, styles, cancellationToken: cancellationToken)
        );
    }

    /// <inheritdoc />
    public async Task<Guid> BeginGenerationBatchAsync(
        string entityType,
        string model,
        string? systemPrompt,
        int recordsRequested,
        CancellationToken cancellationToken = default
    )
    {
        int? systemPromptId = systemPrompt is null
            ? null
            : await ResolveSystemPromptIdAsync(systemPrompt, cancellationToken);
        const string insert = """
            INSERT INTO [Metadata].[GenerationBatch]
                ([EntityType], [GenerationModel], [SystemPromptID],
                 [GenerationBatchStatusID], [RecordsRequested], [StartedAt])
            OUTPUT INSERTED.[GenerationBatchID]
            VALUES
                (@EntityType, @Model, @SystemPromptId, @StatusRunning, @RecordsRequested,
                 SYSUTCDATETIME());
            """;
        return await Connection.QuerySingleAsync<Guid>(
            new CommandDefinition(
                insert,
                new
                {
                    EntityType = entityType,
                    Model = model,
                    SystemPromptId = systemPromptId,
                    StatusRunning,
                    RecordsRequested = recordsRequested,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<Guid> BeginGenerationRequestAsync(
        Guid generationBatchId,
        string? userPrompt,
        CancellationToken cancellationToken = default
    )
    {
        const string insert = """
            INSERT INTO [Metadata].[GenerationRequest] ([GenerationBatchID], [UserPrompt])
            OUTPUT INSERTED.[GenerationRequestID]
            VALUES (@GenerationBatchId, @UserPrompt);
            """;
        return await Connection.QuerySingleAsync<Guid>(
            new CommandDefinition(
                insert,
                new { GenerationBatchId = generationBatchId, UserPrompt = userPrompt },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task FailGenerationRequestAsync(
        Guid generationRequestId,
        string errorMessage,
        CancellationToken cancellationToken = default
    )
    {
        const string update = """
            UPDATE [Metadata].[GenerationRequest]
            SET [ErrorMessage] = @ErrorMessage
            WHERE [GenerationRequestID] = @GenerationRequestId;
            """;
        int updated = await Connection.ExecuteAsync(
            new CommandDefinition(
                update,
                new { GenerationRequestId = generationRequestId, ErrorMessage = errorMessage },
                cancellationToken: cancellationToken
            )
        );
        if (updated == 0)
            throw new InvalidOperationException(
                $"Cannot record the failure of generation request {generationRequestId}: "
                    + "it has no Metadata.GenerationRequest row."
            );
    }

    /// <inheritdoc />
    public async Task CompleteGenerationBatchAsync(
        Guid generationBatchId,
        int recordsGenerated,
        int recordsAccepted,
        int recordsRejected,
        CancellationToken cancellationToken = default
    )
    {
        const string update = """
            UPDATE [Metadata].[GenerationBatch]
            SET [RecordsGenerated] = @RecordsGenerated,
                [RecordsAccepted] = @RecordsAccepted,
                [RecordsRejected] = @RecordsRejected,
                [GenerationBatchStatusID] = @StatusCompleted,
                [CompletedAt] = SYSUTCDATETIME()
            WHERE [GenerationBatchID] = @GenerationBatchId;
            """;
        await Connection.ExecuteAsync(
            new CommandDefinition(
                update,
                new
                {
                    GenerationBatchId = generationBatchId,
                    RecordsGenerated = recordsGenerated,
                    RecordsAccepted = recordsAccepted,
                    RecordsRejected = recordsRejected,
                    StatusCompleted,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task FailGenerationBatchAsync(
        Guid generationBatchId,
        string errorMessage,
        CancellationToken cancellationToken = default
    )
    {
        const string update = """
            UPDATE [Metadata].[GenerationBatch]
            SET [GenerationBatchStatusID] = @StatusFailed,
                [CompletedAt] = SYSUTCDATETIME(),
                [ErrorMessage] = @ErrorMessage
            WHERE [GenerationBatchID] = @GenerationBatchId;
            """;
        await Connection.ExecuteAsync(
            new CommandDefinition(
                update,
                new
                {
                    GenerationBatchId = generationBatchId,
                    ErrorMessage = errorMessage,
                    StatusFailed,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<int> ProcessBreweryAsync(
        BreweryRecord record,
        CancellationToken cancellationToken = default
    )
    {
        await using DbTransaction transaction = await Connection.BeginTransactionAsync(
            cancellationToken
        );
        try
        {
            (int cityId, CityKey? pendingCityKey) = await ResolveCityIdAsync(
                record.Address.City,
                transaction,
                cancellationToken
            );

            const string insertBrewery = """
                INSERT INTO [Generated].[Brewery]
                    ([CityID], [NameEn], [DescriptionEn], [NameLocal], [DescriptionLocal],
                     [AddressLine1], [PostalCode], [Longitude], [Latitude], [PostedByUserAccountID],
                     [GenerationRequestID], [FoundedYear], [BreweryType], [Website])
                OUTPUT INSERTED.[BreweryID]
                VALUES
                    (@CityId, @NameEn, @DescriptionEn, @NameLocal, @DescriptionLocal,
                     @AddressLine1, @PostalCode, @Longitude, @Latitude, @PostedByUserAccountId,
                     @GenerationRequestId, @FoundedYear, @BreweryType, @Website);
                """;
            int breweryId = await Connection.QuerySingleAsync<int>(
                new CommandDefinition(
                    insertBrewery,
                    new
                    {
                        CityId = cityId,
                        record.Brewery.NameEn,
                        record.Brewery.DescriptionEn,
                        record.Brewery.NameLocal,
                        record.Brewery.DescriptionLocal,
                        record.Address.AddressLine1,
                        record.Address.PostalCode,
                        record.Address.Longitude,
                        record.Address.Latitude,
                        record.PostedByUserAccountId,
                        record.GenerationRequestId,
                        record.FoundedYear,
                        record.BreweryType,
                        record.Website,
                    },
                    transaction,
                    cancellationToken: cancellationToken
                )
            );
            await transaction.CommitAsync(cancellationToken);
            if (pendingCityKey is { } key)
                _cityIds[key] = cityId;
            return breweryId;
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<int> ProcessBeerAsync(
        BeerRecord record,
        CancellationToken cancellationToken = default
    )
    {
        const string insertBeer = """
            INSERT INTO [Generated].[Beer]
                ([BreweryID], [BeerStyleID], [Name], [Description], [Abv], [Ibu],
                 [GenerationRequestID])
            OUTPUT INSERTED.[BeerID]
            SELECT
                @BreweryId, s.[BeerStyleID], @Name, @Description, @Abv, @Ibu,
                @GenerationRequestId
            FROM [Reference].[BeerStyle] s
            WHERE s.[StyleName] = @StyleName;
            """;
        await using DbTransaction transaction = await Connection.BeginTransactionAsync(
            cancellationToken
        );
        try
        {
            int? beerId = await Connection.QuerySingleOrDefaultAsync<int?>(
                new CommandDefinition(
                    insertBeer,
                    new
                    {
                        record.BreweryId,
                        StyleName = record.Style.StyleName,
                        record.Beer.Name,
                        record.Beer.Description,
                        record.Beer.Abv,
                        record.Beer.Ibu,
                        record.GenerationRequestId,
                    },
                    transaction,
                    cancellationToken: cancellationToken
                )
            );
            if (beerId is null)
                throw new InvalidOperationException(
                    $"Beer '{record.Beer.Name}' was not exported: no Reference.BeerStyle row "
                        + $"named '{record.Style.StyleName}'."
                );

            await transaction.CommitAsync(cancellationToken);
            return beerId.Value;
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ExportedUserIdentity>> GetUserIdentitiesAsync(
        CancellationToken cancellationToken = default
    )
    {
        const string select = "SELECT [Username], [Email] FROM [Generated].[User];";
        return
        [
            .. await Connection.QueryAsync<ExportedUserIdentity>(
                new CommandDefinition(select, cancellationToken: cancellationToken)
            ),
        ];
    }

    /// <inheritdoc />
    public async Task<int> ProcessUserAsync(
        UserRecord record,
        CancellationToken cancellationToken = default
    )
    {
        await using DbTransaction transaction = await Connection.BeginTransactionAsync(
            cancellationToken
        );
        try
        {
            (int cityId, CityKey? pendingCityKey) = await ResolveCityIdAsync(
                record.City,
                transaction,
                cancellationToken
            );

            const string insertUser = """
                INSERT INTO [Generated].[User]
                    ([CityID], [FirstName], [LastName], [Gender], [Username], [Bio],
                     [ActivityWeight], [Email], [DateOfBirth],
                     [UserAccountID], [AvatarPhotoID], [AvatarKey], [PasswordHash],
                     [GenerationRequestID])
                OUTPUT INSERTED.[UserID]
                VALUES
                    (@CityId, @FirstName, @LastName, @Gender, @Username, @Bio,
                     @ActivityWeight, @Email, @DateOfBirth,
                     @UserAccountId, @AvatarPhotoId, @AvatarKey, @PasswordHash,
                     @GenerationRequestId);
                """;
            int userId = await Connection.QuerySingleAsync<int>(
                new CommandDefinition(
                    insertUser,
                    new
                    {
                        CityId = cityId,
                        record.Name.FirstName,
                        record.Name.LastName,
                        record.Name.Gender,
                        record.Profile.Username,
                        record.Profile.Bio,
                        record.Profile.ActivityWeight,
                        record.Email,
                        record.DateOfBirth,
                        record.UserAccountId,
                        record.AvatarPhotoId,
                        record.AvatarKey,
                        record.PasswordHash,
                        record.GenerationRequestId,
                    },
                    transaction,
                    cancellationToken: cancellationToken
                )
            );
            await transaction.CommitAsync(cancellationToken);
            if (pendingCityKey is { } key)
                _cityIds[key] = cityId;
            return userId;
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <inheritdoc />
    public Task FinalizeAsync(CancellationToken cancellationToken = default)
    {
        LogExportComplete(_cityIds.Count);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
        _connection = null;
    }

    private async Task EnsureGenerationBatchStatusesSeededAsync(CancellationToken cancellationToken)
    {
        const string upsert = """
            IF NOT EXISTS (
                SELECT 1 FROM [Metadata].[GenerationBatchStatus]
                WHERE [GenerationBatchStatusID] = @Id
            )
                INSERT INTO [Metadata].[GenerationBatchStatus]
                    ([GenerationBatchStatusID], [Name], [Description])
                VALUES
                    (@Id, @Name, @Description);
            """;
        await Connection.ExecuteAsync(
            new CommandDefinition(upsert, BatchStatuses, cancellationToken: cancellationToken)
        );
    }

    /// <summary>Returns the ID of the city.</summary>
    /// <remarks>
    ///     If the city is not in the cache, the method updates its <c>Reference.City</c> row or
    ///     inserts a new one, and also returns the key for the cache. Add that key to
    ///     <c>_cityIds</c> only after the transaction commits. If the transaction rolls back, an
    ///     earlier entry could point to a row that does not exist.
    /// </remarks>
    private async Task<(int CityId, CityKey? PendingKey)> ResolveCityIdAsync(
        City city,
        DbTransaction transaction,
        CancellationToken cancellationToken
    )
    {
        CityKey key = CityKey.From(city);
        if (_cityIds.TryGetValue(key, out int cachedId))
            return (cachedId, null);

        // The range lock prevents an insert of the same city by a different run after the update.
        const string upsertCity = """
            UPDATE [Reference].[City] WITH (UPDLOCK, HOLDLOCK)
            SET [Iso3166_1] = @Iso3166_1,
                [Longitude] = @Longitude,
                [Latitude] = @Latitude,
                [LocalLanguagesJson] = @LocalLanguagesJson,
                [PostalCodeCountryFormatRegex] = @PostalCodeCountryFormatRegex,
                [PostalCodeCityRegexJson] = @PostalCodeCityRegexJson
            WHERE [CityName] = @CityName
                AND [StateProvince] = @StateProvince
                AND [Iso3166_2] = @Iso3166_2
                AND [Country] = @Country;

            IF @@ROWCOUNT = 0
                INSERT INTO [Reference].[City]
                    ([CityName], [StateProvince], [Iso3166_2], [Country], [Iso3166_1],
                     [Longitude], [Latitude], [LocalLanguagesJson],
                     [PostalCodeCountryFormatRegex], [PostalCodeCityRegexJson])
                VALUES
                    (@CityName, @StateProvince, @Iso3166_2, @Country, @Iso3166_1,
                     @Longitude, @Latitude, @LocalLanguagesJson,
                     @PostalCodeCountryFormatRegex, @PostalCodeCityRegexJson);

            SELECT [CityID] FROM [Reference].[City]
            WHERE [CityName] = @CityName
                AND [StateProvince] = @StateProvince
                AND [Iso3166_2] = @Iso3166_2
                AND [Country] = @Country;
            """;
        int cityId = await Connection.QuerySingleAsync<int>(
            new CommandDefinition(
                upsertCity,
                new
                {
                    city.CityName,
                    city.StateProvince,
                    Iso3166_2 = city.Iso31662,
                    city.Country,
                    Iso3166_1 = city.Iso31661,
                    city.Longitude,
                    city.Latitude,
                    LocalLanguagesJson = JsonSerializer.Serialize(city.LocalLanguages),
                    PostalCodeCountryFormatRegex = city.PostalCode.CountryFormatRegex,
                    PostalCodeCityRegexJson = JsonSerializer.Serialize(city.PostalCode.CityRegexes),
                },
                transaction,
                cancellationToken: cancellationToken
            )
        );
        return (cityId, key);
    }

    private async Task<int> ResolveSystemPromptIdAsync(
        string systemPrompt,
        CancellationToken cancellationToken
    )
    {
        // The range lock prevents an insert of the same hash by a different run after the check.
        const string resolve = """
            INSERT INTO [Metadata].[SystemPrompt] ([ContentHash], [Content])
            SELECT @ContentHash, @Content
            WHERE NOT EXISTS (
                SELECT 1 FROM [Metadata].[SystemPrompt] WITH (UPDLOCK, HOLDLOCK)
                WHERE [ContentHash] = @ContentHash);

            SELECT [SystemPromptID] FROM [Metadata].[SystemPrompt]
            WHERE [ContentHash] = @ContentHash;
            """;
        return await Connection.QuerySingleAsync<int>(
            new CommandDefinition(
                resolve,
                new
                {
                    ContentHash = SHA256.HashData(Encoding.UTF8.GetBytes(systemPrompt)),
                    Content = systemPrompt,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    private async Task ClearAsync(CancellationToken cancellationToken)
    {
        const string clear = """
            DELETE FROM [Generated].[Beer];
            DELETE FROM [Generated].[Brewery];
            DELETE FROM [Generated].[User];
            DELETE FROM [Metadata].[GenerationRequest];
            DELETE FROM [Metadata].[GenerationBatch];
            DELETE FROM [Reference].[City];
            -- RESEED 0 on a table that never held a row makes the next identity 0, not 1.
            -- A never-used table (last_value IS NULL) already starts at its seed of 1.
            IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('[Generated].[Beer]') AND last_value IS NOT NULL)
                DBCC CHECKIDENT ('[Generated].[Beer]', RESEED, 0) WITH NO_INFOMSGS;
            IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('[Generated].[Brewery]') AND last_value IS NOT NULL)
                DBCC CHECKIDENT ('[Generated].[Brewery]', RESEED, 0) WITH NO_INFOMSGS;
            IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('[Generated].[User]') AND last_value IS NOT NULL)
                DBCC CHECKIDENT ('[Generated].[User]', RESEED, 0) WITH NO_INFOMSGS;
            IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('[Reference].[City]') AND last_value IS NOT NULL)
                DBCC CHECKIDENT ('[Reference].[City]', RESEED, 0) WITH NO_INFOMSGS;
            """;
        await Connection.ExecuteAsync(
            new CommandDefinition(clear, cancellationToken: cancellationToken)
        );
    }

    private readonly record struct CityKey(
        string CityName,
        string StateProvince,
        string Iso31662,
        string Country
    )
    {
        public static CityKey From(City city) =>
            new(city.CityName, city.StateProvince, city.Iso31662, city.Country);
    }

    private sealed record BatchStatusSeed(int Id, string Name, string Description);

    [LoggerMessage(LogLevel.Information, "Clearing generated and reference data before this run")]
    private partial void LogClearing();

    [LoggerMessage(LogLevel.Information, "Export complete: {CityCount} distinct cities written")]
    private partial void LogExportComplete(int cityCount);
}
