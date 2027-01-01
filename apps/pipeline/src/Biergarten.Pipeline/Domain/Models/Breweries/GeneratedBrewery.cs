using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>
///     The name and description of a brewery from the model, in English and in the local language.
/// </summary>
/// <remarks>
///     Property order is fixed with
///     <see cref="System.Text.Json.Serialization.JsonPropertyOrderAttribute" />, so that it matches
///     the response shape in the prompt.
/// </remarks>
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
