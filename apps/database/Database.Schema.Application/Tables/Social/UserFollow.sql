CREATE TABLE [Social].[UserFollow]
(
    [UserFollowID]  UNIQUEIDENTIFIER
        CONSTRAINT DF_UserFollowID DEFAULT NEWSEQUENTIALID(),

    [UserAccountID] UNIQUEIDENTIFIER NOT NULL,

    [FollowingID]   UNIQUEIDENTIFIER NOT NULL,

    [CreatedAt]     DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserFollow_CreatedAt DEFAULT SYSUTCDATETIME(),

    [RowVersion]    ROWVERSION,

    CONSTRAINT PK_UserFollow
        PRIMARY KEY ([UserFollowID]),

    CONSTRAINT FK_UserFollow_UserAccount
        FOREIGN KEY ([UserAccountID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT FK_UserFollow_UserAccountFollowing
        FOREIGN KEY ([FollowingID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CK_CannotFollowOwnAccount
        CHECK ([UserAccountID] != [FollowingID]),

    CONSTRAINT UQ_UserFollow_UserAccount_FollowingID
        UNIQUE ([UserAccountID], [FollowingID])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The user account that initiates the follow (the follower).',
     @level0type = N'SCHEMA', @level0name = N'Social',
     @level1type = N'TABLE', @level1name = N'UserFollow',
     @level2type = N'COLUMN', @level2name = N'UserAccountID';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The user account being followed.',
     @level0type = N'SCHEMA', @level0name = N'Social',
     @level1type = N'TABLE', @level1name = N'UserFollow',
     @level2type = N'COLUMN', @level2name = N'FollowingID';
GO

CREATE
    NONCLUSTERED INDEX IX_UserFollow_FollowingID_UserAccount
    ON [Social].[UserFollow] ([FollowingID], [UserAccountID]);
