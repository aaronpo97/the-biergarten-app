CREATE PROCEDURE Load.LoadAll
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM Load.BreweryMap;

    EXEC Load.LoadGeography;
    EXEC Load.LoadUsers;
    EXEC Load.LoadBreweries;
    EXEC Load.LoadBeerStyles;
    EXEC Load.LoadBeers;

    COMMIT TRANSACTION;
END
