using Microsoft.Data.SqlClient;

namespace Biergarten.Data;

/// <summary>Creates SQL Server connections.</summary>
public interface ISqlConnectionFactory
{
    /// <summary>Gets the SQL Server connection string.</summary>
    public string ConnectionString { get; }

    /// <summary>Creates a connection that is not open.</summary>
    /// <remarks>The caller must open and dispose it.</remarks>
    public SqlConnection CreateConnection();
}
