CREATE TABLE [Auth].[UserCredential]
(
    [UserCredentialID] UNIQUEIDENTIFIER
        CONSTRAINT DF_UserCredentialID DEFAULT NEWSEQUENTIALID(),

    [UserAccountID]    UNIQUEIDENTIFIER NOT NULL,

    [CreatedAt]        DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserCredential_CreatedAt DEFAULT SYSUTCDATETIME(),

    [Expiry]           DATETIME2(3)     NOT NULL
        CONSTRAINT DF_UserCredential_Expiry DEFAULT DATEADD(DAY, 90, SYSUTCDATETIME()),

    [Hash]             NVARCHAR(256)    NOT NULL,

    [IsRevoked]        BIT              NOT NULL
        CONSTRAINT DF_UserCredential_IsRevoked DEFAULT 0,

    [RevokedAt]        DATETIME2(3)     NULL,

    [RowVersion]       ROWVERSION,

    CONSTRAINT PK_UserCredential
        PRIMARY KEY ([UserCredentialID]),

    CONSTRAINT FK_UserCredential_UserAccount
        FOREIGN KEY ([UserAccountID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE CASCADE
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Credentials are deleted when the owning user account is deleted.',
     @level0type = N'SCHEMA', @level0name = N'Auth',
     @level1type = N'TABLE', @level1name = N'UserCredential';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Password hash produced using Argon2.',
     @level0type = N'SCHEMA', @level0name = N'Auth',
     @level1type = N'TABLE', @level1name = N'UserCredential',
     @level2type = N'COLUMN', @level2name = N'Hash';
GO


CREATE
    NONCLUSTERED INDEX IX_UserCredential_Account_Active
    ON [Auth].[UserCredential] ([UserAccountID], [IsRevoked], [Expiry])
    INCLUDE ([Hash]);
