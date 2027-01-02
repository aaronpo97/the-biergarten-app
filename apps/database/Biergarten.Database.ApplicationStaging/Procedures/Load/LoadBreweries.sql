CREATE PROCEDURE Load.LoadBreweries
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- A type name with no match must stop the load, not load as NULL.
    IF EXISTS (
        SELECT 1 FROM Load.StagingBrewery sb
        WHERE sb.BreweryType IS NOT NULL
          AND NOT EXISTS (
              SELECT 1 FROM Brewery.BreweryType bt WHERE bt.[Description] = sb.BreweryType))
        THROW 50000, 'A staged brewery has a type that is not in Brewery.BreweryType.', 1;

    -- The pipeline assigns each BreweryPostID. A user can edit the name and address of a loaded
    -- brewery, so they cannot identify it.
    SELECT
        sb.BreweryPostID,
        sb.PostedByUserAccountID AS PostedByID,
        sb.NameEn AS BreweryName,
        sb.DescriptionEn AS [Description],
        sb.FoundedYear,
        bt.BreweryTypeID,
        sb.Website,
        c.CityID,
        sb.AddressLine1,
        sb.PostalCode,
        sb.Latitude,
        sb.Longitude
    INTO #NewBreweries
    FROM Load.StagingBrewery sb
    LEFT JOIN Brewery.BreweryType bt ON bt.[Description] = sb.BreweryType
    JOIN Load.StagingCity sc ON sc.CityID = sb.CityID
    JOIN Geolocation.StateProvince sp ON sp.ISO3166_2 = sc.Iso3166_2
    JOIN Geolocation.City c ON c.StateProvinceID = sp.StateProvinceID AND c.CityName = sc.CityName
    WHERE NOT EXISTS (
        SELECT 1 FROM Brewery.BreweryPost bp WHERE bp.BreweryPostID = sb.BreweryPostID);

    INSERT INTO Brewery.BreweryPost
        (BreweryPostID, BreweryName, PostedByID, [Description], FoundedYear, BreweryTypeID, Website)
    SELECT BreweryPostID, BreweryName, PostedByID, [Description], FoundedYear, BreweryTypeID, Website
    FROM #NewBreweries;

    INSERT INTO Brewery.BreweryPostLocation
        (BreweryPostLocationID, BreweryPostID, AddressLine1, PostalCode, CityID, Coordinates)
    SELECT
        NEWID(), BreweryPostID, AddressLine1, PostalCode, CityID,
        geography::Point(Latitude, Longitude, 4326)
    FROM #NewBreweries;

    DROP TABLE #NewBreweries;
END
