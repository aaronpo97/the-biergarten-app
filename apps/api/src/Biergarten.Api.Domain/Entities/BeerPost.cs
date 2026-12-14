namespace Biergarten.Api.Domain.Entities;

public sealed class BeerPost
{
    // PK
    public Guid BeerPostId { get; set; } = Guid.Empty;

    // FK References
    public Guid PostedById { get; set; } = Guid.Empty;
    public Guid BeerStyleId { get; set; } = Guid.Empty;
    public Guid BrewedById { get; set; } = Guid.Empty;

    // Attributes
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Abv { get; set; }
    public int Ibu { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }

    // Aggregates
    public double? AverageRating { get; set; }
    public int RatingCount { get; set; }
    public int LikeCount { get; set; }

    // Requesting user's own state; null for an anonymous request
    public int? YourRating { get; set; }
    public bool? YouLiked { get; set; }

    // Navigation Properties
    public UserAccount? PostedBy { get; set; }
    public BreweryPost? BrewedBy { get; set; }

    public BeerStyle? BeerStyle { get; set; }
}
