using System.Data.Common;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Implements beer comment persistence with Dapper.
/// </summary>
public class BeerCommentRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerCommentRepository
{
    /// <inheritdoc />
    public async Task<BeerComment> CreateAsync(
        Guid beerPostId,
        Guid userId,
        string comment,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The beer row is the cascade parent of its comments. The shared HOLDLOCK takes the
            // parent lock before the comment rows, in the same order as a cascade delete, so the
            // two writes wait for each other in turn and cannot deadlock. The foreign key checks
            // the user in the same statement as the INSERT. Error 547 also covers CHECK
            // constraints, so the CATCH re-raises it when the user exists. See
            // docs/web/write-design.md, D4.
            return await connection.QuerySingleAsync<BeerComment>(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    DECLARE @Inserted TABLE (
                        CommentId UNIQUEIDENTIFIER,
                        Comment NVARCHAR(250),
                        CommentedById UNIQUEIDENTIFIER,
                        CreatedAt DATETIME2(3),
                        UpdatedAt DATETIME2(3)
                    );

                    BEGIN TRY
                        BEGIN TRAN;

                        IF NOT EXISTS (
                            SELECT 1 FROM Beer.BeerPost WITH (HOLDLOCK)
                            WHERE BeerPostID = @BeerPostId
                        )
                            THROW 50404, 'Beer not found.', 1;

                        INSERT INTO Beer.BeerPostComment (Comment, BeerPostID, CommentedByID)
                        OUTPUT
                            inserted.BeerPostCommentID,
                            inserted.Comment,
                            inserted.CommentedByID,
                            inserted.CreatedAt,
                            inserted.UpdatedAt
                        INTO @Inserted
                        VALUES (@Comment, @BeerPostId, @UserId);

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

                    SELECT
                        i.CommentId,
                        i.Comment,
                        i.CommentedById,
                        ua.Username AS CommentedByUsername,
                        i.CreatedAt,
                        i.UpdatedAt
                    FROM @Inserted i
                    INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = i.CommentedById;
                    """,
                    new
                    {
                        BeerPostId = beerPostId,
                        UserId = userId,
                        Comment = comment,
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
    public async Task<IEnumerable<BeerComment>> GetByBeerAsync(
        Guid beerPostId,
        int limit,
        int offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        // One batch, one round trip: the existence check tells an unknown beer (404) from a beer
        // with no comments (empty list). The comment ID breaks ties between equal CreatedAt
        // values, which gives the pages a stable order.
        await using SqlMapper.GridReader results = await connection.QueryMultipleAsync(
            new CommandDefinition(
                """
                SELECT CAST(CASE WHEN EXISTS (
                    SELECT 1 FROM Beer.BeerPost WHERE BeerPostID = @BeerPostId
                ) THEN 1 ELSE 0 END AS BIT);

                SELECT
                    c.BeerPostCommentID AS CommentId,
                    c.Comment,
                    c.CommentedByID AS CommentedById,
                    ua.Username AS CommentedByUsername,
                    c.CreatedAt,
                    c.UpdatedAt
                FROM Beer.BeerPostComment c
                INNER JOIN Auth.UserAccount ua ON ua.UserAccountID = c.CommentedByID
                WHERE c.BeerPostID = @BeerPostId
                ORDER BY c.CreatedAt DESC, c.BeerPostCommentID DESC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY;
                """,
                new
                {
                    BeerPostId = beerPostId,
                    Offset = offset,
                    Limit = limit,
                },
                cancellationToken: cancellationToken
            )
        );

        if (!await results.ReadSingleAsync<bool>())
            throw new NotFoundException($"Beer with ID {beerPostId} not found.");

        return (await results.ReadAsync<BeerComment>()).ToList();
    }
}
