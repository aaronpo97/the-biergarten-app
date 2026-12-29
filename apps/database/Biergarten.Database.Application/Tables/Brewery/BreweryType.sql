CREATE TABLE [Brewery].[BreweryType]
(
    [BreweryTypeID] INT IDENTITY (1000, 1000),

    [Description]   VARCHAR(32) NOT NULL,

    CONSTRAINT PK_BreweryType
        PRIMARY KEY ([BreweryTypeID]),

    CONSTRAINT AK_BreweryType_Description
        UNIQUE ([Description])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The kinds of brewery.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryType';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Name of the brewery type.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryType',
     @level2type = N'COLUMN', @level2name = N'Description';
