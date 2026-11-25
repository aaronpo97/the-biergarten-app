namespace Biergarten.Api.Domain.Entities;

public sealed class BreweryPostRating
{
    // PK
    public Guid BreweryPostRatingId { get; set; }

    // FK References
    public Guid BreweryPostId { get; set; }
    public Guid RatedById { get; set; }

    // Attributes
    public int Rating { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }

    // Audit Fields
    public byte[]? RowVersion { get; set; }
}
