using Biergarten.Api.Features.Locations.Dtos;

namespace Biergarten.Api.Features.Locations.Repository;

/// <summary>
///     Defines persistence operations for geographic locations: countries, states/provinces, and
///     cities.
/// </summary>
public interface ILocationRepository
{
    /// <summary>
    ///     Gets a city by identifier, including its brewery count, or <see langword="null" /> if no
    ///     city exists with that ID.
    /// </summary>
    Task<CityDto?> GetCityByIdAsync(Guid cityId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets cities ordered by name, including each city's brewery count, with optional paging.
    /// </summary>
    /// <param name="limit">Limits returned cities; <see langword="null" /> applies no limit.</param>
    /// <param name="offset">Skips returned cities; <see langword="null" /> skips none.</param>
    Task<IEnumerable<CityDto>> GetAllCitiesAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the identifier of the country with the given ISO 3166-1 alpha-2 code, or
    ///     <see langword="null" /> if none exists.
    /// </summary>
    Task<Guid?> GetCountryIdAsync(string isoCode, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a country and returns its generated identifier.
    /// </summary>
    Task<Guid> CreateCountryAsync(
        string countryName,
        string isoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the identifier of the state or province with the given ISO 3166-2 code, or
    ///     <see langword="null" /> if none exists.
    /// </summary>
    Task<Guid?> GetStateProvinceIdAsync(
        string isoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Creates a state or province under the given country and returns its generated
    ///     identifier.
    /// </summary>
    Task<Guid> CreateStateProvinceAsync(
        string stateProvinceName,
        string isoCode,
        Guid countryId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the identifier of the city named <paramref name="cityName" /> within the state or
    ///     province identified by <paramref name="stateProvinceIsoCode" /> (ISO 3166-2), or
    ///     <see langword="null" /> if none exists.
    /// </summary>
    Task<Guid?> GetCityIdAsync(
        string cityName,
        string stateProvinceIsoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Creates a city under the given state or province and returns its generated identifier.
    /// </summary>
    Task<Guid> CreateCityAsync(
        string cityName,
        Guid stateProvinceId,
        CancellationToken cancellationToken = default
    );
}
