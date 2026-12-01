CREATE PROCEDURE Load.LoadBeerStyles
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- One-shot load: AK_ReferenceBeerStyleName makes each staged name unique, and
    -- AK_BeerStyle_StyleName rejects a second load.
    INSERT INTO Beer.BeerStyle (StyleName, [Description])
    SELECT sbs.StyleName, sbs.[Description]
    FROM Load.StagingBeerStyle sbs;
END
