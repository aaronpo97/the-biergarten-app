namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     A profile's city together with the state/province and country above it, read as one flat
///     row. The public-profile query already multi-maps the account, its profile and two photo
///     graphs; reading the three <c>Geolocation</c> tables as one row keeps it inside Dapper's
///     seven-type multi-mapping limit. <see cref="UserListRepository" /> expands this into the
///     <see cref="Biergarten.Api.Domain.Entities.City" /> graph it hangs off
///     <see cref="Biergarten.Api.Domain.Entities.UserProfile" />.
/// </summary>
public sealed class ProfileCity
{
    public Guid CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string StateProvinceName { get; set; } = string.Empty;

    /// <summary>
    ///    The city's state/province as an ISO 3166-2 code, for example <c>US-OR</c>.
    /// </summary>
    public string StateProvinceCode { get; set; } = string.Empty;

    public string CountryName { get; set; } = string.Empty;

    /// <summary>The city's country as an ISO 3166-1 alpha-2 code, for example <c>US</c>.</summary>
    public string CountryCode { get; set; } = string.Empty;
}
