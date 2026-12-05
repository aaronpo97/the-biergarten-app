CREATE TABLE [Brewery].[BreweryPostLike]
(
    [BreweryPostLikeID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BreweryPostLikeID DEFAULT NEWSEQUENTIALID(),

    [BreweryPostID]     UNIQUEIDENTIFIER NOT NULL,

    [LikedByID]         UNIQUEIDENTIFIER NOT NULL,

    [ValidFrom]         DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BreweryPostLike_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]           DATETIME2(3)     NULL,

    [RowVersion]        ROWVERSION,

    CONSTRAINT PK_BreweryPostLike
        PRIMARY KEY ([BreweryPostLikeID]),

    CONSTRAINT FK_BreweryPostLike_BreweryPost
        FOREIGN KEY ([BreweryPostID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BreweryPostLike_UserAccount
        FOREIGN KEY ([LikedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CK_BreweryPostLike_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates the like is currently active.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryPostLike',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active like per user per post
CREATE UNIQUE NONCLUSTERED INDEX UX_BreweryPostLike_ActiveOne
    ON [Brewery].[BreweryPostLike] ([BreweryPostID], [LikedByID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostLike_BreweryPost
    ON [Brewery].[BreweryPostLike] ([BreweryPostID]);
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostLike_LikedBy
    ON [Brewery].[BreweryPostLike] ([LikedByID]);
