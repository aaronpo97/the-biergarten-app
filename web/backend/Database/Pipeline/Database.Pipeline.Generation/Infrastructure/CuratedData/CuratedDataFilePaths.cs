namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>File system paths to the curated JSON data files consumed by <see cref="CuratedJsonDataService" />.</summary>
public sealed record CuratedDataFilePaths(
    string LocationsPath,
    string PersonasPath,
    string ForenamesPath,
    string SurnamesPath,
    string BeerStylesPath
)
{
    /// <summary>Paths resolved relative to the working directory, matching the layout under <c>Infrastructure/CuratedData/Json</c>.</summary>
    public static CuratedDataFilePaths Default { get; } =
        new(
            Path.Combine("Infrastructure", "CuratedData", "Json", "locations.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "personas.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "forenames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "surnames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "beer-styles.json")
        );
}
