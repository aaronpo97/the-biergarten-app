CREATE TABLE [Auth].[UserAccount]
(
    [UserAccountID] UNIQUEIDENTIFIER
        CONSTRAINT DF_UserAccountID DEFAULT NEWSEQUENTIALID(),

    [Username]      VARCHAR(64)   NOT NULL,

    [FirstName]     NVARCHAR(128) NOT NULL,

    [LastName]      NVARCHAR(128) NOT NULL,

    [Email]         VARCHAR(128)  NOT NULL,

    [CreatedAt]     DATETIME2(3)  NOT NULL
        CONSTRAINT DF_UserAccount_CreatedAt DEFAULT SYSUTCDATETIME(),

    [UpdatedAt]     DATETIME2(3),

    [DateOfBirth]   DATE          NOT NULL,

    [RowVersion]    ROWVERSION,

    CONSTRAINT PK_UserAccount
        PRIMARY KEY ([UserAccountID]),

    CONSTRAINT AK_Username
        UNIQUE ([Username]),

    CONSTRAINT AK_Email
        UNIQUE ([Email])
);
