namespace Biergarten.Api.Domain.Entities;

public sealed class StateProvince
{
    // PK
    public int StateProvinceId { get; set; }

    // FK References
    public int CountryId { get; set; }

    // Attributes
    public string StateProvinceName { get; set; } = string.Empty;

    public string Iso31662 { get; set; } = string.Empty;

    // Navigation Properties
    public Country? Country { get; set; }
}
