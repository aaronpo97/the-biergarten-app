CREATE TABLE [Social].[UserAvatar]
(
    [UserAvatarID]  UNIQUEIDENTIFIER
        CONSTRAINT DF_UserAvatarID DEFAULT NEWSEQUENTIALID(),

    [UserProfileID] UNIQUEIDENTIFIER NOT NULL,

    [PhotoID]       UNIQUEIDENTIFIER NOT NULL,

    [ValidFrom]     DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserAvatar_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]       DATETIME2(3)     NULL,

    [RowVersion]    ROWVERSION,

    CONSTRAINT PK_UserAvatar PRIMARY KEY ([UserAvatarID]),

    CONSTRAINT FK_UserAvatar_UserProfile
        FOREIGN KEY ([UserProfileID])
            REFERENCES [Social].[UserProfile] ([UserProfileID])
            ON DELETE CASCADE,

    CONSTRAINT FK_UserAvatar_Photo
        FOREIGN KEY ([PhotoID])
            REFERENCES [Media].[Photo] ([PhotoID])
            ON DELETE NO ACTION
            ON UPDATE NO ACTION,

    CONSTRAINT CK_UserAvatar_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates the avatar is currently active.',
     @level0type = N'SCHEMA', @level0name = N'Social',
     @level1type = N'TABLE', @level1name = N'UserAvatar',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active avatar per profile
CREATE UNIQUE NONCLUSTERED INDEX UX_UserAvatar_ActiveOne
    ON [Social].[UserAvatar] ([UserProfileID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_UserAvatar_Photo
    ON [Social].[UserAvatar] ([PhotoID]);
GO

CREATE NONCLUSTERED INDEX IX_UserAvatar_Profile
    ON [Social].[UserAvatar] ([UserProfileID]);
