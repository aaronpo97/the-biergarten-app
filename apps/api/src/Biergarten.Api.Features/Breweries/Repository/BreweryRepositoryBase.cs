using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Holds the brewery row mapping that the brewery repositories share.
/// </summary>
/// <remarks>
///     Each query must select <c>GEOGRAPHY</c> columns as <c>varbinary(max)</c> for
///     <see cref="CoordinateDataTypeHandler" />. The static constructor registers that handler.
///     Each query must select <c>FeaturedDates</c> and <c>BeerCount</c> before
///     <c>BreweryPostLocationID</c>, so that the values map to the post.
/// </remarks>
public abstract class BreweryRepositoryBase(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory)
{
    private const string RatingSplitOn =
        "BreweryPostLocationID,CityID,StateProvinceID,CountryID,AverageRating";

    static BreweryRepositoryBase()
    {
        SqlMapper.AddTypeHandler(new CoordinateDataTypeHandler());
        SqlMapper.AddTypeHandler(new FeaturedDatesTypeHandler());
    }

    /// <summary>
    ///     Runs a brewery query that ends with the rating columns and returns at most one post.
    /// </summary>
    protected async Task<BreweryPost?> QuerySingleWithRatingAsync(CommandDefinition command) =>
        (await QueryWithRatingAsync(command)).SingleOrDefault();

    /// <summary>
    ///     Runs a brewery query that ends with the rating columns.
    /// </summary>
    protected async Task<IEnumerable<BreweryPost>> QueryWithRatingAsync(CommandDefinition command)
    {
        await using DbConnection connection = await CreateConnection(command.CancellationToken);
        return await connection.QueryAsync<
            BreweryPost,
            BreweryPostLocation,
            City,
            StateProvince,
            Country,
            RatingRow,
            BreweryPost
        >(command, MapBreweryRowWithRating, RatingSplitOn);
    }

    /// <summary>
    ///     Builds a brewery post and its optional location hierarchy from a joined row.
    /// </summary>
    protected static BreweryPost MapBreweryRow(
        BreweryPost post,
        BreweryPostLocation? location,
        City? city,
        StateProvince? stateProvince,
        Country? country
    )
    {
        if (location is null)
            return post;

        // If a location row exists, the foreign keys make sure that its city, state or province,
        // and country also exist.
        city!.StateProvinceId = stateProvince!.StateProvinceId;
        stateProvince.CountryId = country!.CountryId;
        stateProvince.Country = country;
        city.StateProvince = stateProvince;

        location.BreweryPostId = post.BreweryPostId;
        location.CityId = city.CityId;
        location.City = city;

        post.Location = location;
        return post;
    }

    private static BreweryPost MapBreweryRowWithRating(
        BreweryPost post,
        BreweryPostLocation? location,
        City? city,
        StateProvince? stateProvince,
        Country? country,
        RatingRow? rating
    )
    {
        BreweryPost mapped = MapBreweryRow(post, location, city, stateProvince, country);
        mapped.AverageRating = rating?.AverageRating;
        mapped.RatingCount = rating?.RatingCount ?? 0;
        mapped.YourRating = rating?.YourRating;
        return mapped;
    }

    private sealed class RatingRow
    {
        public double? AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int? YourRating { get; set; }
    }
}
