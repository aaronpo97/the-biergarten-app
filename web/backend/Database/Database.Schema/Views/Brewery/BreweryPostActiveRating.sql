CREATE VIEW [Brewery].[BreweryPostActiveRating]
AS
SELECT r.[BreweryPostID],
       r.[RatedByID],
       r.[Rating]
FROM [Brewery].[BreweryPostRating] r
WHERE r.[ValidTo] IS NULL;
