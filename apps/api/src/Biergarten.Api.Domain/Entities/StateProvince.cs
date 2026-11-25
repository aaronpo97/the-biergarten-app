namespace Biergarten.Api.Domain.Entities;

public sealed class StateProvince
{
    // PK
    public Guid StateProvinceId { get; set; }

    // FK References
    public Guid CountryId { get; set; }

    // Attributes
    public string StateProvinceName { get; set; } = string.Empty;

    // ISO 3166-2 code for the state/province, e.g. "CA", "ON"; rendered as US-CA, CA-ON.
    public string Iso31662 { get; set; } = string.Empty;

    // Audit Fields
    public byte[]? RowVersion { get; set; }

    // Navigation Properties
    public Country? Country { get; set; }
}
