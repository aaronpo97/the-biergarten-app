CREATE TABLE [Brewery].[BreweryPost]
(
    [BreweryPostID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BreweryPostID DEFAULT NEWSEQUENTIALID(),

    [BreweryName]   NVARCHAR(256)    NOT NULL,

    [PostedByID]    UNIQUEIDENTIFIER NOT NULL,

    [Description]   NVARCHAR(MAX)    NOT NULL,

    [CreatedAt]     DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BreweryPost_CreatedAt DEFAULT SYSUTCDATETIME(),

    [UpdatedAt]     DATETIME2(3)     NULL,

    [RowVersion]    ROWVERSION,

    [FoundedYear]   SMALLINT         NULL,

    [BreweryTypeID] INT              NULL,

    [Website]       NVARCHAR(2048)   NULL,

    CONSTRAINT PK_BreweryPost
        PRIMARY KEY ([BreweryPostID]),

    CONSTRAINT FK_BreweryPost_UserAccount
        FOREIGN KEY ([PostedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT FK_BreweryPost_BreweryType
        FOREIGN KEY ([BreweryTypeID])
            REFERENCES [Brewery].[BreweryType] ([BreweryTypeID]),

    CONSTRAINT CK_BreweryPost_FoundedYear
        CHECK ([FoundedYear] >= 1000)
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'A user cannot be deleted if they have a brewery post.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryPost';
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPost_PostedByID
    ON [Brewery].[BreweryPost] ([PostedByID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPost_BreweryTypeID
    ON [Brewery].[BreweryPost] ([BreweryTypeID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPost_CreatedAt_BreweryPostID
    ON [Brewery].[BreweryPost] ([CreatedAt] DESC, [BreweryPostID] DESC);
