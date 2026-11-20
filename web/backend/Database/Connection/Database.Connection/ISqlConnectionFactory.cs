using Microsoft.Data.SqlClient;

namespace Database.Connection;

/// <summary>
///     Resolves SQL Server connections for the application.
/// </summary>
public interface ISqlConnectionFactory
{
    /// <summary>
    ///     Gets the resolved SQL Server connection string.
    /// </summary>
    public string ConnectionString { get; }

    /// <summary>
    ///     Creates a new, unopened <see cref="SqlConnection" /> using <see cref="ConnectionString" />.
    /// </summary>
    public SqlConnection CreateConnection();
}
