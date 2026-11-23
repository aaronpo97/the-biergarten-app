CREATE TABLE [Generated].[Beer] (
   [BeerID]                  INT              IDENTITY (1, 1) NOT NULL,
   [BreweryID]               INT              NOT NULL,
   [BeerStyleID]             INT              NOT NULL,
   -- Matches Beer.BeerPost.Name.
   [Name]                    NVARCHAR (100)   NOT NULL,
   [Description]             NVARCHAR (MAX)   NOT NULL,
   -- Matches Beer.BeerPost.ABV / IBU; bounds mirror Reference.BeerStyle checks.
   [Abv]                     DECIMAL (4, 2)   NOT NULL,
   [Ibu]                     INT              NOT NULL,
   -- Generation metadata.
   [GenerationBatchID]       UNIQUEIDENTIFIER NOT NULL,
   [GenerationModel]         NVARCHAR (100)   NOT NULL,
   [GenerationPromptVersion] NVARCHAR (50)    NOT NULL,
   [GeneratedAt]             DATETIME2        DEFAULT SYSUTCDATETIME() NOT NULL,
   CONSTRAINT PK_GeneratedBeer PRIMARY KEY ([BeerID]),
   CONSTRAINT FK_GeneratedBeer_Brewery FOREIGN KEY ([BreweryID]) REFERENCES [Generated].[Brewery] ([BreweryID]),
   CONSTRAINT FK_GeneratedBeer_BeerStyle FOREIGN KEY ([BeerStyleID]) REFERENCES [Reference].[BeerStyle] ([BeerStyleID]),
   CONSTRAINT FK_GeneratedBeer_GenerationBatch FOREIGN KEY ([GenerationBatchID]) REFERENCES [Metadata].[GenerationBatch] ([GenerationBatchID]),
   CONSTRAINT CK_GeneratedBeerAbv CHECK ([Abv] BETWEEN 0 AND 67),
   CONSTRAINT CK_GeneratedBeerIbu CHECK ([Ibu] BETWEEN 0 AND 120)
);


GO
CREATE INDEX IX_GeneratedBeer_BreweryID
   ON [Generated].[Beer]([BreweryID]);


GO
CREATE INDEX IX_GeneratedBeer_BeerStyleID
   ON [Generated].[Beer]([BeerStyleID]);


GO
CREATE INDEX IX_GeneratedBeer_GenerationBatchID
   ON [Generated].[Beer]([GenerationBatchID]);
