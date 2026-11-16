CREATE TABLE [Generated].[User] (
   [UserID]                  INT              IDENTITY (1, 1) NOT NULL,
   -- Optional city association.
   [CityID]                  INT              NULL,
   [FirstName]               NVARCHAR (100)   NOT NULL,
   [LastName]                NVARCHAR (100)   NOT NULL,
   [Gender]                  NVARCHAR (20)    NOT NULL,
   [Username]                NVARCHAR (50)    NOT NULL,
   [Bio]                     NVARCHAR (1000)  NOT NULL,
   -- Relative check-in frequency in [0, 1].
   [ActivityWeight]          DECIMAL (5, 4)   NOT NULL,
   [Email]                   NVARCHAR (254)   NOT NULL,
   [DateOfBirth]             DATE             NOT NULL,
   -- Provisioned by the pipeline so the ETL can load this row's identity verbatim.
   [UserAccountID]           UNIQUEIDENTIFIER NOT NULL,
   [AvatarPhotoID]           UNIQUEIDENTIFIER NOT NULL,
   [AvatarKey]               NVARCHAR (256)   NOT NULL,
   [PasswordHash]            NVARCHAR (256)   NOT NULL,
   -- Generation metadata.
   [GenerationBatchID]       UNIQUEIDENTIFIER NOT NULL,
   [GenerationModel]         NVARCHAR (100)   NOT NULL,
   [GenerationPromptVersion] NVARCHAR (50)    NOT NULL,
   [GeneratedAt]             DATETIME2        DEFAULT SYSUTCDATETIME() NOT NULL,
   CONSTRAINT PK_GeneratedUser PRIMARY KEY ([UserID]),
   CONSTRAINT AK_GeneratedUserEmail UNIQUE ([Email]),
   CONSTRAINT AK_GeneratedUserUserAccountID UNIQUE ([UserAccountID]),
   CONSTRAINT AK_GeneratedUserAvatarPhotoID UNIQUE ([AvatarPhotoID]),
   CONSTRAINT FK_GeneratedUser_City FOREIGN KEY ([CityID]) REFERENCES [Reference].[City] ([CityID]),
   CONSTRAINT FK_GeneratedUser_GenerationBatch FOREIGN KEY ([GenerationBatchID]) REFERENCES [Metadata].[GenerationBatch] ([GenerationBatchID]),
   CONSTRAINT CK_GeneratedUserActivityWeight CHECK ([ActivityWeight] BETWEEN 0 AND 1)
);


GO
CREATE INDEX IX_GeneratedUser_CityID
   ON [Generated].[User]([CityID]);


GO
CREATE INDEX IX_GeneratedUser_GenerationBatchID
   ON [Generated].[User]([GenerationBatchID]);
