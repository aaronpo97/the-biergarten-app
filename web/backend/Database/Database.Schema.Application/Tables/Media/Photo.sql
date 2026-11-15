CREATE TABLE [Media].[Photo]
(
    [PhotoID]      UNIQUEIDENTIFIER
        CONSTRAINT DF_PhotoID DEFAULT NEWSEQUENTIALID(),

    [Hyperlink]    NVARCHAR(256),

    [UploadedByID] UNIQUEIDENTIFIER NOT NULL,

    [UploadedAt]   DATETIME2(3)     NOT NULL
        CONSTRAINT DF_Photo_UploadedAt DEFAULT SYSUTCDATETIME(),

    [RowVersion]   ROWVERSION,

    CONSTRAINT PK_Photo
        PRIMARY KEY ([PhotoID]),

    CONSTRAINT FK_Photo_UploadedBy
        FOREIGN KEY ([UploadedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'All photos must be linked to a user account; a user account cannot be deleted if they have uploaded photos.',
     @level0type = N'SCHEMA', @level0name = N'Media',
     @level1type = N'TABLE', @level1name = N'Photo';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'URL to the photo; storage is handled via filesystem or cloud service.',
     @level0type = N'SCHEMA', @level0name = N'Media',
     @level1type = N'TABLE', @level1name = N'Photo',
     @level2type = N'COLUMN', @level2name = N'Hyperlink';
GO

CREATE
    NONCLUSTERED INDEX IX_Photo_UploadedByID
    ON [Media].[Photo] ([UploadedByID]);
