using Biergarten.Api.Features.Locations.Dtos;

namespace Biergarten.Api.Features.Locations.Repository;

/// <summary>
///     Defines persistence operations for countries, states or provinces, and cities.
/// </summary>
public interface ILocationRepository
{
    /// <summary>
    ///     Gets a city and its brewery count, or <see langword="null" /> if the city does not
    ///     exist.
    /// </summary>
    Task<CityDto?> GetCityByIdAsync(Guid cityId, CancellationToken cancellationToken = default);

    /// <summary>Gets cities and their brewery counts, ordered by name.</summary>
    /// <param name="limit">
    ///     Limits the number of cities. The value <see langword="null" /> means no limit.
    /// </param>
    /// <param name="offset">
    ///     The number of cities to skip. The value <see langword="null" /> means zero.
    /// </param>
    Task<IEnumerable<CityDto>> GetAllCitiesAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the ID of the country with an ISO 3166-1 alpha-2 code, or <see langword="null" />
    ///     if there is none.
    /// </summary>
    Task<int?> GetCountryIdAsync(string isoCode, CancellationToken cancellationToken = default);

    /// <summary>Creates a country and returns its new ID.</summary>
    Task<int> CreateCountryAsync(
        string countryName,
        string isoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the ID of the state or province with an ISO 3166-2 code, or <see langword="null" />
    ///     if there is none.
    /// </summary>
    Task<int?> GetStateProvinceIdAsync(
        string isoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>Creates a state or province in a country and returns its new ID.</summary>
    Task<int> CreateStateProvinceAsync(
        string stateProvinceName,
        string isoCode,
        int countryId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Gets the ID of a city from its name and the ISO 3166-2 code of its state or province.
    /// </summary>
    /// <remarks>The result is <see langword="null" /> if there is no match.</remarks>
    Task<Guid?> GetCityIdAsync(
        string cityName,
        string stateProvinceIsoCode,
        CancellationToken cancellationToken = default
    );

    /// <summary>Creates a city in a state or province and returns its new ID.</summary>
    Task<Guid> CreateCityAsync(
        string cityName,
        int stateProvinceId,
        CancellationToken cancellationToken = default
    );
}
