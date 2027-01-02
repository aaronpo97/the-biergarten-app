CREATE TABLE [Generated].[Brewery] (
   [BreweryID]               INT              IDENTITY (1, 1) NOT NULL,
   [CityID]                  INT              NOT NULL,
   [NameEn]                  NVARCHAR (200)   NOT NULL,
   -- Generation prompt requests 225-300 words.
   [DescriptionEn]           NVARCHAR (MAX)   NOT NULL,
   [NameLocal]               NVARCHAR (200)   NOT NULL,
   [DescriptionLocal]        NVARCHAR (MAX)   NOT NULL,
   -- Single brewery address embedded directly.
   [AddressLine1]            NVARCHAR (200)   NOT NULL,
   [PostalCode]              NVARCHAR (20)    NOT NULL,
   -- Scalar coordinates; converted to GEOGRAPHY during ETL.
   [Longitude]               DECIMAL (10, 7)  NOT NULL,
   [Latitude]                DECIMAL (10, 7)  NOT NULL,
   [PostedByUserAccountID]   UNIQUEIDENTIFIER NOT NULL,
   -- The load uses this value as Brewery.BreweryPost.BreweryPostID, so it finds the same post
   -- after a user edits it. The default also gives an ID to rows from before this column.
   [BreweryPostID]           UNIQUEIDENTIFIER CONSTRAINT DF_GeneratedBrewery_BreweryPostID DEFAULT NEWID() NOT NULL,
   -- The request leads to the prompts, the batch, and the model.
   [GenerationRequestID]     UNIQUEIDENTIFIER NOT NULL,
   [GeneratedAt]             DATETIME2        DEFAULT SYSUTCDATETIME() NOT NULL,
   -- NULL only in rows from before these columns.
   [FoundedYear]             SMALLINT         NULL,
   -- The load finds the Brewery.BreweryType row by this name.
   [BreweryType]             VARCHAR(32)      NULL,
   [Website]                 NVARCHAR(2048)   NULL,
   CONSTRAINT PK_GeneratedBrewery PRIMARY KEY ([BreweryID]),
   CONSTRAINT FK_GeneratedBrewery_City FOREIGN KEY ([CityID]) REFERENCES [Reference].[City] ([CityID]),
   CONSTRAINT FK_GeneratedBrewery_PostedByUser FOREIGN KEY ([PostedByUserAccountID]) REFERENCES [Generated].[User] ([UserAccountID]),
   CONSTRAINT AK_GeneratedBreweryBreweryPostID UNIQUE ([BreweryPostID]),
   CONSTRAINT AK_GeneratedBreweryGenerationRequestID UNIQUE ([GenerationRequestID]),
   CONSTRAINT FK_GeneratedBrewery_GenerationRequest FOREIGN KEY ([GenerationRequestID]) REFERENCES [Metadata].[GenerationRequest] ([GenerationRequestID]),
   CONSTRAINT CK_GeneratedBreweryBreweryType CHECK ([BreweryType] IN ('Microbrewery', 'Brewpub', 'Large-scale', 'Contract')),
   CONSTRAINT CK_GeneratedBreweryLongitude CHECK ([Longitude] BETWEEN -180 AND 180),
   CONSTRAINT CK_GeneratedBreweryLatitude CHECK ([Latitude] BETWEEN -90 AND 90)
);


GO
CREATE INDEX IX_GeneratedBrewery_CityID
   ON [Generated].[Brewery]([CityID]);


GO
CREATE INDEX IX_GeneratedBrewery_PostedByUserAccountID
   ON [Generated].[Brewery]([PostedByUserAccountID]);
