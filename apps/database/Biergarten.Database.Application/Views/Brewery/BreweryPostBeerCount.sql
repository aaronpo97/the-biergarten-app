CREATE VIEW [Brewery].[BreweryPostBeerCount]
AS
SELECT b.[BrewedByID] AS [BreweryPostID],
       COUNT(*) AS [BeerCount]
FROM [Beer].[BeerPost] b
GROUP BY b.[BrewedByID];
