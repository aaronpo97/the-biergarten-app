using Biergarten.Api.Features.Beers.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeerComment;

/// <summary>
///     Represents a request to add a user's comment to a beer post.
/// </summary>
public record CreateBeerCommentCommand(Guid BeerPostId, Guid CommentedById, string Comment)
    : IRequest<BeerCommentDto>;

/// <summary>
///     Defines the client-supplied body for creating a beer comment.
/// </summary>
public record CreateBeerCommentRequest(string Comment);
