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
    ///     Closes the previous active rating only if its value is different from the new value. The
    ///     batch sets <c>ValidTo</c> and does not delete the row.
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
            // The batch locks the account row first, because an account delete also starts there.
            // The batch then locks the brewery row with a shared HOLDLOCK, which a cascade delete
            // also locks before the rating rows. Because the lock order is the same, the writes
            // wait and cannot deadlock. Ratings by different users do not wait for each other. The
            // key lock on the active rating makes the requests of one user run one at a time. See
            // docs/web/write-design.md, D6.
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
            // A different request for the same brewery and user inserted its active rating first.
            // XACT_ABORT rolled back this batch. The operation is idempotent, so this is not an
            // error.
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

    /// <summary>
    ///     Returns <see langword="true" /> for a duplicate key violation (SQL Server error 2601 or
    ///     2627).
    /// </summary>
    private static bool IsDuplicateKeyViolation(SqlException ex) => ex.Number is 2601 or 2627;
}
