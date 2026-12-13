namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Holds one beer comment row with the username of its author.
/// </summary>
public sealed record BeerComment
{
    public Guid CommentId { get; init; }
    public string Comment { get; init; } = string.Empty;
    public Guid CommentedById { get; init; }
    public string CommentedByUsername { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
