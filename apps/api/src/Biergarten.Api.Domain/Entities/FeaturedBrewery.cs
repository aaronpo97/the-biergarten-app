namespace Biergarten.Api.Domain.Entities;

public sealed class FeaturedBrewery
{
    // PK
    public Guid FeaturedBreweryId { get; set; }

    // FK References
    // Null means the featured brewery was deleted.
    public Guid? BreweryPostId { get; set; }
    public int FeaturedBrewerySelectionStrategyId { get; set; }

    // Attributes
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public byte[]? RowVersion { get; set; }
}
