using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>
///     Dapper-based implementation of <see cref="IUserFollowRepository" />.
/// </summary>
public class UserFollowRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IUserFollowRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     Locks the row range before checking for an existing relationship, so concurrent calls
    ///     for the same pair cannot both pass the check and insert a duplicate. The foreign key
    ///     checks the followed user; the batch looks for that user only after error 547. See
    ///     <c>docs/web/write-design.md</c>, D4 and D6.
    /// </remarks>
    public async Task FollowAsync(
        Guid followerId,
        Guid followingId,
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

                    BEGIN TRY
                        BEGIN TRAN;

                        IF NOT EXISTS (
                            SELECT 1 FROM Social.UserFollow WITH (UPDLOCK, HOLDLOCK)
                            WHERE UserAccountID = @FollowerId AND FollowingID = @FollowingId
                        )
                            INSERT INTO Social.UserFollow (UserAccountID, FollowingID)
                            VALUES (@FollowerId, @FollowingId);

                        COMMIT;
                    END TRY
                    BEGIN CATCH
                        IF XACT_STATE() <> 0 ROLLBACK;
                        IF ERROR_NUMBER() = 547 AND NOT EXISTS (
                            SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @FollowingId
                        )
                            THROW 50404, 'User not found.', 1;
                        THROW;
                    END CATCH;
                    """,
                    new { FollowerId = followerId, FollowingId = followingId },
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
    public async Task UnfollowAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                DELETE FROM Social.UserFollow
                WHERE UserAccountID = @FollowerId AND FollowingID = @FollowingId
                """,
                new { FollowerId = followerId, FollowingId = followingId },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task<bool> IsFollowingAsync(
        Guid followerId,
        Guid followingId,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                """
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM Social.UserFollow
                    WHERE UserAccountID = @FollowerId AND FollowingID = @FollowingId
                ) THEN 1 ELSE 0 END
                """,
                new { FollowerId = followerId, FollowingId = followingId },
                cancellationToken: cancellationToken
            )
        );
    }
}
