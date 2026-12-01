CREATE PROCEDURE Load.LoadBreweries
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- The pipeline assigns each BreweryPostID. A user can edit the name and address of a loaded
    -- brewery, so they cannot identify it.
    SELECT
        sb.BreweryPostID,
        sb.PostedByUserAccountID AS PostedByID,
        sb.NameEn AS BreweryName,
        sb.DescriptionEn AS [Description],
        c.CityID,
        sb.AddressLine1,
        sb.PostalCode,
        sb.Latitude,
        sb.Longitude
    INTO #NewBreweries
    FROM Load.StagingBrewery sb
    JOIN Load.StagingCity sc ON sc.CityID = sb.CityID
    JOIN Geolocation.StateProvince sp ON sp.ISO3166_2 = sc.Iso3166_2
    JOIN Geolocation.City c ON c.StateProvinceID = sp.StateProvinceID AND c.CityName = sc.CityName
    WHERE NOT EXISTS (
        SELECT 1 FROM Brewery.BreweryPost bp WHERE bp.BreweryPostID = sb.BreweryPostID);

    INSERT INTO Brewery.BreweryPost (BreweryPostID, BreweryName, PostedByID, [Description])
    SELECT BreweryPostID, BreweryName, PostedByID, [Description]
    FROM #NewBreweries;

    INSERT INTO Brewery.BreweryPostLocation
        (BreweryPostLocationID, BreweryPostID, AddressLine1, PostalCode, CityID, Coordinates)
    SELECT
        NEWID(), BreweryPostID, AddressLine1, PostalCode, CityID,
        geography::Point(Latitude, Longitude, 4326)
    FROM #NewBreweries;

    DROP TABLE #NewBreweries;
END
