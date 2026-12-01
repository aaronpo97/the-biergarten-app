namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>File system paths to the curated JSON data files consumed by <see cref="CuratedJsonDataService" />.</summary>
/// <param name="CitationsPath">The citation table that the citation IDs in <paramref name="LocationsPath" /> refer to.</param>
/// <param name="LocationsSchemaPath">The JSON Schema that <paramref name="LocationsPath" /> must match.</param>
/// <param name="CitationsSchemaPath">The JSON Schema that <paramref name="CitationsPath" /> must match.</param>
/// <param name="WikidataNamesPath">
///     The Wikidata names for countries that <paramref name="ForenamesPath" /> or
///     <paramref name="SurnamesPath" /> does not cover.
/// </param>
public sealed record CuratedDataFilePaths(
    string LocationsPath,
    string CitationsPath,
    string LocationsSchemaPath,
    string CitationsSchemaPath,
    string PersonasPath,
    string ForenamesPath,
    string SurnamesPath,
    string WikidataNamesPath,
    string BeerStylesPath
)
{
    /// <summary>Paths resolved relative to the working directory, matching the layout under <c>Infrastructure/CuratedData/Json</c>.</summary>
    public static CuratedDataFilePaths Default { get; } =
        new(
            Path.Combine("Infrastructure", "CuratedData", "Json", "locations.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "citations.json"),
            Path.Combine(
                "Infrastructure",
                "CuratedData",
                "Json",
                "schemas",
                "locations.schema.json"
            ),
            Path.Combine(
                "Infrastructure",
                "CuratedData",
                "Json",
                "schemas",
                "citations.schema.json"
            ),
            Path.Combine("Infrastructure", "CuratedData", "Json", "personas.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "forenames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "surnames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "wikidata-names-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "beer-styles.json")
        );
}
