CREATE TABLE [Social].[UserProfile]
(
    [UserProfileID] UNIQUEIDENTIFIER
        CONSTRAINT DF_UserProfileID DEFAULT NEWSEQUENTIALID(),

    [Biography]     NVARCHAR(MAX)    NOT NULL,

    [UserAccountID] UNIQUEIDENTIFIER NOT NULL,

    [CityID]        UNIQUEIDENTIFIER NULL,

    [RowVersion]    ROWVERSION,

    CONSTRAINT PK_UserProfile
        PRIMARY KEY ([UserProfileID]),

    CONSTRAINT AK_UserProfile_UserAccountID
        UNIQUE ([UserAccountID]),

    CONSTRAINT FK_UserProfile_UserAccount
        FOREIGN KEY ([UserAccountID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE CASCADE,

    CONSTRAINT FK_UserProfile_City
        FOREIGN KEY ([CityID])
            REFERENCES [Geolocation].[City] ([CityID])
            ON DELETE NO ACTION
            ON UPDATE NO ACTION
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'The city the user shows as their location; NULL indicates no location is set.',
     @level0type = N'SCHEMA', @level0name = N'Social',
     @level1type = N'TABLE', @level1name = N'UserProfile',
     @level2type = N'COLUMN', @level2name = N'CityID';
GO

CREATE NONCLUSTERED INDEX IX_UserProfile_City
    ON [Social].[UserProfile] ([CityID]);
