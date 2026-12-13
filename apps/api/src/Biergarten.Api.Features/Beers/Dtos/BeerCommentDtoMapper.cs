using Biergarten.Api.Features.Beers.Repository;

namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Converts beer comment rows into API response models.
/// </summary>
public static class BeerCommentDtoMapper
{
    /// <summary>
    ///     Converts a beer comment into its API representation.
    /// </summary>
    public static BeerCommentDto ToDto(this BeerComment comment) =>
        new(
            comment.CommentId,
            comment.Comment,
            comment.CommentedById,
            comment.CommentedByUsername,
            comment.CreatedAt,
            comment.UpdatedAt
        );
}
