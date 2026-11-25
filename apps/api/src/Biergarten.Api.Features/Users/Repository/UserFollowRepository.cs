using System.Data.Common;
using Biergarten.Data;
using Dapper;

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
    ///     for the same pair cannot both pass the check and insert a duplicate.
    /// </remarks>
    public async Task FollowAsync(
        Guid followerId,
        Guid followingId,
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
                    """
                    IF NOT EXISTS (
                        SELECT 1 FROM Social.UserFollow WITH (UPDLOCK, HOLDLOCK)
                        WHERE UserAccountID = @FollowerId AND FollowingID = @FollowingId
                    )
                        INSERT INTO Social.UserFollow (UserAccountID, FollowingID)
                        VALUES (@FollowerId, @FollowingId);
                    """,
                    new { FollowerId = followerId, FollowingId = followingId },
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
