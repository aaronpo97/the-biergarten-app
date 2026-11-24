CREATE VIEW [Social].[ActiveUserAvatar]
AS
SELECT av.[UserAvatarID],
       av.[UserProfileID],
       av.[ValidFrom],
       av.[ValidTo],
       av.[RowVersion] AS [AvatarRowVersion],
       p.[PhotoID],
       p.[UploadedByID],
       p.[Hyperlink],
       p.[UploadedAt],
       p.[RowVersion]  AS [PhotoRowVersion]
FROM [Social].[UserAvatar] av
         INNER JOIN [Media].[Photo] p ON av.[PhotoID] = p.[PhotoID]
WHERE av.[ValidTo] IS NULL;
