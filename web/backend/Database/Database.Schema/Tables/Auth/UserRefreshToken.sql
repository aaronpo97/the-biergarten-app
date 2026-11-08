CREATE TABLE [Auth].[UserRefreshToken]
(
    [UserRefreshTokenID] UNIQUEIDENTIFIER
        CONSTRAINT DF_UserRefreshTokenID DEFAULT NEWSEQUENTIALID(),

    [UserAccountID]      UNIQUEIDENTIFIER NOT NULL,

    [CreatedAt]          DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserRefreshToken_CreatedAt DEFAULT SYSUTCDATETIME(),

    [Expiry]             DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserRefreshToken_Expiry DEFAULT DATEADD(DAY, 21, SYSUTCDATETIME()),

    [Hash]               NVARCHAR(256)    NOT NULL,

    [RevokedAt]          DATETIME2(3)     NULL,

    [RowVersion]         ROWVERSION,

    CONSTRAINT PK_UserRefreshToken
        PRIMARY KEY ([UserRefreshTokenID]),

    CONSTRAINT FK_UserRefreshToken_UserAccount
        FOREIGN KEY ([UserAccountID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE CASCADE
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Refresh tokens are deleted when the owning user account is deleted.',
     @level0type = N'SCHEMA', @level0name = N'Auth',
     @level1type = N'TABLE', @level1name = N'UserRefreshToken';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'SHA-256 hash of the refresh token; the token itself is never stored.',
     @level0type = N'SCHEMA', @level0name = N'Auth',
     @level1type = N'TABLE', @level1name = N'UserRefreshToken',
     @level2type = N'COLUMN', @level2name = N'Hash';
GO


CREATE
    NONCLUSTERED INDEX IX_UserRefreshToken_Account_Active
    ON [Auth].[UserRefreshToken] ([UserAccountID], [RevokedAt], [Expiry])
    INCLUDE ([Hash]);
GO

CREATE UNIQUE
    NONCLUSTERED INDEX IX_UserRefreshToken_Hash
    ON [Auth].[UserRefreshToken] ([Hash]);

