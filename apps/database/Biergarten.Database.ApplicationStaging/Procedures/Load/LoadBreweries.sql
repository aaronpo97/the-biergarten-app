CREATE PROCEDURE Load.LoadBreweries
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @UserCount INT = (SELECT COUNT(*) FROM Auth.UserAccount);

    IF @UserCount = 0
        THROW 50000, 'Cannot load breweries without any registered users.', 1;

    -- Resolves each staged brewery's city by natural key (CityName + ISO3166_2), mirroring
    -- LocationRepository.GetCityIdAsync, and round-robins PostedByID across the loaded users in
    -- the same stable order BiergartenDataSeeder used (staging identity order on both sides).
    -- Materialized once into a temp table so NEWID() is evaluated once per row and the same
    -- BreweryPostID/BreweryPostLocationID pairing lands in both downstream inserts.
    ;WITH RankedUsers AS (
        SELECT UserAccountID, ROW_NUMBER() OVER (ORDER BY UserAccountID) - 1 AS UserRank
        FROM Auth.UserAccount
    ),
    RankedBreweries AS (
        SELECT
            sb.BreweryID,
            sb.NameEn,
            sb.DescriptionEn,
            sb.AddressLine1,
            sb.PostalCode,
            sb.Longitude,
            sb.Latitude,
            sc.CityName,
            sc.Iso3166_2,
            ROW_NUMBER() OVER (ORDER BY sb.BreweryID) - 1 AS BreweryRank
        FROM Load.StagingBrewery sb
        JOIN Load.StagingCity sc ON sc.CityID = sb.CityID
    )
    SELECT
        NEWID() AS BreweryPostID,
        NEWID() AS BreweryPostLocationID,
        rb.BreweryID AS StagingBreweryID,
        ru.UserAccountID AS PostedByID,
        rb.NameEn AS BreweryName,
        rb.DescriptionEn AS [Description],
        c.CityID,
        rb.AddressLine1,
        rb.PostalCode,
        rb.Latitude,
        rb.Longitude
    INTO #ResolvedBreweries
    FROM RankedBreweries rb
    JOIN RankedUsers ru ON ru.UserRank = rb.BreweryRank % @UserCount
    JOIN Geolocation.StateProvince sp ON sp.ISO3166_2 = rb.Iso3166_2
    JOIN Geolocation.City c ON c.StateProvinceID = sp.StateProvinceID AND c.CityName = rb.CityName;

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
