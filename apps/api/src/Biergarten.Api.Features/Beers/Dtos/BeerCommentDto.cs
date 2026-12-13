namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Represents a comment on a beer post returned by the API.
/// </summary>
/// <param name="UpdatedAt">
///     Records the most recent update time, or null for a comment in its original form.
/// </param>
public record BeerCommentDto(
    Guid CommentId,
    string Comment,
    Guid CommentedById,
    string CommentedByUsername,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
