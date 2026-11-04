-- Each profile's currently-active avatar (ValidTo IS NULL), joined to its photo. Replaces the
-- repeated "UserAvatar LEFT JOIN Photo, filtered to the open validity row" pattern in
-- UserListRepository. RowVersion is split per source row, since a view cannot expose two
-- columns under the same name.
CREATE VIEW [Social].[ActiveUserAvatar]
AS
SELECT
    av.[UserAvatarID],
    av.[UserProfileID],
    av.[ValidFrom],
    av.[ValidTo],
    av.[RowVersion] AS [AvatarRowVersion],
    p.[PhotoID],
    p.[UploadedByID],
    p.[Hyperlink],
    p.[UploadedAt],
    p.[RowVersion] AS [PhotoRowVersion]
FROM [Social].[UserAvatar] av
INNER JOIN [Media].[Photo] p ON av.[PhotoID] = p.[PhotoID]
WHERE av.[ValidTo] IS NULL;
