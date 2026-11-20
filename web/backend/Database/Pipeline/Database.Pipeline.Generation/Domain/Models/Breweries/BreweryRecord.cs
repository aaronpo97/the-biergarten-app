namespace Biergarten.Pipeline.Domain.Models.Breweries;

public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    GenerationMetadata Metadata
);
