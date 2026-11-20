using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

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
