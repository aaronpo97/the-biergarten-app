CREATE TABLE [Geolocation].[City]
(
    [CityID]          UNIQUEIDENTIFIER
        CONSTRAINT DF_CityID DEFAULT NEWSEQUENTIALID(),

    [CityName]        NVARCHAR(100)    NOT NULL,

    [StateProvinceID] UNIQUEIDENTIFIER NOT NULL,

    [RowVersion]      ROWVERSION,

    CONSTRAINT PK_City
        PRIMARY KEY ([CityID]),

    CONSTRAINT FK_City_StateProvince
        FOREIGN KEY ([StateProvinceID])
            REFERENCES [Geolocation].[StateProvince] ([StateProvinceID]),

    CONSTRAINT AK_CityStateProvince UNIQUE ([StateProvinceID], [CityName])
);
GO

