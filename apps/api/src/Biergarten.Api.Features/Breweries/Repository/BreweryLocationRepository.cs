using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements the reads of brewery posts that have coordinates with Dapper.
/// </summary>
public class BreweryLocationRepository(ISqlConnectionFactory connectionFactory)
    : BreweryRepositoryBase(connectionFactory),
        IBreweryLocationRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<BreweryPost>> GetAllLocationsWithinRange(
        CoordinateData coords,
        double rangeInMetres,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            DistanceRow,
            BreweryPost
        >(
            new CommandDefinition(
                // language=sql
                """
                DECLARE @Origin geography = geography::Point(@Latitude, @Longitude, 4326);

                SELECT
                      [bp].[BreweryPostID]
                    , [bp].[BreweryName]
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
                    , [bpl].[Coordinates].STDistance(@Origin) AS [DistanceMetres]
                FROM [Brewery].[BreweryPost] [bp]
                INNER JOIN [Brewery].[BreweryPostLocation] [bpl]
                    ON [bp].[BreweryPostID] = [bpl].[BreweryPostID]
                LEFT JOIN [Geolocation].[CityDetail] [cd]
                    ON [bpl].[CityID] = [cd].[CityID]
                WHERE [bpl].[Coordinates] IS NOT NULL
                  AND [bpl].[Coordinates].STDistance(@Origin) <= @RangeInMetres
                ORDER BY [bpl].[Coordinates].STDistance(@Origin) ASC
                """,
                new
                {
                    coords.Latitude,
                    coords.Longitude,
                    RangeInMetres = rangeInMetres,
                },
                cancellationToken: cancellationToken
            ),
            (post, location, city, stateProvince, country, distance) =>
                MapBreweryRowWithDistance(
                    post,
                    location,
                    city,
                    stateProvince,
                    country,
                    distance,
                    coords
                ),
            "BreweryPostLocationID,CityID,StateProvinceID,CountryID,DistanceMetres"
        );
    }

    /// <inheritdoc />
    public Task<IEnumerable<BreweryPost>> GetAllLocations(
        CancellationToken cancellationToken = default
    )
    {
        return QueryWithRatingAsync(
            new CommandDefinition(
                // language=sql
                """
                SELECT
                      [bp].[BreweryPostID]
                    , [bp].[BreweryName]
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
                INNER JOIN [Brewery].[BreweryPostLocation] [bpl]
                    ON [bp].[BreweryPostID] = [bpl].[BreweryPostID]
                LEFT JOIN [Geolocation].[CityDetail] [cd]
                    ON [bpl].[CityID] = [cd].[CityID]
                LEFT JOIN [Brewery].[BreweryPostAverageRating] [pr]
                    ON [pr].[BreweryPostID] = [bp].[BreweryPostID]
                WHERE [bpl].[Coordinates] IS NOT NULL
                ORDER BY [bp].[BreweryPostID] ASC
                """,
                cancellationToken: cancellationToken
            )
        );
    }

    private static BreweryPost MapBreweryRowWithDistance(
        BreweryPost post,
        BreweryPostLocation location,
        City city,
        StateProvince stateProvince,
        Country country,
        DistanceRow distance,
        CoordinateData origin
    )
    {
        BreweryPost mapped = MapBreweryRow(post, location, city, stateProvince, country);
        mapped.DistanceFromUser = new DistanceInformation(origin, distance.DistanceMetres);
        return mapped;
    }

    private sealed class DistanceRow
    {
        public double DistanceMetres { get; set; }
    }
}
