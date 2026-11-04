-- Flattens a city with its state/province and country, replacing the three-table join that
-- was repeated across BreweryRepository, LocationRepository, and UserListRepository.
CREATE VIEW [Geolocation].[CityDetail]
AS
SELECT
    c.[CityID],
    c.[CityName],
    sp.[StateProvinceID],
    sp.[StateProvinceName],
    sp.[ISO3166_2],
    co.[CountryID],
    co.[CountryName],
    co.[ISO3166_1]
FROM [Geolocation].[City] c
INNER JOIN [Geolocation].[StateProvince] sp ON c.[StateProvinceID] = sp.[StateProvinceID]
INNER JOIN [Geolocation].[Country] co ON sp.[CountryID] = co.[CountryID];
