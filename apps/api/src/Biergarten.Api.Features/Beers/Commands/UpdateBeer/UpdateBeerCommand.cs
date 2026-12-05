using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.UpdateBeer;

/// <summary>
///     Represents a concurrency-protected change to an existing beer post. The brewery of a
///     beer post does not change.
/// </summary>
/// <param name="Abv">Alcohol by volume, as a percentage from 0 to 67.</param>
/// <param name="Ibu">International Bitterness Units, from 0 to 120.</param>
public record UpdateBeerCommand(
    Guid BeerPostId,
    Guid RequestingUserId,
    byte[] RowVersion,
    string Name,
    string Description,
    decimal Abv,
    int Ibu,
    Guid BeerStyleId
) : IRequest<BeerDto>;

/// <summary>
///     Defines the client-supplied body for updating a beer post.
/// </summary>
public record UpdateBeerRequest(
    Guid BeerPostId,
    byte[] RowVersion,
    string Name,
    string Description,
    decimal Abv,
    int Ibu,
    Guid BeerStyleId
);
