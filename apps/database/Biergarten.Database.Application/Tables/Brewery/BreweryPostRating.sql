CREATE TABLE [Brewery].[BreweryPostRating]
(
    [BreweryPostRatingID] UNIQUEIDENTIFIER
        CONSTRAINT DF_BreweryPostRatingID DEFAULT NEWSEQUENTIALID(),

    [BreweryPostID]       UNIQUEIDENTIFIER NOT NULL,

    [RatedByID]           UNIQUEIDENTIFIER NOT NULL,

    [Rating]              INT              NOT NULL,

    [ValidFrom]           DATETIME2(3)     NOT NULL
        CONSTRAINT DF_BreweryPostRating_ValidFrom DEFAULT SYSUTCDATETIME(),

    [ValidTo]             DATETIME2(3)     NULL,

    [RowVersion]          ROWVERSION,

    CONSTRAINT PK_BreweryPostRating
        PRIMARY KEY ([BreweryPostRatingID]),

    CONSTRAINT FK_BreweryPostRating_BreweryPost
        FOREIGN KEY ([BreweryPostID])
            REFERENCES [Brewery].[BreweryPost] ([BreweryPostID])
            ON DELETE CASCADE,

    CONSTRAINT FK_BreweryPostRating_UserAccount
        FOREIGN KEY ([RatedByID])
            REFERENCES [Auth].[UserAccount] ([UserAccountID])
            ON DELETE NO ACTION,

    CONSTRAINT CK_BreweryPostRating_Rating
        CHECK ([Rating] >= 1 AND [Rating] <= 5),

    CONSTRAINT CK_BreweryPostRating_ValidRange
        CHECK ([ValidTo] IS NULL OR [ValidTo] > [ValidFrom])
);
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'Rating out of 5 stars.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryPostRating',
     @level2type = N'COLUMN', @level2name = N'Rating';
GO

EXEC sp_addextendedproperty
     @name = N'MS_Description',
     @value = N'End of the validity period; NULL indicates this is the user''s current rating.',
     @level0type = N'SCHEMA', @level0name = N'Brewery',
     @level1type = N'TABLE', @level1name = N'BreweryPostRating',
     @level2type = N'COLUMN', @level2name = N'ValidTo';
GO

-- At most one active rating per user per post
CREATE UNIQUE NONCLUSTERED INDEX UX_BreweryPostRating_ActiveOne
    ON [Brewery].[BreweryPostRating] ([BreweryPostID], [RatedByID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostRating_BreweryPost
    ON [Brewery].[BreweryPostRating] ([BreweryPostID]);
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostRating_RatedBy
    ON [Brewery].[BreweryPostRating] ([RatedByID]);
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostRating_BreweryPost_Active
    ON [Brewery].[BreweryPostRating] ([BreweryPostID])
    INCLUDE ([Rating])
    WHERE [ValidTo] IS NULL;
