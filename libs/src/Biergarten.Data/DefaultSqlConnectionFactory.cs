using Biergarten.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Data;

/// <summary>Creates SQL Server connections from the configuration.</summary>
public class DefaultSqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    /// <summary>Gets the connection string.</summary>
    /// <remarks>
    ///     The value of <c>DB_CONNECTION_STRING</c> has priority. If that value is absent, the
    ///     factory uses the individual <c>DB_*</c> values.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the configuration has no complete set of values.
    /// </exception>
    public string ConnectionString
    {
        get
        {
            string? fullConnectionString = configuration[ConfigurationKeys.DbConnectionString];
            if (!string.IsNullOrEmpty(fullConnectionString))
                return fullConnectionString;

            if (
                SqlConnectionStringHelper.TryGetStandardDbConnectionString(
                    configuration,
                    out var connectionString
                )
            )
                return connectionString;

            throw new InvalidOperationException(
                "Database connection string not configured. Set DB_CONNECTION_STRING or DB_SERVER, DB_NAME, DB_USER, DB_PASSWORD env vars."
            );
        }
    }

    /// <inheritdoc />
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
