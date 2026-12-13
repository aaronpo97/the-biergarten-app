CREATE TABLE [Beer].[BeerPostLike]
(
    [BeerPostLikeID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BeerPostLikeID DEFAULT NEWSEQUENTIALID(),

    [BeerPostID]     UNIQUEIDENTIFIER NOT NULL,

    [LikedByID]      UNIQUEIDENTIFIER NOT NULL,

    [ValidFrom]      DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BeerPostLike_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]        DATETIME2(3)     NULL,

    [RowVersion]     ROWVERSION,

    CONSTRAINT PK_BeerPostLike
        PRIMARY KEY ([BeerPostLikeID]),

    CONSTRAINT FK_BeerPostLike_BeerPost
        FOREIGN KEY ([BeerPostID])
            REFERENCES [Beer].[BeerPost] ([BeerPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BeerPostLike_UserAccount
        FOREIGN KEY ([LikedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CK_BeerPostLike_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates the like is currently active.',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPostLike',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active like per user per post
CREATE UNIQUE NONCLUSTERED INDEX UX_BeerPostLike_ActiveOne
    ON [Beer].[BeerPostLike] ([BeerPostID], [LikedByID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_BeerPostLike_BeerPost
    ON [Beer].[BeerPostLike] ([BeerPostID]);
GO

CREATE NONCLUSTERED INDEX IX_BeerPostLike_LikedBy
    ON [Beer].[BeerPostLike] ([LikedByID]);
