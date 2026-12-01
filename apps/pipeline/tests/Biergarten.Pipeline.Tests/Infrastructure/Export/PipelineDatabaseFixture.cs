using Biergarten.Data;
using Microsoft.Data.SqlClient;

namespace Biergarten.Pipeline.Tests.Infrastructure.Export;

public sealed class PipelineDatabaseFixture : IAsyncLifetime
{
    private const string ConnectionVariable = "PIPELINE_TEST_DB_CONNECTION";
    private const int ExpectedTableCount = 9;

    public string? SkipReason { get; private set; }

    public string ConnectionString { get; private set; } = string.Empty;

    public async ValueTask InitializeAsync()
    {
        string? connectionString = Environment.GetEnvironmentVariable(ConnectionVariable);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            SkipReason = $"{ConnectionVariable} is not set";
            return;
        }

        ConnectionString = connectionString;

        try
        {
            await using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();

            await using SqlCommand command = connection.CreateCommand();
            command.CommandText =
                "SELECT COUNT(*) FROM sys.tables "
                + "WHERE SCHEMA_NAME(schema_id) IN ('Generated', 'Metadata', 'Reference');";

            int tableCount = Convert.ToInt32(await command.ExecuteScalarAsync());
            if (tableCount < ExpectedTableCount)
                SkipReason =
                    $"the Pipeline schema is not published (found {tableCount} of {ExpectedTableCount} tables)";
        }
        catch (SqlException exception)
        {
            SkipReason = $"the database is unreachable: {exception.Message}";
        }
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public ISqlConnectionFactory CreateFactory() => new FixedConnectionFactory(ConnectionString);

    private sealed class FixedConnectionFactory(string connectionString) : ISqlConnectionFactory
    {
        public string ConnectionString { get; } = connectionString;

        public SqlConnection CreateConnection() => new(ConnectionString);
    }
}
