using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Implements user account reads with Dapper.</summary>
public class UserListRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IUserListRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     Each related row is optional. <see cref="UserAccount.UserProfile" />,
    ///     <see cref="UserAccount.UserAvatar" />, <see cref="UserAccount.UserCoverPhoto" /> and
    ///     <see cref="UserProfile.City" /> are <see langword="null" /> when the account has none.
    ///     The avatar and cover photo are the active ones (<c>ValidTo IS NULL</c>).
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
    ///     The query joins the same profile, photo and location rows as
    ///     <see cref="GetByIdAsync" />. The query does not read <c>Email</c> or <c>DateOfBirth</c>,
    ///     because this list supplies only public profiles. Those properties keep their default
    ///     values.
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

    /// <summary>The avatar columns.</summary>
    /// <remarks>
    ///     The photo columns come before the columns of the avatar row, so that each name in
    ///     <see cref="ProfileSplitOn" /> is the first column of its block. The view has two row
    ///     version columns, and each one gets the alias <c>RowVersion</c>.
    ///     <see cref="CoverPhotoColumns" /> has the same order.
    /// </remarks>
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

        // The photo block contains PhotoID, so the avatar and cover photo rows do not have it. See
        // AvatarColumns.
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
