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
    LEFT JOIN Load.StagingBrewery sbr ON sbr.BreweryID = sb.BreweryID
    LEFT JOIN Brewery.BreweryPost bp ON bp.BreweryPostID = sbr.BreweryPostID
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

    -- Designed fallback (docs/pipeline/roadmap.md, section 10): staged beers that have the same
    -- brewery and name load as one beer post, from the lowest staging BeerID.
    DECLARE @DuplicateCount INT = (
        SELECT COUNT(*)
        FROM (
            SELECT ROW_NUMBER() OVER (
                PARTITION BY BreweryPostID, [Name]
                ORDER BY StagingBeerID) AS KeyRow
            FROM #ResolvedBeers
        ) k
        WHERE k.KeyRow > 1);

    IF @DuplicateCount > 0
        RAISERROR(
            N'Load.LoadBeers skipped %d staged beer(s) that have the brewery and name of another staged beer.',
            0, 1, @DuplicateCount) WITH NOWAIT;

    -- The user who posted the brewery also posts its beers.
    INSERT INTO Beer.BeerPost
        ([Name], [Description], ABV, IBU, PostedByID, BeerStyleID, BrewedByID)
    SELECT k.[Name], k.[Description], k.Abv, k.Ibu, k.PostedByID, k.BeerStyleID, k.BreweryPostID
    FROM (
        SELECT
            rb.*,
            ROW_NUMBER() OVER (
                PARTITION BY rb.BreweryPostID, rb.[Name]
                ORDER BY rb.StagingBeerID) AS KeyRow
        FROM #ResolvedBeers rb
        WHERE NOT EXISTS (
            SELECT 1
            FROM Beer.BeerPost bp
            WHERE bp.BrewedByID = rb.BreweryPostID AND bp.[Name] = rb.[Name])
    ) k
    WHERE k.KeyRow = 1;

    DROP TABLE #ResolvedBeers;
END
