CREATE TABLE [Brewery].[FeaturedBrewery]
(
    [FeaturedBreweryID] UNIQUEIDENTIFIER
        CONSTRAINT DF_FeaturedBrewery_FeaturedBreweryID DEFAULT NEWSEQUENTIALID(),

    [BreweryPostID]     UNIQUEIDENTIFIER NULL,

    [ValidFrom]         DATETIME2(3)     NOT NULL
        CONSTRAINT DF_FeaturedBrewery_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]           DATETIME2(3)     NOT NULL,

    [FeaturedBrewerySelectionStrategyID] INT NOT NULL,

    [CreatedAt]         DATETIME2(3)     NOT NULL
        CONSTRAINT DF_FeaturedBrewery_CreatedAt DEFAULT SYSUTCDATETIME(),

    [RowVersion]        ROWVERSION,

    CONSTRAINT CK_FeaturedBrewery_ValidTo
        CHECK ([ValidTo] > [ValidFrom]),

    CONSTRAINT PK_FeaturedBrewery
        PRIMARY KEY ([FeaturedBreweryID]),

    CONSTRAINT FK_FeaturedBrewery_BreweryPost
        FOREIGN KEY ([BreweryPostID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID])
            ON DELETE SET NULL,

    CONSTRAINT FK_FeaturedBrewery_FeaturedBrewerySelectionStrategy
        FOREIGN KEY ([FeaturedBrewerySelectionStrategyID])
            REFERENCES [Brewery].[FeaturedBrewerySelectionStrategy] ([FeaturedBrewerySelectionStrategyID]),

    CONSTRAINT UQ_FeaturedBrewery_ValidFrom
        UNIQUE ([ValidFrom]),

    CONSTRAINT UQ_FeaturedBrewery_ValidTo
        UNIQUE ([ValidTo])
);
GO

CREATE NONCLUSTERED INDEX IX_FeaturedBrewery_BreweryPostID
    ON [Brewery].[FeaturedBrewery] ([BreweryPostID]);
GO

CREATE NONCLUSTERED INDEX IX_FeaturedBrewery_FeaturedBrewerySelectionStrategyID
    ON [Brewery].[FeaturedBrewery] ([FeaturedBrewerySelectionStrategyID]);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The brewery featured during each time window.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewery';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'NULL indicates the featured brewery was deleted.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewery',
     @level2type = N'COLUMN', @level2name = N'BreweryPostID';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Start of the window in UTC, inclusive.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewery',
     @level2type = N'COLUMN', @level2name = N'ValidFrom';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the window in UTC, exclusive.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'FeaturedBrewery',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
