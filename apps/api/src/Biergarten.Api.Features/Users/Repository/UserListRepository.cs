using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Users.Repository;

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

    /// <inheritdoc />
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
                    av.Hyperlink AS AvatarKey, f.CreatedAt AS FollowedAt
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

    // Each photo graph selects the photo's columns ahead of the row that owns it, so every name in
    // ProfileSplitOn falls on the column that starts its block. Both halves come from the same
    // Social.ActiveUserAvatar / Social.ActiveUserCoverPhoto row; RowVersion is aliased back from
    // the view's split PhotoRowVersion/AvatarRowVersion (or CoverRowVersion) columns.
    private const string AvatarColumns = """
        av.PhotoID, av.UploadedByID, av.Hyperlink, av.UploadedAt, av.PhotoRowVersion AS RowVersion,
        av.UserAvatarID, av.UserProfileID, av.ValidFrom, av.ValidTo, av.AvatarRowVersion AS RowVersion
        """;

    private const string CoverPhotoColumns = """
        cp.PhotoID, cp.UploadedByID, cp.Hyperlink, cp.UploadedAt, cp.PhotoRowVersion AS RowVersion,
        cp.UserCoverPhotoID, cp.UserProfileID, cp.ValidFrom, cp.ValidTo, cp.CoverRowVersion AS RowVersion
        """;

    private const string LocationColumns = """
        cd.CityID AS CityId, cd.CityName, cd.StateProvinceName,
        cd.ISO3166_2 AS StateProvinceCode, cd.CountryName, cd.ISO3166_1 AS CountryCode
        """;

    private const string ActiveAvatarJoins = """
        LEFT JOIN Social.ActiveUserAvatar av ON up.UserProfileID = av.UserProfileID
        """;

    private const string ProfileMediaJoins = $"""
        {ActiveAvatarJoins}
        LEFT JOIN Social.ActiveUserCoverPhoto cp ON up.UserProfileID = cp.UserProfileID
        """;

    private const string LocationJoins = """
        LEFT JOIN Geolocation.CityDetail cd ON up.CityID = cd.CityID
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
