namespace Biergarten.Api.Domain.Entities;

public sealed class Country
{
    // PK
    public Guid CountryId { get; set; }

    // Attributes
    public string CountryName { get; set; } = string.Empty;

    public string Iso31661 { get; set; } = string.Empty; // ISO 3166-1 alpha-2 country code, e.g. "US", "CA".

    // Audit Fields
    public byte[]? RowVersion { get; set; }
}
