namespace Biergarten.Api.Domain.Entities;

public sealed class StateProvince
{
    // PK
    public int StateProvinceId { get; set; }

    // FK References
    public int CountryId { get; set; }

    // Attributes
    public string StateProvinceName { get; set; } = string.Empty;

    // ISO 3166-2 code for the state/province, e.g. "CA", "ON"; rendered as US-CA, CA-ON.
    public string Iso31662 { get; set; } = string.Empty;

    // Navigation Properties
    public Country? Country { get; set; }
}
