CREATE TABLE [Geolocation].[City]
(
    [CityID]          INT IDENTITY (100, 100),

    [CityName]        NVARCHAR(100)    NOT NULL,

    [StateProvinceID] INT NOT NULL,

    CONSTRAINT PK_City
        PRIMARY KEY ([CityID]),

    CONSTRAINT FK_City_StateProvince
        FOREIGN KEY ([StateProvinceID])
            REFERENCES [Geolocation].[StateProvince] ([StateProvinceID]),

    CONSTRAINT AK_CityStateProvince UNIQUE ([StateProvinceID], [CityName])
);
GO

