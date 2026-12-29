INSERT INTO [Brewery].[FeaturedBrewerySelectionStrategy] ([Description])
SELECT [Seed].[Description]
FROM (VALUES ('Manual'), ('Random')) AS [Seed] ([Description])
WHERE NOT EXISTS (
    SELECT 1
    FROM [Brewery].[FeaturedBrewerySelectionStrategy] AS [Existing]
    WHERE [Existing].[Description] = [Seed].[Description]
);

INSERT INTO [Brewery].[BreweryType] ([Description])
SELECT [Seed].[Description]
FROM (VALUES ('Microbrewery'), ('Brewpub'), ('Large-scale'), ('Contract')) AS [Seed] ([Description])
WHERE NOT EXISTS (
    SELECT 1
    FROM [Brewery].[BreweryType] AS [Existing]
    WHERE [Existing].[Description] = [Seed].[Description]
);
