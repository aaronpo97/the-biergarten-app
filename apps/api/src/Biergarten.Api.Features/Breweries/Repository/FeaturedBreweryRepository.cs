using System.Data;
using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements <see cref="IFeaturedBreweryRepository" /> with Dapper.
/// </summary>
public class FeaturedBreweryRepository(ISqlConnectionFactory connectionFactory)
    : BreweryRepositoryBase(connectionFactory),
        IFeaturedBreweryRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     A window starts at UTC midnight and <c>ValidFrom</c> is unique, so the lookup is an
    ///     equality match. <c>ISNULL</c> runs the window subquery one time. <c>COALESCE</c> runs it
    ///     two times, and a delete between the runs gives no row.
    /// </remarks>
    public Task<BreweryPost?> GetFeaturedAsync(
        DateTime instantUtc,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        if (instantUtc.Kind != DateTimeKind.Utc)
            throw new InvariantViolationException(
                $"The instant must be UTC; its kind is {instantUtc.Kind}."
            );

        DynamicParameters parameters = new();
        parameters.Add("DayStartUtc", instantUtc.Date, DbType.DateTime2);
        parameters.Add("RequestingUserId", requestingUserId, DbType.Guid);

        return QuerySingleWithRatingAsync(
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
                WHERE [bp].[BreweryPostID] = ISNULL(
                    (
                        SELECT [fb].[BreweryPostID]
                        FROM [Brewery].[FeaturedBrewery] [fb]
                        WHERE [fb].[ValidFrom] = @DayStartUtc
                    ),
                    (
                        SELECT TOP (1) [latest].[BreweryPostID]
                        FROM [Brewery].[BreweryPost] [latest]
                        ORDER BY
                              [latest].[CreatedAt] DESC
                            , [latest].[BreweryPostID] DESC
                    )
                )
                """,
                parameters,
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    /// <remarks>
    ///     <c>UPDLOCK, HOLDLOCK</c> on the day check keeps a key-range lock until the insert. Thus,
    ///     two calls at the same time cannot both pass the check and violate
    ///     <c>UQ_FeaturedBrewery_ValidFrom</c>.
    ///     <para>
    ///         The cooldown is a sort key, so its fallback is in the same statement. The fallback
    ///         writes no warn log. If there are fewer posts than cooldown days, all posts in
    ///         cooldown is an expected state.
    ///     </para>
    /// </remarks>
    public async Task<FeaturedBrewerySelectionResult> FeatureRandomAsync(
        DateTime instantUtc,
        int cooldownDays,
        CancellationToken cancellationToken = default
    )
    {
        if (instantUtc.Kind != DateTimeKind.Utc)
            throw new InvariantViolationException(
                $"The instant must be UTC; its kind is {instantUtc.Kind}."
            );
        if (cooldownDays < 0)
            throw new InvariantViolationException(
                $"The cooldown must not be negative; it is {cooldownDays} days."
            );

        DynamicParameters parameters = new();
        parameters.Add("DayStartUtc", instantUtc.Date, DbType.DateTime2);
        parameters.Add("CooldownDays", cooldownDays, DbType.Int32);

        await using DbConnection connection = await CreateConnection(cancellationToken);
        (Guid? featured, bool dayIsTaken) = await connection.QuerySingleAsync<(Guid?, bool)>(
            new CommandDefinition(
                // language=sql
                """
                SET XACT_ABORT ON;

                -- PostDeployment.sql adds this row. A missing row shows a deployment fault.
                IF NOT EXISTS (
                    SELECT 1
                    FROM [Brewery].[FeaturedBrewerySelectionStrategy] [strategy]
                    WHERE [strategy].[Description] = 'Random'
                )
                    THROW 50000, 'The Random featured brewery selection strategy is missing.', 1;

                DECLARE @Featured TABLE ([BreweryPostID] uniqueidentifier NOT NULL);

                INSERT INTO [Brewery].[FeaturedBrewery]
                (
                      [BreweryPostID]
                    , [FeaturedBrewerySelectionStrategyID]
                    , [ValidFrom]
                )
                OUTPUT [inserted].[BreweryPostID] INTO @Featured
                SELECT TOP (1)
                      [bp].[BreweryPostID]
                    , [s].[FeaturedBrewerySelectionStrategyID]
                    , @DayStartUtc
                FROM [Brewery].[BreweryPost] [bp]
                CROSS JOIN [Brewery].[FeaturedBrewerySelectionStrategy] [s]
                -- Last feature of this brewery in the cooldown window, or NULL.
                OUTER APPLY (
                    SELECT MAX([fb].[ValidFrom]) AS [LastFeaturedAt]
                    FROM [Brewery].[FeaturedBrewery] [fb]
                    WHERE [fb].[BreweryPostID] = [bp].[BreweryPostID]
                        AND [fb].[ValidFrom] >= DATEADD(day, -@CooldownDays, @DayStartUtc)
                        AND [fb].[ValidFrom] < @DayStartUtc
                ) [recent]
                WHERE [s].[Description] = 'Random'
                    -- Insert nothing if the day is taken. The locks stop two concurrent calls.
                    AND NOT EXISTS (
                        SELECT 1
                        FROM [Brewery].[FeaturedBrewery] [today] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [today].[ValidFrom] = @DayStartUtc
                    )
                -- Cooldown fallback: NULL is first in the SQL Server sort order. LastFeaturedAt
                -- is NULL for a post without a feature in the cooldown, and NEWID() makes a
                -- random selection among those posts. If each post is in cooldown, the query
                -- takes the post with the oldest feature.
                ORDER BY
                      [recent].[LastFeaturedAt]
                    , NEWID();

                -- If the insert added no row, a row for the day shows the cause.
                SELECT
                      (SELECT [BreweryPostID] FROM @Featured) AS [BreweryPostID]
                    , CAST(
                        CASE
                            WHEN EXISTS (
                                SELECT 1
                                FROM [Brewery].[FeaturedBrewery] [day]
                                WHERE [day].[ValidFrom] = @DayStartUtc
                            ) THEN 1
                            ELSE 0
                        END AS bit
                    ) AS [DayIsTaken];
                """,
                parameters,
                cancellationToken: cancellationToken
            )
        );

        if (featured is Guid breweryPostId)
            return FeaturedBrewerySelectionResult.Featured(breweryPostId);

        return new(
            dayIsTaken
                ? FeaturedBrewerySelectionOutcome.DayAlreadyFeatured
                : FeaturedBrewerySelectionOutcome.NoBreweries
        );
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The insert runs first and takes no lock. <c>UQ_FeaturedBrewery_ValidFrom</c> prevents a
    ///     second row for the same day. If the insert adds no row, the batch finds the cause.
    /// </remarks>
    public async Task FeatureManualAsync(
        Guid breweryPostId,
        DateTime dayUtc,
        CancellationToken cancellationToken = default
    )
    {
        if (dayUtc.Kind != DateTimeKind.Utc)
            throw new InvariantViolationException(
                $"The day must be UTC; its kind is {dayUtc.Kind}."
            );

        DynamicParameters parameters = new();
        parameters.Add("BreweryPostId", breweryPostId, DbType.Guid);
        parameters.Add("DayStartUtc", dayUtc.Date, DbType.DateTime2);

        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    // language=sql
                    """
                    SET XACT_ABORT ON;

                    INSERT INTO [Brewery].[FeaturedBrewery]
                    (
                          [BreweryPostID]
                        , [FeaturedBrewerySelectionStrategyID]
                        , [ValidFrom]
                    )
                    SELECT
                          [bp].[BreweryPostID]
                        , [s].[FeaturedBrewerySelectionStrategyID]
                        , @DayStartUtc
                    FROM [Brewery].[BreweryPost] [bp]
                    CROSS JOIN [Brewery].[FeaturedBrewerySelectionStrategy] [s]
                    WHERE [bp].[BreweryPostID] = @BreweryPostId
                        AND [s].[Description] = 'Manual';

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1
                            FROM [Brewery].[BreweryPost] [existing]
                            WHERE [existing].[BreweryPostID] = @BreweryPostId
                        )
                            THROW 50404, 'Brewery not found.', 1;
                        THROW 50000, 'The Manual featured brewery selection strategy is missing.', 1;
                    END;
                    """,
                    parameters,
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ConflictException(
                $"A brewery is already featured for {dayUtc.Date:yyyy-MM-dd}."
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }
}
