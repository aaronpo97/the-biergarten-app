CREATE TABLE [Beer].[BeerPostComment]
(
    [BeerPostCommentID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BeerPostComment DEFAULT NEWSEQUENTIALID(),

    [Comment]           NVARCHAR(250)    NOT NULL,

    [BeerPostID]        UNIQUEIDENTIFIER NOT NULL,

    [CommentedByID]     UNIQUEIDENTIFIER NOT NULL,

    [Rating]            INT              NOT NULL,

    [CreatedAt]         DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BeerPostComment_CreatedAt DEFAULT SYSUTCDATETIME(),

    [UpdatedAt]         DATETIME2(3)     NULL,

    [RowVersion]        ROWVERSION,

    CONSTRAINT PK_BeerPostComment
        PRIMARY KEY ([BeerPostCommentID]),

    CONSTRAINT FK_BeerPostComment_BeerPost
        FOREIGN KEY ([BeerPostID])
            REFERENCES [Beer].[BeerPost] ([BeerPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BeerPostComment_UserAccount
        FOREIGN KEY ([CommentedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CHK_BeerPostComment_Rating
        CHECK ([Rating] >= 1 AND [Rating] <= 5)
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Rating out of 5 stars.',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPostComment',
     @level2type = N'COLUMN', @level2name = N'Rating';
GO

CREATE
    NONCLUSTERED INDEX IX_BeerPostComment_BeerPost
    ON [Beer].[BeerPostComment] ([BeerPostID]);
GO

CREATE
    NONCLUSTERED INDEX IX_BeerPostComment_CommentedBy
    ON [Beer].[BeerPostComment] ([CommentedByID]);
