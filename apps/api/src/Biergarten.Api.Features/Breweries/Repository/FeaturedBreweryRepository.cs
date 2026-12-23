using System.Data;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements the read of the featured brewery post with Dapper.
/// </summary>
public class FeaturedBreweryRepository(ISqlConnectionFactory connectionFactory)
    : BreweryRepositoryBase(connectionFactory),
        IFeaturedBreweryRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     A window starts at UTC midnight and <c>ValidFrom</c> is unique, so the lookup is an
    ///     equality match. <c>ISNULL</c> runs the window subquery once; <c>COALESCE</c> runs it
    ///     twice, and a delete between the runs gives no row.
    /// </remarks>
    public Task<BreweryPost?> GetFeaturedAsync(
        DateTime instantUtc,
        Guid? requestingUserId = null,
        CancellationToken cancellationToken = default
    )
    {
        if (instantUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                $"The instant must be UTC; its kind is {instantUtc.Kind}.",
                nameof(instantUtc)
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
                LEFT JOIN [Brewery].[BreweryPostLocation] [bpl]
                    ON [bp].[BreweryPostID] = [bpl].[BreweryPostID]
                LEFT JOIN [Geolocation].[CityDetail] [cd]
                    ON [bpl].[CityID] = [cd].[CityID]
                LEFT JOIN [Brewery].[BreweryPostAverageRating] [pr]
                    ON [pr].[BreweryPostID] = [bp].[BreweryPostID]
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
}
