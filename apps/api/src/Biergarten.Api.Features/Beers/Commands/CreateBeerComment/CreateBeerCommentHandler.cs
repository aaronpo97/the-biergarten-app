using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeerComment;

/// <summary>
///     Processes <see cref="CreateBeerCommentCommand" /> requests.
/// </summary>
public class CreateBeerCommentHandler(IBeerCommentRepository beerCommentRepository)
    : IRequestHandler<CreateBeerCommentCommand, BeerCommentDto>
{
    /// <summary>
    ///     Stores the comment with its surrounding white space trimmed.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post or the user account does not exist.
    /// </exception>
    public async Task<BeerCommentDto> Handle(
        CreateBeerCommentCommand request,
        CancellationToken cancellationToken
    )
    {
        BeerComment comment = await beerCommentRepository.CreateAsync(
            request.BeerPostId,
            request.CommentedById,
            request.Comment.Trim(),
            cancellationToken
        );

        return comment.ToDto();
    }
}
