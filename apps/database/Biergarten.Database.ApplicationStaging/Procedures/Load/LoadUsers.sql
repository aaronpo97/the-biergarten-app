CREATE PROCEDURE Load.LoadUsers
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ErrorMessage NVARCHAR(2048);

    SELECT TOP (1)
        @ErrorMessage = CONCAT(
            N'Cannot load user (staging UserAccountID ', su.UserAccountID,
            N'): a different account already uses its username or email.')
    FROM Load.StagingUser su
    -- A loaded account can change its username or email, and a different account can then take
    -- the old value. The load does not insert a loaded account, so there is no conflict.
    WHERE NOT EXISTS (
        SELECT 1 FROM Auth.UserAccount loaded WHERE loaded.UserAccountID = su.UserAccountID)
      AND EXISTS (
        SELECT 1
        FROM Auth.UserAccount ua
        WHERE ua.Username = su.Username OR ua.Email = su.Email)
    ORDER BY su.UserAccountID;

    IF @ErrorMessage IS NOT NULL
        THROW 50000, @ErrorMessage, 1;

    INSERT INTO Auth.UserAccount
        (UserAccountID, Username, FirstName, LastName, Email, DateOfBirth)
    SELECT
        su.UserAccountID, su.Username, su.FirstName, su.LastName, su.Email, su.DateOfBirth
    FROM Load.StagingUser su
    WHERE NOT EXISTS (
        SELECT 1 FROM Auth.UserAccount ua WHERE ua.UserAccountID = su.UserAccountID);

    INSERT INTO Auth.UserCredential (UserAccountID, Hash)
    SELECT su.UserAccountID, su.PasswordHash
    FROM Load.StagingUser su
    WHERE NOT EXISTS (
        SELECT 1 FROM Auth.UserCredential uc WHERE uc.UserAccountID = su.UserAccountID);

    -- CityID is left NULL: staging users aren't tied to a loaded Geolocation.City row.
    INSERT INTO Social.UserProfile (UserAccountID, Biography)
    SELECT su.UserAccountID, su.Bio
    FROM Load.StagingUser su
    WHERE NOT EXISTS (
        SELECT 1 FROM Social.UserProfile up WHERE up.UserAccountID = su.UserAccountID);

    INSERT INTO Media.Photo (PhotoID, Hyperlink, UploadedByID)
    SELECT su.AvatarPhotoID, su.AvatarKey, su.UserAccountID
    FROM Load.StagingUser su
    WHERE NOT EXISTS (
        SELECT 1 FROM Media.Photo p WHERE p.PhotoID = su.AvatarPhotoID);

    INSERT INTO Social.UserAvatar (UserProfileID, PhotoID)
    SELECT up.UserProfileID, su.AvatarPhotoID
    FROM Load.StagingUser su
    JOIN Social.UserProfile up ON up.UserAccountID = su.UserAccountID
    WHERE NOT EXISTS (
        SELECT 1
        FROM Social.UserAvatar ua
        WHERE ua.UserProfileID = up.UserProfileID
          AND (ua.PhotoID = su.AvatarPhotoID OR ua.ValidTo IS NULL));
END
