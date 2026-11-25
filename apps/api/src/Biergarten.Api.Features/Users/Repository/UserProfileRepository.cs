using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Data;
using Dapper;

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
    public async Task<Guid> GetProfileIdAsync(
        Guid userAccountId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        Guid? userProfileId = await connection.ExecuteScalarAsync<Guid?>(
            new CommandDefinition(
                """
                SELECT UserProfileID
                FROM Social.UserProfile
                WHERE UserAccountID = @UserAccountId
                """,
                new { UserAccountId = userAccountId },
                cancellationToken: cancellationToken
            )
        );

        return userProfileId
            ?? throw new NotFoundException(
                $"No user profile found for user account ID {userAccountId}"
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

        // Checked here rather than left to FK_UserProfile_City so an unknown city reads as a 404
        // instead of a constraint violation.
        if (cityId is not null)
        {
            bool cityExists =
                await connection.ExecuteScalarAsync<int?>(
                    new CommandDefinition(
                        """
                        SELECT 1
                        FROM Geolocation.City
                        WHERE CityID = @CityId
                        """,
                        new { CityId = cityId },
                        cancellationToken: cancellationToken
                    )
                )
                is not null;

            if (!cityExists)
                throw new NotFoundException($"No city found with ID {cityId}");
        }

        int updatedRows = await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE Social.UserProfile
                SET CityID = @CityId
                WHERE UserAccountID = @UserAccountId
                """,
                new { UserAccountId = userAccountId, CityId = cityId },
                cancellationToken: cancellationToken
            )
        );

        if (updatedRows == 0)
            throw new NotFoundException(
                $"No user profile found for user account ID {userAccountId}"
            );
    }

    /// <inheritdoc />
    public Task SaveAvatarAsync(UserAvatar avatar, CancellationToken cancellationToken) =>
        ReplaceActivePhotoAsync(
            "Social.UserAvatar",
            "UserAvatarID",
            avatar.UserAvatarId,
            avatar.UserProfileId,
            avatar.PhotoId,
            cancellationToken
        );

    /// <inheritdoc />
    public Task SaveCoverPhotoAsync(
        UserCoverPhoto coverPhoto,
        CancellationToken cancellationToken
    ) =>
        ReplaceActivePhotoAsync(
            "Social.UserCoverPhoto",
            "UserCoverPhotoID",
            coverPhoto.UserCoverPhotoId,
            coverPhoto.UserProfileId,
            coverPhoto.PhotoId,
            cancellationToken
        );

    /// <summary>
    ///     Closes the profile's active row in one of the validity-period photo tables and opens a
    ///     new one in the same transaction, so the table's filtered unique index always sees
    ///     exactly one active row.
    /// </summary>
    /// <param name="table">
    ///     The schema-qualified table to write to. A literal supplied by this class, never caller
    ///     input.
    /// </param>
    /// <param name="idColumn">That table's primary-key column.</param>
    private async Task ReplaceActivePhotoAsync(
        string table,
        string idColumn,
        Guid id,
        Guid userProfileId,
        Guid photoId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    $"""
                    -- Serialises concurrent replacements for one profile, including the first row when no active row exists to lock
                    SELECT 1 FROM Social.UserProfile WITH (UPDLOCK, HOLDLOCK)
                    WHERE UserProfileID = @UserProfileId;

                    -- The table's ValidRange check requires ValidTo > ValidFrom, even within the same millisecond
                    DECLARE @ChangedAt DATETIME2(3) = CAST(SYSUTCDATETIME() AS DATETIME2(3));

                    SELECT @ChangedAt = CASE
                        WHEN @ChangedAt > ValidFrom THEN @ChangedAt
                        ELSE DATEADD(MILLISECOND, 1, ValidFrom)
                    END
                    FROM {table}
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    UPDATE {table}
                    SET ValidTo = @ChangedAt
                    WHERE UserProfileID = @UserProfileId AND ValidTo IS NULL;

                    INSERT INTO {table} ({idColumn}, UserProfileID, PhotoID, ValidFrom)
                    VALUES (@Id, @UserProfileId, @PhotoId, @ChangedAt);
                    """,
                    new
                    {
                        Id = id,
                        UserProfileId = userProfileId,
                        PhotoId = photoId,
                    },
                    transaction: transaction,
                    cancellationToken: cancellationToken
                )
            );

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }
}
