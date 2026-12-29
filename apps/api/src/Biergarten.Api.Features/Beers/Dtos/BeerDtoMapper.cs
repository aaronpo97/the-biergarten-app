using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;

namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Converts beer domain entities into API response models.
/// </summary>
public static class BeerDtoMapper
{
    /// <summary>
    ///     Converts a beer post into its API representation.
    /// </summary>
    /// <exception cref="InvariantViolationException">
    ///     Thrown if the post has no poster, brewery or style loaded. The repository loads all three
    ///     for each post it returns, so this indicates a repository defect.
    /// </exception>
    public static BeerDto ToDto(this BeerPost beer)
    {
        UserAccount poster =
            beer.PostedBy
            ?? throw new InvariantViolationException(
                $"Beer '{beer.BeerPostId}' has no poster loaded."
            );
        BreweryPost brewery =
            beer.BrewedBy
            ?? throw new InvariantViolationException(
                $"Beer '{beer.BeerPostId}' has no brewery loaded."
            );
        BeerStyle style =
            beer.BeerStyle
            ?? throw new InvariantViolationException(
                $"Beer '{beer.BeerPostId}' has no style loaded."
            );

        City? city = brewery.Location?.City;

        return new BeerDto(
            beer.BeerPostId,
            beer.Name,
            beer.Description,
            beer.Abv,
            beer.Ibu,
            beer.PostedById,
            poster.Username,
            new BeerBreweryDto(
                brewery.BreweryPostId,
                brewery.BreweryName,
                city?.CityName,
                city?.StateProvince?.StateProvinceName,
                city?.StateProvince?.Country?.CountryName
            ),
            new BeerStyleSummaryDto(style.BeerStyleId, style.BeerStyleName),
            beer.CreatedAt,
            beer.UpdatedAt,
            beer.RowVersion,
            beer.AverageRating,
            beer.RatingCount,
            beer.YourRating,
            beer.LikeCount,
            beer.YouLiked
        );
    }
}
