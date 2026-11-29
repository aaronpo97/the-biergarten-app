namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>Describes how postal codes are formatted for a city, exported for downstream address generation.</summary>
/// <param name="CountryFormatRegex">Regex the postal code follows at the country level.</param>
/// <param name="CityRegexes">Regexes narrowing the format further for this specific city, if any are known.</param>
/// <param name="Examples">Sample real-world postal codes for the city.</param>
/// <param name="Method">Provenance: how the city regexes were derived, for example <c>radius, r=25km (full)</c>.</param>
/// <param name="Sources">Provenance citations for the country format and the city regexes.</param>
public sealed record PostalCodeSpec(
    string CountryFormatRegex,
    IReadOnlyList<string> CityRegexes,
    IReadOnlyList<string> Examples,
    string Method,
    IReadOnlyList<Citation> Sources
)
{
    /// <summary>A spec with no format information or sources.</summary>
    public static PostalCodeSpec Empty { get; } = new(string.Empty, [], [], string.Empty, []);
}
