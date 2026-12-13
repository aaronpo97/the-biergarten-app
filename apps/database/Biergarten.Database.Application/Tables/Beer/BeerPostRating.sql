CREATE TABLE [Beer].[BeerPostRating]
(
    [BeerPostRatingID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BeerPostRatingID DEFAULT NEWSEQUENTIALID(),

    [BeerPostID]       UNIQUEIDENTIFIER NOT NULL,

    [RatedByID]        UNIQUEIDENTIFIER NOT NULL,

    [Rating]           INT              NOT NULL,

    [ValidFrom]        DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BeerPostRating_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]          DATETIME2(3)     NULL,

    [RowVersion]       ROWVERSION,

    CONSTRAINT PK_BeerPostRating
        PRIMARY KEY ([BeerPostRatingID]),

    CONSTRAINT FK_BeerPostRating_BeerPost
        FOREIGN KEY ([BeerPostID])
            REFERENCES [Beer].[BeerPost] ([BeerPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BeerPostRating_UserAccount
        FOREIGN KEY ([RatedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CK_BeerPostRating_Rating
        CHECK ([Rating] >= 1 AND [Rating] <= 5),

    CONSTRAINT CK_BeerPostRating_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Rating out of 5 stars.',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPostRating',
     @level2type = N'COLUMN', @level2name = N'Rating';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates this is the user''s current rating.',
     @level0type = N'SCHEMA', @level0name = N'Beer',
     @level1type = N'TABLE', @level1name = N'BeerPostRating',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active rating per user per post
CREATE UNIQUE NONCLUSTERED INDEX UX_BeerPostRating_ActiveOne
    ON [Beer].[BeerPostRating] ([BeerPostID], [RatedByID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_BeerPostRating_BeerPost
    ON [Beer].[BeerPostRating] ([BeerPostID]);
GO

CREATE NONCLUSTERED INDEX IX_BeerPostRating_RatedBy
    ON [Beer].[BeerPostRating] ([RatedByID]);
GO

CREATE NONCLUSTERED INDEX IX_BeerPostRating_BeerPost_Active
    ON [Beer].[BeerPostRating] ([BeerPostID])
    INCLUDE ([Rating])
    WHERE [ValidTo] IS NULL;
