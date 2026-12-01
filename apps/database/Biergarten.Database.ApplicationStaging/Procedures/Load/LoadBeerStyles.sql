CREATE PROCEDURE Load.LoadBeerStyles
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    INSERT INTO Beer.BeerStyle (StyleName, [Description])
    SELECT sbs.StyleName, sbs.[Description]
    FROM Load.StagingBeerStyle sbs
    WHERE NOT EXISTS (
        SELECT 1 FROM Beer.BeerStyle bs WHERE bs.StyleName = sbs.StyleName);
END
