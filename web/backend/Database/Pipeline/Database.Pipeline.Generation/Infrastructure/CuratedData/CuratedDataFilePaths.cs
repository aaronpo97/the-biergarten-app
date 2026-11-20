namespace Biergarten.Pipeline.Infrastructure.CuratedData;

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
            Path.Combine("Infrastructure", "CuratedData", "Json", "locations.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "personas.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "forenames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "surnames-by-country.json"),
            Path.Combine("Infrastructure", "CuratedData", "Json", "beer-styles.json")
        );
}
