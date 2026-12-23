using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Implements brewery rating persistence with Dapper.
/// </summary>
public class BreweryRatingRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBreweryRatingRepository
{
    /// <inheritdoc />
    /// <remarks>
    ///     Closes out the previous active rating only if its value differs from the new one, and
    ///     never deletes it, only closes it via <c>ValidTo</c>.
    /// </remarks>
    public async Task UpsertAsync(
        Guid breweryPostId,
        Guid userId,
        int rating,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The batch locks the account row first, then the brewery row. An account delete starts
            // at the account row, so the two writes wait for each other in turn.
            // The shared HOLDLOCK on the brewery row blocks a cascade delete and takes the parent
            // lock before the rating rows, in the same order as that delete, so the two cannot
            // deadlock. Ratings by different users do not wait for each other; the key lock on
            // the active rating serialises requests by one user. See docs/web/write-design.md, D6.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    // language=sql
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM [Auth].[UserAccount] WITH (HOLDLOCK)
                        WHERE [UserAccountID] = @UserId
                    )
                        THROW 50404, 'User not found.', 1;

                    IF NOT EXISTS (
                        SELECT 1 FROM [Brewery].[BreweryPost] WITH (HOLDLOCK)
                        WHERE [BreweryPostID] = @BreweryPostId
                    )
                        THROW 50404, 'Brewery not found.', 1;

                    IF NOT EXISTS (
                        SELECT 1 FROM [Brewery].[BreweryPostRating] WITH (UPDLOCK, HOLDLOCK)
                        WHERE [BreweryPostID] = @BreweryPostId
                          AND [RatedByID] = @UserId
                          AND [ValidTo] IS NULL
                          AND [Rating] = @Rating
                    )
                    BEGIN
                        UPDATE [Brewery].[BreweryPostRating]
                        SET [ValidTo] = SYSUTCDATETIME()
                        WHERE [BreweryPostID] = @BreweryPostId
                          AND [RatedByID] = @UserId
                          AND [ValidTo] IS NULL;

                        INSERT INTO [Brewery].[BreweryPostRating]
                            (
                                  [BreweryPostID]
                                , [RatedByID]
                                , [Rating]
                            )
                        VALUES
                            (
                                  @BreweryPostId
                                , @UserId
                                , @Rating
                            );
                    END;

                    COMMIT;
                    """,
                    new
                    {
                        BreweryPostId = breweryPostId,
                        UserId = userId,
                        Rating = rating,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex) when (IsDuplicateKeyViolation(ex))
        {
            // A concurrent request for the same (brewery, user) pair committed its active rating
            // row first. XACT_ABORT rolled this batch back. Keep behavior idempotent rather than
            // surfacing the unique index violation.
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <summary>
    ///     Determines whether a <see cref="SqlException" /> is a duplicate key violation (SQL
    ///     Server error 2601 or 2627).
    /// </summary>
    private static bool IsDuplicateKeyViolation(SqlException ex) => ex.Number is 2601 or 2627;
}
