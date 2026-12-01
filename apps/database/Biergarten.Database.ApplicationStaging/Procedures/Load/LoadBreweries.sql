CREATE PROCEDURE Load.LoadBreweries
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Resolves each staged brewery's city by natural key (CityName + ISO3166_2), mirroring
    -- LocationRepository.GetCityIdAsync.
    -- Materialized once into a temp table so NEWID() is evaluated once per row and the same
    -- BreweryPostID/BreweryPostLocationID pairing lands in both downstream inserts.
    SELECT
        NEWID() AS BreweryPostID,
        NEWID() AS BreweryPostLocationID,
        sb.BreweryID AS StagingBreweryID,
        sb.PostedByUserAccountID AS PostedByID,
        sb.NameEn AS BreweryName,
        sb.DescriptionEn AS [Description],
        c.CityID,
        sb.AddressLine1,
        sb.PostalCode,
        sb.Latitude,
        sb.Longitude
    INTO #ResolvedBreweries
    FROM Load.StagingBrewery sb
    JOIN Load.StagingCity sc ON sc.CityID = sb.CityID
    JOIN Geolocation.StateProvince sp ON sp.ISO3166_2 = sc.Iso3166_2
    JOIN Geolocation.City c ON c.StateProvinceID = sp.StateProvinceID AND c.CityName = sc.CityName;

    INSERT INTO Brewery.BreweryPost (BreweryPostID, BreweryName, PostedByID, [Description])
    SELECT BreweryPostID, BreweryName, PostedByID, [Description]
    FROM #ResolvedBreweries;

    -- Load.LoadBeers uses this map to find the loaded brewery of each staged beer.
    INSERT INTO Load.BreweryMap (StagingBreweryID, BreweryPostID)
    SELECT StagingBreweryID, BreweryPostID
    FROM #ResolvedBreweries;

    INSERT INTO Brewery.BreweryPostLocation
        (BreweryPostLocationID, BreweryPostID, AddressLine1, PostalCode, CityID, Coordinates)
    SELECT
        BreweryPostLocationID, BreweryPostID, AddressLine1, PostalCode, CityID,
        geography::Point(Latitude, Longitude, 4326)
    FROM #ResolvedBreweries;

    DROP TABLE #ResolvedBreweries;
END
