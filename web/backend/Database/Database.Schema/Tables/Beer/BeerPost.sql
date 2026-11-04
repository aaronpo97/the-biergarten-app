CREATE TABLE [Beer].[BeerPost]
(
    [BeerPostID]  UNIQUEIDENTIFIER
        CONSTRAINT DF_BeerPostID DEFAULT NEWSEQUENTIALID(),

    [Name]        NVARCHAR(100)    NOT NULL,

    [Description] NVARCHAR(MAX)    NOT NULL,

    [ABV]         DECIMAL(4, 2)    NOT NULL,

    [IBU]         INT              NOT NULL,

    [PostedByID]  UNIQUEIDENTIFIER NOT NULL,

    [BeerStyleID] UNIQUEIDENTIFIER NOT NULL,

    [BrewedByID]  UNIQUEIDENTIFIER NOT NULL,

    [CreatedAt]   DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BeerPost_CreatedAt DEFAULT SYSUTCDATETIME(),

    [UpdatedAt]   DATETIME2(3),

    [RowVersion]  ROWVERSION,

    CONSTRAINT PK_BeerPost
        PRIMARY KEY ([BeerPostID]),

    CONSTRAINT FK_BeerPost_PostedBy
        FOREIGN KEY ([PostedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT FK_BeerPost_BeerStyle
        FOREIGN KEY ([BeerStyleID])
            REFERENCES [Beer].[BeerStyle] ([BeerStyleID]),

    CONSTRAINT FK_BeerPost_Brewery
        FOREIGN KEY ([BrewedByID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID]),

    CONSTRAINT CHK_BeerPost_ABV
        CHECK ([ABV] >= 0 AND [ABV] <= 67),

    CONSTRAINT CHK_BeerPost_IBU
        CHECK ([IBU] >= 0 AND [IBU] <= 120)
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Alcohol By Volume, as a percentage (typically 0-67).',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPost',
     @level2type = N'COLUMN', @level2name = N'ABV';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'International Bitterness Units (typically 0-120).',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPost',
     @level2type = N'COLUMN', @level2name = N'IBU';
GO

CREATE
    NONCLUSTERED INDEX IX_BeerPost_PostedBy
    ON [Beer].[BeerPost] ([PostedByID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BeerPost_BeerStyle
    ON [Beer].[BeerPost] ([BeerStyleID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BeerPost_BrewedBy
    ON [Beer].[BeerPost] ([BrewedByID]);
