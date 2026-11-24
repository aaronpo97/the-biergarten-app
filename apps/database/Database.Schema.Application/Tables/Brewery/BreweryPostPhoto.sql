CREATE TABLE [Brewery].[BreweryPostPhoto]
(
    [BreweryPostPhotoID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BreweryPostPhotoID DEFAULT NEWSEQUENTIALID(),

    [BreweryPostID]      UNIQUEIDENTIFIER NOT NULL,

    [PhotoID]            UNIQUEIDENTIFIER NOT NULL,

    [LinkedAt]           DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BreweryPostPhoto_LinkedAt DEFAULT SYSUTCDATETIME(),

    [RowVersion]         ROWVERSION,

    CONSTRAINT PK_BreweryPostPhoto
        PRIMARY KEY ([BreweryPostPhotoID]),

    CONSTRAINT FK_BreweryPostPhoto_BreweryPost
        FOREIGN KEY ([BreweryPostID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BreweryPostPhoto_Photo
        FOREIGN KEY ([PhotoID])
            REFERENCES [Media].[Photo] ([PhotoID])
            ON DELETE CASCADE,

    CONSTRAINT AK_BreweryPostPhoto_BreweryPost_Photo
        UNIQUE ([BreweryPostID], [PhotoID])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'All photos linked to a brewery post are deleted if the post is deleted.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryPostPhoto';
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPostPhoto_Photo
    ON [Brewery].[BreweryPostPhoto] ([PhotoID]);
