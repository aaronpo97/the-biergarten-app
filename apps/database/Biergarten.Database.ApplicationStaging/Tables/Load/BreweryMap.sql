-- Maps each staged brewery to the BreweryPostID that Load.LoadBreweries generates for it.
-- Load.LoadAll clears this table at the start of each load.
CREATE TABLE [Load].[BreweryMap]
(
    [StagingBreweryID] INT              NOT NULL,

    [BreweryPostID]    UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT PK_BreweryMap
        PRIMARY KEY ([StagingBreweryID]),

    CONSTRAINT AK_BreweryMap_BreweryPostID
        UNIQUE ([BreweryPostID])
);
