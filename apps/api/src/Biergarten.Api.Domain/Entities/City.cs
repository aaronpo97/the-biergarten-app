namespace Biergarten.Api.Domain.Entities;

public sealed class City
{
    // PK
    public Guid CityId { get; set; }

    // FK References
    public int StateProvinceId { get; set; }

    // Attributes
    public string CityName { get; set; } = string.Empty;

    // Navigation Properties
    public StateProvince? StateProvince { get; set; }
}
