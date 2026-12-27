CREATE VIEW [Brewery].[BreweryPostFeaturedDates]
AS
SELECT fb.[BreweryPostID],
       STRING_AGG(CAST(CONVERT(char(10), fb.[ValidFrom], 23) AS varchar(max)), ',')
           WITHIN GROUP (ORDER BY fb.[ValidFrom] DESC) AS [FeaturedDates]
FROM [Brewery].[FeaturedBrewery] fb
WHERE fb.[ValidFrom] <= SYSUTCDATETIME()
GROUP BY fb.[BreweryPostID];
