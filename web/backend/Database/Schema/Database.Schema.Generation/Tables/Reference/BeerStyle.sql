CREATE TABLE [Reference].[BeerStyle]
(
    [BeerStyleID]     INT             IDENTITY (1, 1),

    [StyleName]       NVARCHAR(100)   NOT NULL,

    [Description]     NVARCHAR(512)   NOT NULL,
    [WikipediaLink]   NVARCHAR(1028)  NULL,

    [MinAbv]          DECIMAL(5, 2)   NULL,
    [MaxAbv]          DECIMAL(5, 2)   NULL,

    [MinIbu]          INT             NULL,
    [MaxIbu]          INT             NULL,

    CONSTRAINT PK_ReferenceBeerStyle
        PRIMARY KEY ([BeerStyleID]),

    CONSTRAINT AK_ReferenceBeerStyleName
        UNIQUE ([StyleName]),

    CONSTRAINT CK_ReferenceBeerStyleAbv
        CHECK
            (
            ([MinAbv] IS NULL OR [MinAbv] BETWEEN 0 AND 67)
                AND
            ([MaxAbv] IS NULL OR [MaxAbv] BETWEEN 0 AND 67)
                AND
            ([MinAbv] IS NULL OR [MaxAbv] IS NULL OR [MinAbv] <= [MaxAbv])
            ),

    CONSTRAINT CK_ReferenceBeerStyleIbu
        CHECK
            (
            ([MinIbu] IS NULL OR [MinIbu] BETWEEN 0 AND 120)
                AND
            ([MaxIbu] IS NULL OR [MaxIbu] BETWEEN 0 AND 120)
                AND
            ([MinIbu] IS NULL OR [MaxIbu] IS NULL OR [MinIbu] <= [MaxIbu])
            )
);
GO