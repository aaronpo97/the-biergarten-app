namespace Biergarten.Pipeline.CuratedData;

public sealed record CuratedDataFilePaths(
    string LocationsPath,
    string PersonasPath,
    string ForenamesPath,
    string SurnamesPath,
    string BeerStylesPath
)
{
    public static CuratedDataFilePaths Default { get; } =
        new(
            Path.Combine("CuratedData", "Json", "locations.json"),
            Path.Combine("CuratedData", "Json", "personas.json"),
            Path.Combine("CuratedData", "Json", "forenames-by-country.json"),
            Path.Combine("CuratedData", "Json", "surnames-by-country.json"),
            Path.Combine("CuratedData", "Json", "beer-styles.json")
        );
}
