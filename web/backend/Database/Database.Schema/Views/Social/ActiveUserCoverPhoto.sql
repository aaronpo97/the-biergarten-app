-- Each profile's currently-active cover photo (ValidTo IS NULL), joined to its photo. Mirrors
-- Social.ActiveUserAvatar for UserCoverPhoto.
CREATE VIEW [Social].[ActiveUserCoverPhoto]
AS
SELECT
    cp.[UserCoverPhotoID],
    cp.[UserProfileID],
    cp.[ValidFrom],
    cp.[ValidTo],
    cp.[RowVersion] AS [CoverRowVersion],
    p.[PhotoID],
    p.[UploadedByID],
    p.[Hyperlink],
    p.[UploadedAt],
    p.[RowVersion] AS [PhotoRowVersion]
FROM [Social].[UserCoverPhoto] cp
INNER JOIN [Media].[Photo] p ON cp.[PhotoID] = p.[PhotoID]
WHERE cp.[ValidTo] IS NULL;
