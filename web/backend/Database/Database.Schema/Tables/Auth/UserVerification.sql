CREATE TABLE [Auth].[UserVerification]
(
    [UserVerificationID]   UNIQUEIDENTIFIER
        CONSTRAINT DF_UserVerificationID DEFAULT NEWID(),

    [UserAccountID]        UNIQUEIDENTIFIER NOT NULL,

    [VerificationDateTime] DATETIME         NOT NULL
        CONSTRAINT DF_VerificationDateTime DEFAULT GETDATE(),

    [RowVersion]           ROWVERSION,

    CONSTRAINT PK_UserVerification
        PRIMARY KEY ([UserVerificationID]),

    CONSTRAINT FK_UserVerification_UserAccount
        FOREIGN KEY ([UserAccountID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE CASCADE,

    CONSTRAINT AK_UserVerification_UserAccountID
        UNIQUE ([UserAccountID])
);
GO

EXEC sp_addextendedproperty
    @name = N'MS_Description',
    @value = N'Verification data is deleted when the owning user account is deleted.',
    @level0type = N'SCHEMA', @level0name = N'Auth',
    @level1type = N'TABLE', @level1name = N'UserVerification';
GO

CREATE
    NONCLUSTERED INDEX IX_UserVerification_UserAccount
    ON [Auth].[UserVerification] ([UserAccountID]);
