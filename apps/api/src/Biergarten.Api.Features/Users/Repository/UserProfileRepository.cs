using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     Dapper-based implementation of <see cref="IUserProfileRepository" />.
/// </summary>
public class UserProfileRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IUserProfileRepository
{
    /// <inheritdoc />
    public async Task<Guid> CreateProfileAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        return await connection.ExecuteScalarAsync<Guid>(
            new CommandDefinition(
                """
                INSERT INTO Social.UserProfile (UserAccountID, Biography)
                OUTPUT INSERTED.UserProfileID
                VALUES (@UserAccountId, @Biography)
                """,
                new { UserAccountId = userAccountId, Biography = biography },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task UpdateBiographyAsync(
        Guid userAccountId,
        string biography,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        int updatedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE Social.UserProfile
                SET Biography = @Biography
                WHERE UserAccountID = @UserAccountId
                """,
                new { UserAccountId = userAccountId, Biography = biography },
                cancellationToken: cancellationToken
            )
        );

        if (updatedRows == 0)
            throw new NotFoundException(
                $"No user profile found for user account ID {userAccountId}"
            );
    }

    /// <inheritdoc />
    public async Task UpdateLocationAsync(
        Guid userAccountId,
        Guid? cityId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The city is checked here rather than left to FK_UserProfile_City so an unknown
            // city reads as a 404 instead of a constraint violation.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    UPDATE Social.UserProfile
                    SET CityID = @CityId
                    WHERE UserAccountID = @UserAccountId
                      AND (
                          @CityId IS NULL
                          OR EXISTS (SELECT 1 FROM Geolocation.City WHERE CityID = @CityId)
                      );

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM Social.UserProfile WHERE UserAccountID = @UserAccountId
                        )
                            THROW 50404, 'User profile not found.', 1;
                        THROW 50404, 'City not found.', 1;
                    END;

                    COMMIT;
                    """,
                    new { UserAccountId = userAccountId, CityId = cityId },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Closes the profile's active avatar row and opens a new one in one batch, so the
    ///     filtered unique index always sees exactly one active row.
    /// </remarks>
    public async Task SaveAvatarAsync(
        Guid userAccountId,
        Guid photoId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    -- UPDLOCK on the profile row serialises concurrent replacements for one
                    -- profile, including the first row when no active row exists to lock.
                    DECLARE @UserProfileId UNIQUEIDENTIFIER = (
                        SELECT UserProfileID FROM Social.UserProfile WITH (UPDLOCK, HOLDLOCK)
                        WHERE UserAccountID = @UserAccountId
                    );

                    IF @UserProfileId IS NULL
                        THROW 50404, 'User profile not found.', 1;

                    -- The ValidRange check requires ValidTo > ValidFrom, even within the same
                    -- millisecond.
                    DECLARE @ChangedAt DATETIME2(3) = CAST(SYSUTCDATETIME() AS DATETIME2(3));

                    SELECT @ChangedAt = CASE
                        WHEN @ChangedAt > ValidFrom THEN @ChangedAt
                        ELSE DATEADD(MILLISECOND, 1, ValidFrom)
                    END
                    FROM Social.UserAvatar
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    UPDATE Social.UserAvatar
                    SET ValidTo = @ChangedAt
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    INSERT INTO Social.UserAvatar (UserProfileID, PhotoID, ValidFrom)
                    VALUES (@UserProfileId, @PhotoId, @ChangedAt);

                    COMMIT;
                    """,
                    new { UserAccountId = userAccountId, PhotoId = photoId },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Closes the profile's active cover photo row and opens a new one in one batch, so the
    ///     filtered unique index always sees exactly one active row.
    /// </remarks>
    public async Task SaveCoverPhotoAsync(
        Guid userAccountId,
        Guid photoId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    -- UPDLOCK on the profile row serialises concurrent replacements for one
                    -- profile, including the first row when no active row exists to lock.
                    DECLARE @UserProfileId UNIQUEIDENTIFIER = (
                        SELECT UserProfileID FROM Social.UserProfile WITH (UPDLOCK, HOLDLOCK)
                        WHERE UserAccountID = @UserAccountId
                    );

                    IF @UserProfileId IS NULL
                        THROW 50404, 'User profile not found.', 1;

                    -- The ValidRange check requires ValidTo > ValidFrom, even within the same
                    -- millisecond.
                    DECLARE @ChangedAt DATETIME2(3) = CAST(SYSUTCDATETIME() AS DATETIME2(3));

                    SELECT @ChangedAt = CASE
                        WHEN @ChangedAt > ValidFrom THEN @ChangedAt
                        ELSE DATEADD(MILLISECOND, 1, ValidFrom)
                    END
                    FROM Social.UserCoverPhoto
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    UPDATE Social.UserCoverPhoto
                    SET ValidTo = @ChangedAt
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    INSERT INTO Social.UserCoverPhoto (UserProfileID, PhotoID, ValidFrom)
                    VALUES (@UserProfileId, @PhotoId, @ChangedAt);

                    COMMIT;
                    """,
                    new { UserAccountId = userAccountId, PhotoId = photoId },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }
}
