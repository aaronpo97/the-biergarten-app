using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Beers;

/// <summary>LLM-generated beer name, description, and strength figures.</summary>
/// <remarks>Property order is pinned via <see cref="System.Text.Json.Serialization.JsonPropertyOrderAttribute" /> to match the prompt's expected response shape.</remarks>
/// <param name="Abv">Alcohol by volume, as a percentage.</param>
/// <param name="Ibu">International Bitterness Units.</param>
public sealed record GeneratedBeer(
    [property: JsonPropertyName("name")] [property: JsonPropertyOrder(0)] string Name,
    [property: JsonPropertyName("description")] [property: JsonPropertyOrder(1)] string Description,
    [property: JsonPropertyName("abv")] [property: JsonPropertyOrder(2)] decimal Abv,
    [property: JsonPropertyName("ibu")] [property: JsonPropertyOrder(3)] int Ibu
);
