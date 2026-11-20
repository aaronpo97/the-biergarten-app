using Biergarten.Pipeline.Infrastructure.Generation;
using Configuration;
using Dapper;
using Database.Connection;
using Features.PhotoUpload.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();
builder.Configuration.AddEnvironmentVariables();

if (File.Exists("pipeline.bak"))
    await RestorePipelineDatabaseAsync(builder.Configuration);
else
    Console.WriteLine("No pipeline.bak found; skipping restore and avatar regeneration.");

if (
    !SqlConnectionStringHelper.TryGetStandardDbConnectionString(
        builder.Configuration,
        out string appDbConnectionString
    )
)
    throw new InvalidOperationException(
        "Could not resolve an application database connection string. Set DB_SERVER, DB_NAME, DB_USER, DB_PASSWORD env vars."
    );

await using SqlConnection appConnection = new(appDbConnectionString);
await appConnection.OpenAsync();
await appConnection.ExecuteAsync("EXEC Load.LoadAll;", commandTimeout: 120);

Console.WriteLine("Loaded staging data into the application database.");

return;

/// <summary>
///     Restores the pipeline database from <c>pipeline.bak</c> and re-uploads each generated
///     user's avatar, since avatar images are not part of the database backup.
/// </summary>
static async Task RestorePipelineDatabaseAsync(IConfiguration configuration)
{
    string targetDatabaseName = ConfigurationHelpers.GetKeyOrThrow(
        configuration,
        ConfigurationKeys.PipelineDbName
    );

    string backupPath =
        configuration["PIPELINE_BAK_RESTORE_PATH"] ?? "/var/opt/mssql/backup/pipeline.bak";
    string dataDirectory = configuration["PIPELINE_BAK_DATA_DIRECTORY"] ?? "/var/opt/mssql/data";

    Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
    File.Copy("pipeline.bak", backupPath, true);

    if (
        !SqlConnectionStringHelper.TryGetMasterConnectionString(
            configuration,
            out string masterConnectionString
        )
    )
        throw new InvalidOperationException(
            "Could not resolve a master connection string. Set DB_SERVER, DB_USER, DB_PASSWORD env vars."
        );

    await using SqlConnection connection = new(masterConnectionString);
    await connection.OpenAsync();

    string restoreSql = $"""
        RESTORE DATABASE [{targetDatabaseName}]
        FROM DISK = N'{backupPath}'
        WITH MOVE N'BiergartenPipeline' TO N'{dataDirectory}/{targetDatabaseName}.mdf',
             MOVE N'BiergartenPipeline_log' TO N'{dataDirectory}/{targetDatabaseName}_log.ldf',
             REPLACE;
        """;

    await using SqlCommand command = new(restoreSql, connection) { CommandTimeout = 300 };
    await command.ExecuteNonQueryAsync();

    Console.WriteLine($"Restored '{targetDatabaseName}' from {backupPath}.");

    SqlConnectionStringBuilder pipelineBuilder = new(masterConnectionString)
    {
        InitialCatalog = targetDatabaseName,
    };
    await using SqlConnection pipelineConnection = new(pipelineBuilder.ConnectionString);
    await pipelineConnection.OpenAsync();

    List<(Guid UserAccountId, string AvatarKey)> avatars =
    [
        .. await pipelineConnection.QueryAsync<(Guid, string)>(
            "SELECT UserAccountID, AvatarKey FROM [Generated].[User];"
        ),
    ];

    using S3FileStorageProvider fileStorageProvider = new(configuration);
    foreach ((Guid userAccountId, string avatarKey) in avatars)
    {
        byte[] avatarPng = AvatarGenerator.GeneratePng(userAccountId);
        await using MemoryStream stream = new(avatarPng);
        await fileStorageProvider.UploadAsync(avatarKey, stream, "image/png");
    }

    Console.WriteLine($"Uploaded {avatars.Count} avatar(s) to object storage.");
}
