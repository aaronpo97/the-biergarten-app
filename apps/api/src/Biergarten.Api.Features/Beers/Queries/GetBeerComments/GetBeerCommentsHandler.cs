using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerComments;

/// <summary>
///     Handles ordered, paged queries for the comments on one beer post.
/// </summary>
public class GetBeerCommentsHandler(IBeerCommentRepository repository)
    : IRequestHandler<GetBeerCommentsQuery, IEnumerable<BeerCommentDto>>
{
    /// <summary>
    ///     Retrieves and maps the requested page of the beer's comments.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post does not exist.
    /// </exception>
    public async Task<IEnumerable<BeerCommentDto>> Handle(
        GetBeerCommentsQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerComment> comments = await repository.GetByBeerAsync(
            request.BeerPostId,
            request.Limit ?? BeerListLimits.DefaultLimit,
            request.Offset ?? 0,
            cancellationToken
        );
        return comments.Select(c => c.ToDto()).ToList();
    }
}
