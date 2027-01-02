using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements the read, ownership check and writes of one brewery post with Dapper.
/// </summary>
public class BreweryRepository(ISqlConnectionFactory connectionFactory)
    : BreweryRepositoryBase(connectionFactory),
        IBreweryRepository
{
    private const int GeographySrid = 4326;

    /// <inheritdoc />
    public Task<BreweryPost?> GetByIdAsync(
        Guid id,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    ) =>
        QuerySingleWithRatingAsync(
            new CommandDefinition(
                // language=sql
                """
                SELECT
                      [bp].[BreweryPostID]
                    , [bp].[PostedByID]
                    , [bp].[BreweryName]
                    , [bp].[Description]
                    , [bp].[CreatedAt]
                    , [bp].[UpdatedAt]
                    , [bp].[RowVersion]
                    , [bp].[FoundedYear]
                    , [bp].[BreweryTypeID]
                    , [bt].[Description] AS [BreweryType]
                    , [bp].[Website]
                    , [fd].[FeaturedDates]
                    , ISNULL([bc].[BeerCount], 0) AS [BeerCount]
                    , [bpl].[BreweryPostLocationID]
                    , [bpl].[AddressLine1]
                    , [bpl].[AddressLine2]
                    , [bpl].[PostalCode]
                    , CONVERT(varbinary(max), [bpl].[Coordinates]) AS [Coordinates]
                    , [cd].[CityID]
                    , [cd].[CityName]
                    , [cd].[StateProvinceID]
                    , [cd].[StateProvinceName]
                    , [cd].[ISO3166_2] AS [Iso31662]
                    , [cd].[CountryID]
                    , [cd].[CountryName]
                    , [cd].[ISO3166_1] AS [Iso31661]
                    , [pr].[AverageRating]
                    , [pr].[RatingCount]
                    , [ubr].[Rating] AS [YourRating]
                FROM [Brewery].[BreweryPost] [bp]
                LEFT JOIN [Brewery].[BreweryType] [bt]
                    ON [bt].[BreweryTypeID] = [bp].[BreweryTypeID]
                LEFT JOIN [Brewery].[BreweryPostLocation] [bpl]
                    ON [bp].[BreweryPostID] = [bpl].[BreweryPostID]
                LEFT JOIN [Geolocation].[CityDetail] [cd]
                    ON [bpl].[CityID] = [cd].[CityID]
                LEFT JOIN [Brewery].[BreweryPostAverageRating] [pr]
                    ON [pr].[BreweryPostID] = [bp].[BreweryPostID]
                LEFT JOIN [Brewery].[BreweryPostFeaturedDates] [fd]
                    ON [fd].[BreweryPostID] = [bp].[BreweryPostID]
                LEFT JOIN [Brewery].[BreweryPostBeerCount] [bc]
                    ON [bc].[BreweryPostID] = [bp].[BreweryPostID]
                LEFT JOIN [Brewery].[BreweryPostActiveRating] [ubr]
                    ON [ubr].[BreweryPostID] = [bp].[BreweryPostID]
                    AND [ubr].[RatedByID] = @RequestingUserId
                WHERE [bp].[BreweryPostID] = @BreweryPostId
                """,
                new { BreweryPostId = id, RequestingUserId = requestingUserId },
                cancellationToken: cancellationToken
            )
        );

    /// <inheritdoc />
    public async Task<BreweryPost> UpdateAsync(
        BreweryPost brewery,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            IEnumerable<BreweryPost> rows = await QueryWithRatingAsync(
                new CommandDefinition(
                    // language=sql
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    UPDATE [Brewery].[BreweryPost]
                    SET   [BreweryName] = @BreweryName
                        , [Description] = @Description
                        , [FoundedYear] = @FoundedYear
                        , [BreweryTypeID] = @BreweryTypeId
                        , [Website] = @Website
                        , [UpdatedAt] = SYSUTCDATETIME()
                    WHERE [BreweryPostID] = @BreweryPostId
                      AND [RowVersion] = @RowVersion
                      AND (
                          @BreweryTypeId IS NULL
                          OR EXISTS (
                              SELECT 1 FROM [Brewery].[BreweryType]
                              WHERE [BreweryTypeID] = @BreweryTypeId
                          )
                      )
                      AND (
                          @HasLocation = 0
                          OR EXISTS (
                              SELECT 1 FROM [Geolocation].[City] WHERE [CityID] = @CityId
                          )
                      );

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM [Brewery].[BreweryPost]
                            WHERE [BreweryPostID] = @BreweryPostId
                        )
                            THROW 50404, 'Brewery not found.', 1;
                        IF @HasLocation = 1 AND NOT EXISTS (
                            SELECT 1 FROM [Geolocation].[City] WHERE [CityID] = @CityId
                        )
                            THROW 50404, 'City not found.', 1;
                        IF @BreweryTypeId IS NOT NULL AND NOT EXISTS (
                            SELECT 1 FROM [Brewery].[BreweryType] WHERE [BreweryTypeID] = @BreweryTypeId
                        )
                            THROW 50404, 'Brewery type not found.', 1;
                        THROW 50409, 'Brewery was modified by another request. Reload and try again.', 1;
                    END;

                    IF @HasLocation = 0
                        DELETE FROM [Brewery].[BreweryPostLocation]
                        WHERE [BreweryPostID] = @BreweryPostId;
                    ELSE
                    BEGIN
                        UPDATE [Brewery].[BreweryPostLocation]
                        SET   [CityID] = @CityId
                            , [AddressLine1] = @AddressLine1
                            , [AddressLine2] = @AddressLine2
                            , [PostalCode] = @PostalCode
                            , [Coordinates] = CASE
                                  WHEN @Latitude IS NULL THEN NULL
                                  ELSE geography::Point(@Latitude, @Longitude, @Srid)
                              END
                        WHERE [BreweryPostID] = @BreweryPostId;

                        IF @@ROWCOUNT = 0
                            INSERT INTO [Brewery].[BreweryPostLocation]
                                (
                                      [BreweryPostLocationID]
                                    , [BreweryPostID]
                                    , [CityID]
                                    , [AddressLine1]
                                    , [AddressLine2]
                                    , [PostalCode]
                                    , [Coordinates]
                                )
                            VALUES
                                (
                                      @BreweryPostLocationId
                                    , @BreweryPostId
                                    , @CityId
                                    , @AddressLine1
                                    , @AddressLine2
                                    , @PostalCode
                                    , CASE
                                          WHEN @Latitude IS NULL THEN NULL
                                          ELSE geography::Point(@Latitude, @Longitude, @Srid)
                                      END
                                );
                    END;

                    COMMIT;

                    SELECT
                          [bp].[BreweryPostID]
                        , [bp].[PostedByID]
                        , [bp].[BreweryName]
                        , [bp].[Description]
                        , [bp].[CreatedAt]
                        , [bp].[UpdatedAt]
                        , [bp].[RowVersion]
                        , [bp].[FoundedYear]
                        , [bp].[BreweryTypeID]
                        , [bt].[Description] AS [BreweryType]
                        , [bp].[Website]
                        , [fd].[FeaturedDates]
                        , ISNULL([bc].[BeerCount], 0) AS [BeerCount]
                        , [bpl].[BreweryPostLocationID]
                        , [bpl].[AddressLine1]
                        , [bpl].[AddressLine2]
                        , [bpl].[PostalCode]
                        , CONVERT(varbinary(max), [bpl].[Coordinates]) AS [Coordinates]
                        , [cd].[CityID]
                        , [cd].[CityName]
                        , [cd].[StateProvinceID]
                        , [cd].[StateProvinceName]
                        , [cd].[ISO3166_2] AS [Iso31662]
                        , [cd].[CountryID]
                        , [cd].[CountryName]
                        , [cd].[ISO3166_1] AS [Iso31661]
                        , [pr].[AverageRating]
                        , [pr].[RatingCount]
                        , CAST(NULL AS INT) AS [YourRating]
                    FROM [Brewery].[BreweryPost] [bp]
                    LEFT JOIN [Brewery].[BreweryType] [bt]
                        ON [bt].[BreweryTypeID] = [bp].[BreweryTypeID]
                    LEFT JOIN [Brewery].[BreweryPostLocation] [bpl]
                        ON [bp].[BreweryPostID] = [bpl].[BreweryPostID]
                    LEFT JOIN [Geolocation].[CityDetail] [cd]
                        ON [bpl].[CityID] = [cd].[CityID]
                    LEFT JOIN [Brewery].[BreweryPostAverageRating] [pr]
                        ON [pr].[BreweryPostID] = [bp].[BreweryPostID]
                    LEFT JOIN [Brewery].[BreweryPostFeaturedDates] [fd]
                        ON [fd].[BreweryPostID] = [bp].[BreweryPostID]
                    LEFT JOIN [Brewery].[BreweryPostBeerCount] [bc]
                        ON [bc].[BreweryPostID] = [bp].[BreweryPostID]
                    WHERE [bp].[BreweryPostID] = @BreweryPostId;
                    """,
                    new
                    {
                        brewery.BreweryPostId,
                        brewery.BreweryName,
                        brewery.Description,
                        brewery.FoundedYear,
                        brewery.BreweryTypeId,
                        brewery.Website,
                        brewery.RowVersion,
                        HasLocation = brewery.Location is not null,
                        brewery.Location?.BreweryPostLocationId,
                        brewery.Location?.CityId,
                        brewery.Location?.AddressLine1,
                        brewery.Location?.AddressLine2,
                        brewery.Location?.PostalCode,
                        brewery.Location?.Coordinates?.Latitude,
                        brewery.Location?.Coordinates?.Longitude,
                        Srid = GeographySrid,
                    },
                    cancellationToken: cancellationToken
                )
            );

            return rows.Single();
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    public async Task<BreweryPostOwnership?> GetOwnershipAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<BreweryPostOwnership>(
            new CommandDefinition(
                // language=sql
                """
                SELECT
                      [PostedByID] AS [PostedById]
                    , [RowVersion]
                FROM [Brewery].[BreweryPost]
                WHERE [BreweryPostID] = @BreweryPostId;
                """,
                new { BreweryPostId = id },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        Guid id,
        byte[] rowVersion,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // ON DELETE CASCADE removes the child rows, so a new child row cannot prevent the
            // delete. XLOCK keeps the brewery row locked from the checks until COMMIT.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    // language=sql
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM [Brewery].[BreweryPost] WITH (XLOCK, HOLDLOCK)
                        WHERE [BreweryPostID] = @BreweryPostId AND [RowVersion] = @RowVersion
                    )
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM [Brewery].[BreweryPost]
                            WHERE [BreweryPostID] = @BreweryPostId
                        )
                            THROW 50404, 'Brewery not found.', 1;
                        THROW 50409, 'Brewery was modified by another request. Reload and try again.', 1;
                    END;

                    IF EXISTS (
                        SELECT 1 FROM [Beer].[BeerPost] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [BrewedByID] = @BreweryPostId
                    )
                        THROW 50409, 'Delete the beers of this brewery first.', 1;

                    DELETE FROM [Brewery].[BreweryPost] WHERE [BreweryPostID] = @BreweryPostId;

                    COMMIT;
                    """,
                    new { BreweryPostId = id, RowVersion = rowVersion },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    public async Task CreateAsync(
        BreweryPost brewery,
        CancellationToken cancellationToken = default
    )
    {
        if (brewery.Location is null)
            throw new InvariantViolationException(
                "Location must be provided when creating a brewery."
            );

        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The foreign keys check the user and city in the INSERTs, so the batch needs no lock.
            // The CATCH rolls back before it reads. The CATCH raises error 547 again when a CHECK
            // constraint caused it.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    // language=sql
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRY
                        -- The type rows are reference data, so no lock is needed.
                        IF @BreweryTypeId IS NOT NULL AND NOT EXISTS (
                            SELECT 1 FROM [Brewery].[BreweryType] WHERE [BreweryTypeID] = @BreweryTypeId
                        )
                            THROW 50404, 'Brewery type not found.', 1;

                        BEGIN TRAN;

                        INSERT INTO [Brewery].[BreweryPost]
                            (
                                  [BreweryPostID]
                                , [BreweryName]
                                , [Description]
                                , [PostedByID]
                                , [FoundedYear]
                                , [BreweryTypeID]
                                , [Website]
                            )
                        VALUES
                            (
                                  @BreweryPostId
                                , @BreweryName
                                , @Description
                                , @PostedById
                                , @FoundedYear
                                , @BreweryTypeId
                                , @Website
                            );

                        INSERT INTO [Brewery].[BreweryPostLocation]
                            (
                                  [BreweryPostLocationID]
                                , [BreweryPostID]
                                , [CityID]
                                , [AddressLine1]
                                , [AddressLine2]
                                , [PostalCode]
                                , [Coordinates]
                            )
                        VALUES
                            (
                                  @BreweryPostLocationId
                                , @BreweryPostId
                                , @CityId
                                , @AddressLine1
                                , @AddressLine2
                                , @PostalCode
                                , CASE
                                      WHEN @Latitude IS NULL THEN NULL
                                      ELSE geography::Point(@Latitude, @Longitude, @Srid)
                                  END
                            );

                        COMMIT;
                    END TRY
                    BEGIN CATCH
                        IF XACT_STATE() <> 0
                            ROLLBACK;
                        IF ERROR_NUMBER() = 547
                        BEGIN
                            IF NOT EXISTS (
                                SELECT 1 FROM [Auth].[UserAccount]
                                WHERE [UserAccountID] = @PostedById
                            )
                                THROW 50404, 'User not found.', 1;
                            IF NOT EXISTS (
                                SELECT 1 FROM [Geolocation].[City] WHERE [CityID] = @CityId
                            )
                                THROW 50404, 'City not found.', 1;
                        END;
                        THROW;
                    END CATCH;
                    """,
                    new
                    {
                        brewery.BreweryPostId,
                        brewery.BreweryName,
                        brewery.Description,
                        brewery.PostedById,
                        brewery.FoundedYear,
                        brewery.BreweryTypeId,
                        brewery.Website,
                        brewery.Location.BreweryPostLocationId,
                        brewery.Location.CityId,
                        brewery.Location.AddressLine1,
                        brewery.Location.AddressLine2,
                        brewery.Location.PostalCode,
                        brewery.Location.Coordinates?.Latitude,
                        brewery.Location.Coordinates?.Longitude,
                        Srid = GeographySrid,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }
}
