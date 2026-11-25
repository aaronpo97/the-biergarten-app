using System.Data.Common;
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
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    IF NOT EXISTS (
                        SELECT 1 FROM Brewery.BreweryPostRating WITH (UPDLOCK, HOLDLOCK)
                        WHERE BreweryPostID = @BreweryPostId
                          AND RatedByID = @UserId
                          AND ValidTo IS NULL
                          AND Rating = @Rating
                    )
                    BEGIN
                        UPDATE Brewery.BreweryPostRating
                        SET ValidTo = SYSUTCDATETIME()
                        WHERE BreweryPostID = @BreweryPostId
                          AND RatedByID = @UserId
                          AND ValidTo IS NULL;

                        INSERT INTO Brewery.BreweryPostRating (BreweryPostID, RatedByID, Rating)
                        VALUES (@BreweryPostId, @UserId, @Rating);
                    END
                    """,
                    new
                    {
                        BreweryPostId = breweryPostId,
                        UserId = userId,
                        Rating = rating,
                    },
                    transaction: transaction,
                    cancellationToken: cancellationToken
                )
            );

            await transaction.CommitAsync(cancellationToken);
        }
        catch (SqlException ex) when (IsDuplicateKeyViolation(ex))
        {
            // A concurrent request for the same (brewery, user) pair committed its active rating
            // row first. Keep behavior idempotent rather than surfacing the unique index violation.
            await RollbackQuietlyAsync(transaction);
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <summary>
    ///     Determines whether a <see cref="SqlException" /> is a duplicate key violation (SQL
    ///     Server error 2601 or 2627).
    /// </summary>
    private static bool IsDuplicateKeyViolation(SqlException ex) => ex.Number is 2601 or 2627;
}
