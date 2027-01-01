namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>
///     The paths of the curated JSON files that <see cref="CuratedJsonDataService" /> reads.
/// </summary>
/// <param name="CitationsPath">
///     The citations file. The citation IDs in <paramref name="LocationsPath" /> refer to it.
/// </param>
/// <param name="LocationsSchemaPath">
///     The JSON Schema that <paramref name="LocationsPath" /> must match.
/// </param>
/// <param name="CitationsSchemaPath">
///     The JSON Schema that <paramref name="CitationsPath" /> must match.
/// </param>
/// <param name="WikidataNamesPath">
///     The Wikidata names for the countries that are not in <paramref name="ForenamesPath" /> or
///     <paramref name="SurnamesPath" />.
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
    /// <summary>
    ///     Gets the paths below <c>Infrastructure/CuratedData/Json</c>, relative to the working
    ///     directory.
    /// </summary>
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
