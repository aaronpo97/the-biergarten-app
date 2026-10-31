using System.Data.Common;
using Dapper;
using Database.Connection;
using Domain.Entities;

namespace Features.Users.Repository;

/// <summary>
///     Dapper-based implementation of <see cref="IUserListRepository" />.
/// </summary>
public class UserListRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IUserListRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     Left-joins <c>Social.UserProfile</c>, so <see cref="UserAccount.UserProfile" /> is
    ///     <c>null</c> for an account whose profile has yet to be created, and left-joins the
    ///     account's active <c>Social.UserAvatar</c> and <c>Social.UserCoverPhoto</c>
    ///     (<c>ValidTo IS NULL</c>) with their <c>Media.Photo</c>, so
    ///     <see cref="UserAccount.UserAvatar" /> and <see cref="UserAccount.UserCoverPhoto" /> are
    ///     <c>null</c> for an account with no avatar or no cover photo. The profile's optional
    ///     <c>CityID</c> is left-joined through to its state/province and country, so
    ///     <see cref="UserProfile.City" /> is <c>null</c> for a profile with no location.
    /// </remarks>
    public async Task<UserAccount?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        IEnumerable<UserAccount> results = await connection.QueryAsync<
            UserAccount,
            UserProfile,
            Photo,
            UserAvatar,
            Photo,
            UserCoverPhoto,
            ProfileCity,
            UserAccount
        >(
            new CommandDefinition(
                $"""
                SELECT
                    ua.UserAccountID, ua.Username, ua.FirstName, ua.LastName,
                    ua.Email, ua.CreatedAt, ua.UpdatedAt, ua.DateOfBirth,
                    ua.RowVersion, {FollowCountColumns}, {ProfileColumns},
                    {AvatarColumns}, {CoverPhotoColumns}, {LocationColumns}
                FROM Auth.UserAccount ua
                LEFT JOIN Social.UserProfile up
                    ON ua.UserAccountID = up.UserAccountID
                {ProfileMediaJoins}
                {LocationJoins}
                WHERE ua.UserAccountID = @UserAccountId
                """,
                new { UserAccountId = id },
                cancellationToken: cancellationToken
            ),
            MapUserRow,
            ProfileSplitOn
        );

        return results.SingleOrDefault();
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Always applies pagination via <c>OFFSET</c> /<c>FETCH</c>, ordered by creation date
    ///     descending. A <c>null</c> <paramref name="limit" /> /<paramref name="offset" /> is
    ///     treated as "no limit"/"no offset". Joins the same profile, active-photo and location
    ///     rows as <see cref="GetByIdAsync" />, all of which are part of a public profile. Does not
    ///     select <c>Email</c> or <c>DateOfBirth</c>: this listing is consumed only as public
    ///     profiles, so those fields are left at their default rather than read from the database.
    /// </remarks>
    public async Task<IEnumerable<UserAccount>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<
            UserAccount,
            UserProfile,
            Photo,
            UserAvatar,
            Photo,
            UserCoverPhoto,
            ProfileCity,
            UserAccount
        >(
            new CommandDefinition(
                $"""
                SELECT
                    ua.UserAccountID, ua.Username, ua.FirstName, ua.LastName,
                    ua.CreatedAt, ua.UpdatedAt, ua.RowVersion, {FollowCountColumns},
                    {ProfileColumns}, {AvatarColumns}, {CoverPhotoColumns}, {LocationColumns}
                FROM Auth.UserAccount ua
                LEFT JOIN Social.UserProfile up ON ua.UserAccountID = up.UserAccountID
                {ProfileMediaJoins}
                {LocationJoins}
                ORDER BY ua.CreatedAt DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset ?? 0, Limit = limit ?? int.MaxValue },
                cancellationToken: cancellationToken
            ),
            MapUserRow,
            ProfileSplitOn
        );
    }

    public async Task<IEnumerable<FollowedUser>> GetFollowingAsync(
        Guid userAccountId,
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<FollowedUser>(
            new CommandDefinition(
                $"""
                SELECT
                    ua.UserAccountID, ua.Username, ua.FirstName, ua.LastName,
                    p.Hyperlink AS AvatarKey, f.CreatedAt AS FollowedAt
                FROM Social.UserFollow f
                JOIN Auth.UserAccount ua ON ua.UserAccountID = f.FollowingID
                LEFT JOIN Social.UserProfile up ON ua.UserAccountID = up.UserAccountID
                {ActiveAvatarJoins}
                WHERE f.UserAccountID = @UserAccountId
                ORDER BY f.CreatedAt DESC, ua.Username
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new
                {
                    UserAccountId = userAccountId,
                    Offset = offset,
                    Limit = limit,
                },
                cancellationToken: cancellationToken
            )
        );
    }

    private const string FollowCountColumns = """
        (SELECT COUNT(*) FROM Social.UserFollow WHERE FollowingID = ua.UserAccountID) AS FollowerCount,
        (SELECT COUNT(*) FROM Social.UserFollow WHERE UserAccountID = ua.UserAccountID) AS FollowingCount
        """;

    private const string ProfileColumns = """
        up.UserProfileID, up.UserAccountID, up.Biography, up.CityID, up.RowVersion
        """;

    // Each photo graph selects Media.Photo ahead of the row that owns it, and omits that row's own
    // PhotoID, so every name in ProfileSplitOn falls on the column that starts its block.
    private const string AvatarColumns = """
        p.PhotoID, p.UploadedByID, p.Hyperlink, p.UploadedAt, p.RowVersion,
        av.UserAvatarID, av.UserProfileID, av.ValidFrom, av.ValidTo, av.RowVersion
        """;

    private const string CoverPhotoColumns = """
        cpp.PhotoID, cpp.UploadedByID, cpp.Hyperlink, cpp.UploadedAt, cpp.RowVersion,
        cp.UserCoverPhotoID, cp.UserProfileID, cp.ValidFrom, cp.ValidTo, cp.RowVersion
        """;

    private const string LocationColumns = """
        c.CityID AS CityId, c.CityName, sp.StateProvinceName,
        sp.ISO3166_2 AS StateProvinceCode, co.CountryName, co.ISO3166_1 AS CountryCode
        """;

    private const string ActiveAvatarJoins = """
        LEFT JOIN Social.UserAvatar av
            ON up.UserProfileID = av.UserProfileID AND av.ValidTo IS NULL
        LEFT JOIN Media.Photo p ON av.PhotoID = p.PhotoID
        """;

    private const string ProfileMediaJoins = $"""
        {ActiveAvatarJoins}
        LEFT JOIN Social.UserCoverPhoto cp
            ON up.UserProfileID = cp.UserProfileID AND cp.ValidTo IS NULL
        LEFT JOIN Media.Photo cpp ON cp.PhotoID = cpp.PhotoID
        """;

    private const string LocationJoins = """
        LEFT JOIN Geolocation.City c ON up.CityID = c.CityID
        LEFT JOIN Geolocation.StateProvince sp ON c.StateProvinceID = sp.StateProvinceID
        LEFT JOIN Geolocation.Country co ON sp.CountryID = co.CountryID
        """;

    private const string ProfileSplitOn =
        "UserProfileID,PhotoID,UserAvatarID,PhotoID,UserCoverPhotoID,CityId";

    private static UserAccount MapUserRow(
        UserAccount user,
        UserProfile? profile,
        Photo? avatarPhoto,
        UserAvatar? avatar,
        Photo? coverPhoto,
        UserCoverPhoto? cover,
        ProfileCity? city
    )
    {
        user.UserProfile = profile;

        // PhotoID comes from the joined Media.Photo rather than the owning row: see AvatarColumns.
        avatar?.Photo = avatarPhoto;
        avatar?.PhotoId = avatarPhoto?.PhotoId ?? Guid.Empty;
        cover?.Photo = coverPhoto;
        cover?.PhotoId = coverPhoto?.PhotoId ?? Guid.Empty;

        user.UserAvatar = avatar;
        user.UserCoverPhoto = cover;

        if (profile is not null && city is not null)
            profile.City = ToCity(city);

        return user;
    }

    private static City ToCity(ProfileCity city) =>
        new()
        {
            CityId = city.CityId,
            CityName = city.CityName,
            StateProvince = new StateProvince
            {
                StateProvinceName = city.StateProvinceName,
                Iso31662 = city.StateProvinceCode,
                Country = new Country
                {
                    CountryName = city.CountryName,
                    Iso31661 = city.CountryCode,
                },
            },
        };
}
