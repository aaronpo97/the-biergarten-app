namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>
///     The format of the postal codes of a city, for address generation after the export.
/// </summary>
/// <param name="CountryFormatRegex">
///     The regular expression for all postal codes of the country.
/// </param>
/// <param name="CityRegexes">
///     The regular expressions for the postal codes of this city. The list is empty when none are
///     known.
/// </param>
/// <param name="Examples">Real postal codes of the city.</param>
/// <param name="Method">
///     The method that gave the city expressions, for example <c>radius, r=25km (full)</c>.
/// </param>
/// <param name="Sources">The citations for the country format and the city expressions.</param>
public sealed record PostalCodeSpec(
    string CountryFormatRegex,
    IReadOnlyList<string> CityRegexes,
    IReadOnlyList<string> Examples,
    string Method,
    IReadOnlyList<Citation> Sources
)
{
    /// <summary>Gets a specification with no format data and no sources.</summary>
    public static PostalCodeSpec Empty { get; } = new(string.Empty, [], [], string.Empty, []);
}
