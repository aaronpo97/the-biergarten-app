namespace Biergarten.Api.Domain.Entities;

public sealed class BreweryPost
{
    // PK
    public Guid BreweryPostId { get; set; }

    // FK References
    // An empty GUID means this object is incomplete.
    public Guid PostedById { get; set; }

    // Attributes
    public string BreweryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public short? FoundedYear { get; set; }
    public int? BreweryTypeId { get; set; }
    public string? BreweryType { get; set; }
    public string? Website { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }

    // Navigation Properties
    public BreweryPostLocation? Location { get; set; }
    public List<BeerPost> BeerPosts { get; set; } = [];
    public string PostedBy { get; set; } = string.Empty;

    // Query-computed
    public DistanceInformation? DistanceFromUser { get; set; }
    public double? AverageRating { get; set; }
    public int RatingCount { get; set; }
    public int? YourRating { get; set; }
    public int BeerCount { get; set; }
    public IReadOnlyList<DateOnly> FeaturedDates { get; set; } = [];
}
