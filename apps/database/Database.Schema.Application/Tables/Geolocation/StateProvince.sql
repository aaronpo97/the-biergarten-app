CREATE TABLE [Geolocation].[StateProvince]
(
    [StateProvinceID]   UNIQUEIDENTIFIER
        CONSTRAINT DF_StateProvinceID DEFAULT NEWSEQUENTIALID(),

    [StateProvinceName] NVARCHAR(100)    NOT NULL,

    [CountryID]         UNIQUEIDENTIFIER NOT NULL,

    [ISO3166_2]         CHAR(6)          NOT NULL,

    [RowVersion]        ROWVERSION,

    CONSTRAINT PK_StateProvince
        PRIMARY KEY ([StateProvinceID]),

    CONSTRAINT AK_StateProvince_ISO3166_2
        UNIQUE ([ISO3166_2]),

    CONSTRAINT AK_StateProvince_Country
        UNIQUE ([CountryID], [StateProvinceName]),

    CONSTRAINT FK_StateProvince_Country
        FOREIGN KEY ([CountryID])
            REFERENCES [Geolocation].[Country] ([CountryID])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'ISO 3166-2 country-subdivision code (e.g. ''US-CA'' for California, ''CA-ON'' for Ontario).',
     @level0type = N'SCHEMA', @level0name = N'Geolocation',
     @level1type = N'TABLE', @level1name = N'StateProvince',
     @level2type = N'COLUMN', @level2name = N'ISO3166_2';
GO

CREATE
    NONCLUSTERED INDEX IX_StateProvince_Country
    ON [Geolocation].[StateProvince] ([CountryID]);
