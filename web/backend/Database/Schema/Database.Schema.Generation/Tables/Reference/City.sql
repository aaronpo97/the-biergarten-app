CREATE TABLE [Reference].[City] (
   [CityID]                       INT             IDENTITY (1, 1) NOT NULL,
   [CityName]                     NVARCHAR (100)  NOT NULL,
   [StateProvince]                NVARCHAR (100)  NOT NULL,
   [Iso3166_2]                    NVARCHAR (10)   NOT NULL,
   [Country]                      NVARCHAR (100)  NOT NULL,
   [Iso3166_1]                    NVARCHAR (2)    NOT NULL,
   [Longitude]                    DECIMAL (10, 7) NOT NULL,
   [Latitude]                     DECIMAL (10, 7) NOT NULL,
   -- Curated geographic metadata retained as JSON.
   [LocalLanguagesJson]           NVARCHAR (MAX)  NOT NULL,
   [PostalCodeCountryFormatRegex] NVARCHAR (500)  NOT NULL,
   [PostalCodeCityRegexJson]      NVARCHAR (MAX)  NOT NULL,
   CONSTRAINT PK_ReferenceCity PRIMARY KEY ([CityID]),
   CONSTRAINT AK_ReferenceCityLocation UNIQUE ([CityName], [StateProvince], [Iso3166_2], [Country]),
   CONSTRAINT CK_ReferenceCityLongitude CHECK ([Longitude] BETWEEN -180 AND 180),
   CONSTRAINT CK_ReferenceCityLatitude CHECK ([Latitude] BETWEEN -90 AND 90),
   CONSTRAINT CK_ReferenceCityLanguagesJson CHECK (ISJSON([LocalLanguagesJson]) = 1),
   CONSTRAINT CK_ReferenceCityPostalJson CHECK (ISJSON([PostalCodeCityRegexJson]) = 1)
);
