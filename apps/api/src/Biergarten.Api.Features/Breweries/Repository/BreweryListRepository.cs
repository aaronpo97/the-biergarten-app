using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements the paged list reads of brewery posts with Dapper.
/// </summary>
public class BreweryListRepository(ISqlConnectionFactory connectionFactory)
    : BreweryRepositoryBase(connectionFactory),
        IBreweryListRepository
{
    /// <inheritdoc />
    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await CreateConnection();
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                // language=sql
                "SELECT COUNT(*) FROM [Brewery].[BreweryPost]",
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public Task<IEnumerable<BreweryPost>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    )
    {
        return QueryWithRatingAsync(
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
                ORDER BY
                      [bp].[CreatedAt] DESC
                    , [bp].[BreweryPostID] DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset ?? 0, Limit = limit ?? int.MaxValue },
                cancellationToken: cancellationToken
            )
        );
    }
}
