CREATE TABLE [Geolocation].[Country]
(
    [CountryID]   UNIQUEIDENTIFIER
        CONSTRAINT DF_CountryID DEFAULT NEWSEQUENTIALID(),

    [CountryName] NVARCHAR(100) NOT NULL,

    [ISO3166_1]   CHAR(2)       NOT NULL,

    [RowVersion]  ROWVERSION,

    CONSTRAINT PK_Country
        PRIMARY KEY ([CountryID]),

    CONSTRAINT AK_Country_ISO3166_1
        UNIQUE ([ISO3166_1]),

    CONSTRAINT AK_Country_CountryName
        UNIQUE ([CountryName])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'ISO 3166-1 alpha-2 country code.',
     @level0type = N'SCHEMA', @level0name = N'Geolocation',
     @level1type = N'TABLE', @level1name = N'Country',
     @level2type = N'COLUMN', @level2name = N'ISO3166_1';
