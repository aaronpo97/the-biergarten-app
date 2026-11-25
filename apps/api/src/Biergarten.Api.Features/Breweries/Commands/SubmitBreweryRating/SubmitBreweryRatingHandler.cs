using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;

public class SubmitBreweryRatingHandler(
    IBreweryRepository breweryRepository,
    IBreweryRatingRepository breweryRatingRepository
) : IRequestHandler<SubmitBreweryRatingCommand, Unit>
{
    public async Task<Unit> Handle(
        SubmitBreweryRatingCommand request,
        CancellationToken cancellationToken
    )
    {
        Guid? postedById = await breweryRepository.GetPostedByIdAsync(
            request.BreweryPostId,
            cancellationToken
        );
        if (postedById is null)
            throw new NotFoundException($"Brewery with ID {request.BreweryPostId} not found.");

        await breweryRatingRepository.UpsertAsync(
            request.BreweryPostId,
            request.RatedById,
            request.Rating,
            cancellationToken
        );

        return Unit.Value;
    }
}
