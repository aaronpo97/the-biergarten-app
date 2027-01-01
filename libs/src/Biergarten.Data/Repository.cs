using System.Data.Common;

namespace Biergarten.Data;

/// <summary>Supplies open connections to repositories that use Dapper.</summary>
public abstract class DapperRepository(ISqlConnectionFactory connectionFactory)
{
    /// <summary>Creates and opens a connection.</summary>
    /// <remarks>The caller must dispose it.</remarks>
    /// <exception cref="DbException">Thrown when the connection does not open.</exception>
    protected async Task<DbConnection> CreateConnection(
        CancellationToken cancellationToken = default
    )
    {
        DbConnection connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    /// <summary>Rolls back a transaction and ignores an error from the rollback.</summary>
    /// <remarks>
    ///     Thus, the caller can rethrow the exception that caused the rollback. A rollback can
    ///     fail, for example, when a lost connection already ended the transaction.
    /// </remarks>
    protected static async Task RollbackQuietlyAsync(DbTransaction transaction)
    {
        try
        {
            await transaction.RollbackAsync();
        }
        catch
        {
            // The caller rethrows the original exception.
        }
    }
}
