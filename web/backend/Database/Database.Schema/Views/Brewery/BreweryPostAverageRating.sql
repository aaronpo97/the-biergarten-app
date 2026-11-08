CREATE VIEW [Brewery].[BreweryPostAverageRating]
AS
SELECT r.[BreweryPostID],
       AVG(CAST(r.[Rating] AS decimal(9, 3))) AS [AverageRating],
       COUNT(*) AS [RatingCount]
FROM [Brewery].[BreweryPostRating] r
WHERE r.[ValidTo] IS NULL
GROUP BY r.[BreweryPostID];
