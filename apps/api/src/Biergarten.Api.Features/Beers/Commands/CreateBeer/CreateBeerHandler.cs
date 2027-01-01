using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeer;

/// <summary>
///     Persists beer posts created through <see cref="CreateBeerCommand" />.
/// </summary>
public class CreateBeerHandler(IBeerRepository repository)
    : IRequestHandler<CreateBeerCommand, BeerDto>
{
    /// <summary>
    ///     Creates the post with a new identifier and returns it as stored.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the posting user, the brewery or the beer style cannot be found.
    /// </exception>
    public async Task<BeerDto> Handle(
        CreateBeerCommand request,
        CancellationToken cancellationToken
    )
    {
        BeerPost entity = new()
        {
            BeerPostId = Guid.NewGuid(),
            PostedById = request.PostedById,
            Name = request.Name,
            Description = request.Description,
            Abv = request.Abv,
            Ibu = request.Ibu,
            BrewedById = request.BreweryPostId,
            BeerStyleId = request.BeerStyleId,
        };

        await repository.CreateAsync(entity, cancellationToken);

        BeerPost created =
            await repository.GetByIdAsync(entity.BeerPostId, request.PostedById, cancellationToken)
            ?? throw new InvariantViolationException(
                $"Beer '{entity.BeerPostId}' was not found after a successful creation."
            );

        return created.ToDto();
    }
}
