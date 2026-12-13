CREATE VIEW [Beer].[BeerPostAverageRating]
AS
SELECT r.[BeerPostID],
       AVG(CAST(r.[Rating] AS decimal(9, 3))) AS [AverageRating],
       COUNT(*) AS [RatingCount]
FROM [Beer].[BeerPostRating] r
WHERE r.[ValidTo] IS NULL
GROUP BY r.[BeerPostID];
