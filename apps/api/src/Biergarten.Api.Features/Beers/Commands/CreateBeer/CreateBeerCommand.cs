using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeer;

/// <summary>
///     Represents the application request used to create a beer post.
/// </summary>
/// <param name="Abv">Alcohol by volume, as a percentage from 0 to 67.</param>
/// <param name="Ibu">International Bitterness Units, from 0 to 120.</param>
public record CreateBeerCommand(
    Guid PostedById,
    string Name,
    string Description,
    decimal Abv,
    int Ibu,
    Guid BreweryPostId,
    Guid BeerStyleId
) : IRequest<BeerDto>;

/// <summary>
///     Defines the client-supplied body for creating a beer post.
/// </summary>
public record CreateBeerRequest(
    string Name,
    string Description,
    decimal Abv,
    int Ibu,
    Guid BreweryPostId,
    Guid BeerStyleId
);
