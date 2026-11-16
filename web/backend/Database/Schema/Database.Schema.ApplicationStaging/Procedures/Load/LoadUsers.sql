CREATE PROCEDURE Load.LoadUsers
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    INSERT INTO Auth.UserAccount
        (UserAccountID, Username, FirstName, LastName, Email, DateOfBirth)
    SELECT
        su.UserAccountID, su.Username, su.FirstName, su.LastName, su.Email, su.DateOfBirth
    FROM Load.StagingUser su;

    INSERT INTO Auth.UserCredential (UserAccountID, Hash)
    SELECT su.UserAccountID, su.PasswordHash
    FROM Load.StagingUser su;

    -- CityID is left NULL: staging users aren't tied to a loaded Geolocation.City row.
    INSERT INTO Social.UserProfile (UserAccountID, Biography)
    SELECT su.UserAccountID, su.Bio
    FROM Load.StagingUser su;

    INSERT INTO Media.Photo (PhotoID, Hyperlink, UploadedByID)
    SELECT su.AvatarPhotoID, su.AvatarKey, su.UserAccountID
    FROM Load.StagingUser su;

    -- A plain insert is enough here: on a freshly loaded database there is no existing active
    -- avatar row for UX_UserAvatar_ActiveOne to conflict with.
    INSERT INTO Social.UserAvatar (UserProfileID, PhotoID)
    SELECT up.UserProfileID, su.AvatarPhotoID
    FROM Load.StagingUser su
    JOIN Social.UserProfile up ON up.UserAccountID = su.UserAccountID;
END
