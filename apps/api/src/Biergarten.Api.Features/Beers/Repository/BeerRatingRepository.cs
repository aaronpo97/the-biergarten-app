using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>Implements beer rating persistence with Dapper.</summary>
/// <remarks>
///     Each batch closes a rating a minimum of 1 ms after <c>ValidFrom</c>. Thus, a close in the
///     same millisecond agrees with <c>CK_BeerPostRating_ValidRange</c>. See
///     <c>docs/web/write-design.md</c>, D7.
/// </remarks>
public class BeerRatingRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerRatingRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     Closes the previous active rating only if its value is different from the new value. The
    ///     batch sets <c>ValidTo</c> and does not delete the row.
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
            // The batch locks the account row first, because an account delete also starts there.
            // The batch then locks the beer row with a shared HOLDLOCK, which a cascade delete also
            // locks before the rating rows. Because the lock order is the same, the writes wait and
            // cannot deadlock. The key lock on the active rating makes the requests of one user run
            // one at a time. Thus, a duplicate key error is a failure. See
            // docs/web/write-design.md, D6. The batch reads @Now after the locks, so that a request
            // that waited gets the current time.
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
