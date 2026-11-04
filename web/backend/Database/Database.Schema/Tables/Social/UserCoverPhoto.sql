CREATE TABLE [Social].[UserCoverPhoto]
(
    [UserCoverPhotoID] UNIQUEIDENTIFIER
        CONSTRAINT DF_UserCoverPhotoID DEFAULT NEWSEQUENTIALID(),

    [UserProfileID]    UNIQUEIDENTIFIER NOT NULL,

    [PhotoID]          UNIQUEIDENTIFIER NOT NULL,

    [ValidFrom]        DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserCoverPhoto_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]          DATETIME2(3)     NULL,

    [RowVersion]       ROWVERSION,

    CONSTRAINT PK_UserCoverPhoto PRIMARY KEY ([UserCoverPhotoID]),

    CONSTRAINT FK_UserCoverPhoto_UserProfile
        FOREIGN KEY ([UserProfileID])
            REFERENCES [Social].[UserProfile] ([UserProfileID])
            ON DELETE CASCADE,

    CONSTRAINT FK_UserCoverPhoto_Photo
        FOREIGN KEY ([PhotoID])
            REFERENCES [Media].[Photo] ([PhotoID])
            ON DELETE NO ACTION
            ON UPDATE NO ACTION,

    CONSTRAINT CK_UserCoverPhoto_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates the cover photo is currently active.',
     @level0type = N'SCHEMA', @level0name = N'Social',
     @level1type = N'TABLE', @level1name = N'UserCoverPhoto',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active cover photo per profile
CREATE UNIQUE NONCLUSTERED INDEX UX_UserCoverPhoto_ActiveOne
    ON [Social].[UserCoverPhoto] ([UserProfileID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_UserCoverPhoto_Photo
    ON [Social].[UserCoverPhoto] ([PhotoID]);
GO

CREATE NONCLUSTERED INDEX IX_UserCoverPhoto_Profile
    ON [Social].[UserCoverPhoto] ([UserProfileID]);
