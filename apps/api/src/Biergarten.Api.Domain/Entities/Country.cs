namespace Biergarten.Api.Domain.Entities;

public sealed class Country
{
    // PK
    public int CountryId { get; set; }

    // Attributes
    public string CountryName { get; set; } = string.Empty;

    // ISO 3166-1 alpha-2 country code, e.g. "US", "CA".
    public string Iso31661 { get; set; } = string.Empty;
}
