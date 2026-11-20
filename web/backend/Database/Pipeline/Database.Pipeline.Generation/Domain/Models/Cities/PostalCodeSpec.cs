namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>Describes how postal codes are formatted for a city, exported for downstream address generation.</summary>
/// <param name="CountryFormatRegex">Regex the postal code follows at the country level.</param>
/// <param name="CityRegexes">Regexes narrowing the format further for this specific city, if any are known.</param>
/// <param name="Examples">Sample real-world postal codes for the city.</param>
public sealed record PostalCodeSpec(
    string CountryFormatRegex,
    IReadOnlyList<string> CityRegexes,
    IReadOnlyList<string> Examples
)
{
    /// <summary>A spec with no format information, used when curated data omits postal code details for a city.</summary>
    public static PostalCodeSpec Empty { get; } = new(string.Empty, [], []);
}
