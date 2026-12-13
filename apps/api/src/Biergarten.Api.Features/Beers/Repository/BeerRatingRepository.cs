using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Implements beer rating persistence with Dapper.
/// </summary>
public class BeerRatingRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerRatingRepository
{
    // Both batches close a rating no earlier than ValidFrom + 1 ms, so that a close in the same
    // millisecond satisfies CK_BeerPostRating_ValidRange. See docs/web/write-design.md, D7.

    /// <inheritdoc />
    /// <remarks>
    ///     Closes out the previous active rating only if its value differs from the new one, and
    ///     never deletes it, only closes it via <c>ValidTo</c>.
    /// </remarks>
    public async Task UpsertAsync(
        Guid beerPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The shared HOLDLOCK on the beer row blocks a cascade delete and takes the parent
            // lock before the rating rows, in the same order as that delete, so the two cannot
            // deadlock. The key lock on the active rating serialises requests by one user, so a
            // duplicate key error is a failure. See docs/web/write-design.md, D6.
            // @Now is read after the locks, so that a request that waited gets a current time.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRY
                        BEGIN TRAN;

                        IF NOT EXISTS (
                            SELECT 1 FROM Beer.BeerPost WITH (HOLDLOCK)
                            WHERE BeerPostID = @BeerPostId
                        )
                            THROW 50404, 'Beer not found.', 1;

                        IF NOT EXISTS (
                            SELECT 1 FROM Beer.BeerPostRating WITH (UPDLOCK, HOLDLOCK)
                            WHERE BeerPostID = @BeerPostId
                              AND RatedByID = @UserId
                              AND ValidTo IS NULL
                              AND Rating = @Rating
                        )
                        BEGIN
                            DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();
                            DECLARE @ChangedAt DATETIME2(3);

                            SELECT @ChangedAt = CASE
                                    WHEN @Now > ValidFrom THEN @Now
                                    ELSE DATEADD(millisecond, 1, ValidFrom)
                                END
                            FROM Beer.BeerPostRating
                            WHERE BeerPostID = @BeerPostId
                              AND RatedByID = @UserId
                              AND ValidTo IS NULL;

                            SET @ChangedAt = ISNULL(@ChangedAt, @Now);

                            UPDATE Beer.BeerPostRating
                            SET ValidTo = @ChangedAt
                            WHERE BeerPostID = @BeerPostId
                              AND RatedByID = @UserId
                              AND ValidTo IS NULL;

                            INSERT INTO Beer.BeerPostRating (BeerPostID, RatedByID, Rating, ValidFrom)
                            VALUES (@BeerPostId, @UserId, @Rating, @ChangedAt);
                        END;

                        COMMIT;
                    END TRY
                    BEGIN CATCH
                        IF XACT_STATE() <> 0 ROLLBACK;
                        IF ERROR_NUMBER() = 547 AND NOT EXISTS (
                            SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @UserId
                        )
                            THROW 50404, 'User not found.', 1;
                        THROW;
                    END CATCH;
                    """,
                    new
                    {
                        BeerPostId = beerPostId,
                        UserId = userId,
                        Rating = rating,
                    },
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
    public async Task RemoveAsync(
        Guid beerPostId,
        Guid userId,
        CancellationToken cancellationToken = default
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

                    DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();

                    UPDATE Beer.BeerPostRating
                    SET ValidTo = CASE
                            WHEN @Now > ValidFrom THEN @Now
                            ELSE DATEADD(millisecond, 1, ValidFrom)
                        END
                    WHERE BeerPostID = @BeerPostId
                      AND RatedByID = @UserId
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
