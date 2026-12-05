CREATE TABLE [Brewery].[BreweryPostComment]
(
    [BreweryPostCommentID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BreweryPostComment DEFAULT NEWSEQUENTIALID(),

    [Comment]              NVARCHAR(250)    NOT NULL,

    [BreweryPostID]        UNIQUEIDENTIFIER NOT NULL,

    [CommentedByID]        UNIQUEIDENTIFIER NOT NULL,

    [CreatedAt]            DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BreweryPostComment_CreatedAt DEFAULT SYSUTCDATETIME(),

    [UpdatedAt]            DATETIME2(3)     NULL,

    [RowVersion]           ROWVERSION,

    CONSTRAINT PK_BreweryPostComment
        PRIMARY KEY ([BreweryPostCommentID]),

    CONSTRAINT FK_BreweryPostComment_BreweryPost
        FOREIGN KEY ([BreweryPostID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BreweryPostComment_UserAccount
        FOREIGN KEY ([CommentedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION
);
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPostComment_BreweryPost
    ON [Brewery].[BreweryPostComment] ([BreweryPostID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BreweryPostComment_CommentedBy
    ON [Brewery].[BreweryPostComment] ([CommentedByID]);
