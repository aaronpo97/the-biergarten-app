using Features.Locations.Dtos;

namespace Features.Locations.Repository;

public interface ILocationRepository
{
    Task<CityDto?> GetCityByIdAsync(Guid cityId, CancellationToken cancellationToken = default);

    Task<IEnumerable<CityDto>> GetAllCitiesAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );

    Task<Guid?> GetCountryIdAsync(string isoCode, CancellationToken cancellationToken = default);

    Task<Guid> CreateCountryAsync(
        string countryName,
        string isoCode,
        CancellationToken cancellationToken = default
    );

    Task<Guid?> GetStateProvinceIdAsync(
        string isoCode,
        CancellationToken cancellationToken = default
    );

    Task<Guid> CreateStateProvinceAsync(
        string stateProvinceName,
        string isoCode,
        Guid countryId,
        CancellationToken cancellationToken = default
    );

    Task<Guid?> GetCityIdAsync(
        string cityName,
        string stateProvinceIsoCode,
        CancellationToken cancellationToken = default
    );

    Task<Guid> CreateCityAsync(
        string cityName,
        Guid stateProvinceId,
        CancellationToken cancellationToken = default
    );
}
