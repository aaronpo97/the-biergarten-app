using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Implements beer like persistence with Dapper.
/// </summary>
public class BeerLikeRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerLikeRepository
{
    /// <inheritdoc />
    public async Task LikeAsync(
        Guid beerPostId,
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The batch locks the account row first, because an account delete also starts there.
            // The batch then locks the beer row with a shared HOLDLOCK, which a cascade delete also
            // locks before the like rows. Because the lock order is the same, the writes wait and
            // cannot deadlock. The key lock on the active like makes the requests of one user run
            // one at a time. Thus, a duplicate key error is a failure. See
            // docs/web/write-design.md, D6.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM Auth.UserAccount WITH (HOLDLOCK)
                        WHERE UserAccountID = @UserId
                    )
                        THROW 50404, 'User not found.', 1;

                    IF NOT EXISTS (
                        SELECT 1 FROM Beer.BeerPost WITH (HOLDLOCK)
                        WHERE BeerPostID = @BeerPostId
                    )
                        THROW 50404, 'Beer not found.', 1;

                    IF NOT EXISTS (
                        SELECT 1 FROM Beer.BeerPostLike WITH (UPDLOCK, HOLDLOCK)
                        WHERE BeerPostID = @BeerPostId
                          AND LikedByID = @UserId
                          AND ValidTo IS NULL
                    )
                        INSERT INTO Beer.BeerPostLike (BeerPostID, LikedByID)
                        VALUES (@BeerPostId, @UserId);

                    COMMIT;
                    """,
                    new { BeerPostId = beerPostId, UserId = userId },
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
    public async Task UnlikeAsync(
        Guid beerPostId,
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The close is a minimum of 1 ms after ValidFrom. Thus, a close in the same millisecond
            // agrees with CK_BeerPostLike_ValidRange. See docs/web/write-design.md, D7.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();

                    UPDATE Beer.BeerPostLike
                    SET ValidTo = CASE
                            WHEN @Now > ValidFrom THEN @Now
                            ELSE DATEADD(millisecond, 1, ValidFrom)
                        END
                    WHERE BeerPostID = @BeerPostId
                      AND LikedByID = @UserId
                      AND ValidTo IS NULL;

                    IF @@ROWCOUNT = 0
                       AND NOT EXISTS (SELECT 1 FROM Beer.BeerPost WHERE BeerPostID = @BeerPostId)
                        THROW 50404, 'Beer not found.', 1;

                    COMMIT;
                    """,
                    new { BeerPostId = beerPostId, UserId = userId },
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
