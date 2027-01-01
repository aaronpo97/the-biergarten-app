namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     The city of a profile with its state or province and its country, as one flat row.
/// </summary>
/// <remarks>
///     Dapper can map a maximum of seven types from one row, so the three <c>Geolocation</c> tables
///     must use only one. <see cref="UserListRepository" /> converts this row into
///     <see cref="Biergarten.Api.Domain.Entities.City" />.
/// </remarks>
public sealed class ProfileCity
{
    public Guid CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string StateProvinceName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the ISO 3166-2 code of the state or province, for example <c>US-OR</c>.
    /// </summary>
    public string StateProvinceCode { get; set; } = string.Empty;

    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the ISO 3166-1 alpha-2 code of the country, for example <c>US</c>.
    /// </summary>
    public string CountryCode { get; set; } = string.Empty;
}
