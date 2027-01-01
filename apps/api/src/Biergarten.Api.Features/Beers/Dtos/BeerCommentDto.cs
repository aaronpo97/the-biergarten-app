namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Represents a comment on a beer post returned by the API.
/// </summary>
/// <param name="UpdatedAt">
///     The time of the last update, or null when the comment has no updates.
/// </param>
public record BeerCommentDto(
    Guid CommentId,
    string Comment,
    Guid CommentedById,
    string CommentedByUsername,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
