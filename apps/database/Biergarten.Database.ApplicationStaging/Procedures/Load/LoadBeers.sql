CREATE PROCEDURE Load.LoadBeers
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- LEFT JOINs keep each beer that has no loaded brewery or style, so that the check below
    -- can reject it. An inner join would silently skip it.
    SELECT
        sb.BeerID AS StagingBeerID,
        sb.[Name],
        sb.[Description],
        sb.Abv,
        sb.Ibu,
        bp.PostedByID,
        bs.BeerStyleID,
        bp.BreweryPostID
    INTO #ResolvedBeers
    FROM Load.StagingBeer sb
    LEFT JOIN Load.BreweryMap bm ON bm.StagingBreweryID = sb.BreweryID
    LEFT JOIN Brewery.BreweryPost bp ON bp.BreweryPostID = bm.BreweryPostID
    LEFT JOIN Load.StagingBeerStyle sbs ON sbs.BeerStyleID = sb.BeerStyleID
    LEFT JOIN Beer.BeerStyle bs ON bs.StyleName = sbs.StyleName;

    DECLARE @ErrorMessage NVARCHAR(2048);

    SELECT TOP (1)
        @ErrorMessage = CONCAT(
            N'Cannot load beer ''', [Name], N''' (staging BeerID ', StagingBeerID, N'): ',
            CASE
                WHEN BreweryPostID IS NULL AND BeerStyleID IS NULL
                    THEN N'its brewery and its style did not load.'
                WHEN BreweryPostID IS NULL THEN N'its brewery did not load.'
                ELSE N'its style did not load.'
            END)
    FROM #ResolvedBeers
    WHERE BreweryPostID IS NULL OR BeerStyleID IS NULL
    ORDER BY StagingBeerID;

    IF @ErrorMessage IS NOT NULL
        THROW 50000, @ErrorMessage, 1;

    -- The user who posted the brewery also posts its beers.
    INSERT INTO Beer.BeerPost
        ([Name], [Description], ABV, IBU, PostedByID, BeerStyleID, BrewedByID)
    SELECT [Name], [Description], Abv, Ibu, PostedByID, BeerStyleID, BreweryPostID
    FROM #ResolvedBeers;

    DROP TABLE #ResolvedBeers;
END
