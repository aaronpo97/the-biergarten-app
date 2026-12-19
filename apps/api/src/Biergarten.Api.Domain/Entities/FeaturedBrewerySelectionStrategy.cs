namespace Biergarten.Api.Domain.Entities;

public sealed class FeaturedBrewerySelectionStrategy
{
    // PK
    public int FeaturedBrewerySelectionStrategyId { get; set; }

    // Attributes
    public string Description { get; set; } = string.Empty;
}
