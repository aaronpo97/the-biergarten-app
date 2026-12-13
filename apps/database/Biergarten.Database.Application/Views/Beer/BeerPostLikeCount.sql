CREATE VIEW [Beer].[BeerPostLikeCount]
AS
SELECT l.[BeerPostID],
       COUNT(*) AS [LikeCount]
FROM [Beer].[BeerPostLike] l
WHERE l.[ValidTo] IS NULL
GROUP BY l.[BeerPostID];
