using Biergarten.Pipeline.Models;

namespace Biergarten.Pipeline.Models.Breweries;

public sealed record BreweryRecord(
    BreweryAddress Address,
    GeneratedBrewery Brewery,
    GenerationMetadata Metadata
);
