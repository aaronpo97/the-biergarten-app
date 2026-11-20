namespace Biergarten.Pipeline.Domain.Models.Cities;

public sealed record PostalCodeSpec(
    string CountryFormatRegex,
    IReadOnlyList<string> CityRegexes,
    IReadOnlyList<string> Examples
)
{
    public static PostalCodeSpec Empty { get; } = new(string.Empty, [], []);
}
