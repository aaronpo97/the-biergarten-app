using Biergarten.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Data;

/// <summary>
///     Builds SQL Server connection strings from the <c>DB_*</c> configuration values.
/// </summary>
public static class SqlConnectionStringHelper
{
    private static SqlConnectionStringBuilder MakeConfiguredConnectionBuilder(
        IConfiguration configuration
    ) =>
        new()
        {
            DataSource = ConfigurationHelpers.GetKeyOrThrow(
                configuration,
                ConfigurationKeys.DbServer
            ),
            UserID = ConfigurationHelpers.GetKeyOrThrow(configuration, ConfigurationKeys.DbUser),
            Password = ConfigurationHelpers.GetKeyOrThrow(
                configuration,
                ConfigurationKeys.DbPassword
            ),
            TrustServerCertificate = ResolveTrustServerCertificate(configuration),
            Encrypt = true,
        };

    /// <summary>
    ///     Builds a connection string for the database in <see cref="ConfigurationKeys.DbName" />.
    /// </summary>
    /// <remarks>
    ///     The method returns <see langword="false" /> if <c>DB_SERVER</c>, <c>DB_NAME</c>,
    ///     <c>DB_USER</c> or <c>DB_PASSWORD</c> is not set.
    /// </remarks>
    /// <param name="connectionString">
    ///     The connection string, or an empty string when the method returns
    ///     <see langword="false" />.
    /// </param>
    public static bool TryGetStandardDbConnectionString(
        IConfiguration configuration,
        out string connectionString
    ) =>
        TryGetStandardDbConnectionString(
            configuration,
            ConfigurationKeys.DbName,
            out connectionString
        );

    /// <summary>
    ///     Builds a connection string for the database that <paramref name="dbNameKey" /> names.
    /// </summary>
    /// <remarks>
    ///     The method returns <see langword="false" /> if <c>DB_SERVER</c>,
    ///     <paramref name="dbNameKey" />, <c>DB_USER</c> or <c>DB_PASSWORD</c> is not set.
    /// </remarks>
    /// <param name="dbNameKey">The configuration key of the database name.</param>
    /// <param name="connectionString">
    ///     The connection string, or an empty string when the method returns
    ///     <see langword="false" />.
    /// </param>
    public static bool TryGetStandardDbConnectionString(
        IConfiguration configuration,
        string dbNameKey,
        out string connectionString
    )
    {
        connectionString = string.Empty;
        try
        {
            SqlConnectionStringBuilder builder = MakeConfiguredConnectionBuilder(configuration);
            builder.InitialCatalog = ConfigurationHelpers.GetKeyOrThrow(configuration, dbNameKey);
            connectionString = builder.ConnectionString;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Builds a connection string for the <c>master</c> database.</summary>
    /// <returns><see langword="false" /> when a required <c>DB_*</c> value is not set.</returns>
    public static bool TryGetMasterConnectionString(
        IConfiguration configuration,
        out string connectionString
    )
    {
        connectionString = string.Empty;
        try
        {
            var builder = MakeConfiguredConnectionBuilder(configuration);
            builder.InitialCatalog = "master";

            connectionString = builder.ConnectionString;

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Reads the database name from a connection string.</summary>
    /// <returns>
    ///     <see langword="false" /> when the connection string is malformed. The name can be empty
    ///     when the result is <see langword="true" />.
    /// </returns>
    public static bool TryGetDatabaseNameFromConnectionString(
        string connectionString,
        out string databaseName
    )
    {
        databaseName = string.Empty;

        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            databaseName = builder.InitialCatalog;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Returns the value of <c>DB_TRUST_SERVER_CERTIFICATE</c>.</summary>
    /// <remarks>
    ///     The default is <see langword="true" />. The method also returns <see langword="true" />
    ///     when the value is not a valid boolean.
    /// </remarks>
    private static bool ResolveTrustServerCertificate(IConfiguration configuration)
    {
        return !bool.TryParse(
                configuration[ConfigurationKeys.DbTrustServerCertificate],
                out bool trustServerCertificate
            ) || trustServerCertificate;
    }
}
