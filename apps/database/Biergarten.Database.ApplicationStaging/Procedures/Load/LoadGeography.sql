CREATE PROCEDURE Load.LoadGeography
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    INSERT INTO Geolocation.Country (CountryName, ISO3166_1)
    SELECT DISTINCT sc.Country, sc.Iso3166_1
    FROM Load.StagingCity sc
    WHERE NOT EXISTS (
        SELECT 1 FROM Geolocation.Country c WHERE c.ISO3166_1 = sc.Iso3166_1);

    INSERT INTO Geolocation.StateProvince (StateProvinceName, ISO3166_2, CountryID)
    SELECT DISTINCT sc.StateProvince, sc.Iso3166_2, c.CountryID
    FROM Load.StagingCity sc
    JOIN Geolocation.Country c ON c.ISO3166_1 = sc.Iso3166_1
    WHERE NOT EXISTS (
        SELECT 1 FROM Geolocation.StateProvince sp WHERE sp.ISO3166_2 = sc.Iso3166_2);

    INSERT INTO Geolocation.City (CityName, StateProvinceID)
    SELECT DISTINCT sc.CityName, sp.StateProvinceID
    FROM Load.StagingCity sc
    JOIN Geolocation.StateProvince sp ON sp.ISO3166_2 = sc.Iso3166_2
    WHERE NOT EXISTS (
        SELECT 1
        FROM Geolocation.City c
        WHERE c.StateProvinceID = sp.StateProvinceID AND c.CityName = sc.CityName);
END
