using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>LLM-generated brewery name and description, in both English and the local language.</summary>
/// <remarks>Property order is pinned via <see cref="System.Text.Json.Serialization.JsonPropertyOrderAttribute" /> to match the prompt's expected response shape.</remarks>
public sealed record GeneratedBrewery(
    [property: JsonPropertyName("name_en")] [property: JsonPropertyOrder(0)] string NameEn,
    [property: JsonPropertyName("description_en")]
    [property: JsonPropertyOrder(1)]
        string DescriptionEn,
    [property: JsonPropertyName("name_local")] [property: JsonPropertyOrder(2)] string NameLocal,
    [property: JsonPropertyName("description_local")]
    [property: JsonPropertyOrder(3)]
        string DescriptionLocal
);
