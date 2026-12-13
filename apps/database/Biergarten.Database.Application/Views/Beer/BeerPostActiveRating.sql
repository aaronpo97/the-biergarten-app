CREATE VIEW [Beer].[BeerPostActiveRating]
AS
SELECT r.[BeerPostID],
       r.[RatedByID],
       r.[Rating]
FROM [Beer].[BeerPostRating] r
WHERE r.[ValidTo] IS NULL;
