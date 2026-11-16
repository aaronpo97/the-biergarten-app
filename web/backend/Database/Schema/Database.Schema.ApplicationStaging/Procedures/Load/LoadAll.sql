CREATE PROCEDURE Load.LoadAll
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    EXEC Load.LoadGeography;
    EXEC Load.LoadUsers;
    EXEC Load.LoadBreweries;

    COMMIT TRANSACTION;
END
