CREATE TABLE [Brewery].[FeaturedBrewerySelectionStrategy]
(
    [FeaturedBrewerySelectionStrategyID] INT IDENTITY (1000, 1000),

    [Description]                        VARCHAR(32) NOT NULL,

    CONSTRAINT PK_FeaturedBrewerySelectionStrategy
        PRIMARY KEY ([FeaturedBrewerySelectionStrategyID]),

    CONSTRAINT AK_FeaturedBrewerySelectionStrategy_Description
        UNIQUE ([Description])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The ways a featured brewery can be chosen.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewerySelectionStrategy';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Name of the selection strategy.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewerySelectionStrategy',
     @level2type = N'COLUMN', @level2name = N'Description';
