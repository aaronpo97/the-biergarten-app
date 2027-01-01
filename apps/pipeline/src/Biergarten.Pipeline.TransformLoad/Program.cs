using System.Data;
using Biergarten.Configuration;
using Biergarten.Data;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Storage;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

internal class Program
{
    private const string BackupPipelineFileName = "pipeline.bak";

    private const string StagingLoadLockResource = "Biergarten.StagingLoad";

    /// <summary>
    ///     The result of <c>sp_getapplock</c> when a different session holds the lock.
    /// </summary>
    private const int LockTimeoutResult = -1;

    private static readonly string[] StagingLoadProcedures =
    [
        "Load.LoadGeography",
        "Load.LoadUsers",
        "Load.LoadBreweries",
        "Load.LoadBeerStyles",
        "Load.LoadBeers",
    ];

    private sealed record RestorationSettings(
        string BackupPath,
        string DataDirectory,
        string TargetDatabaseName,
        string MasterConnectionString
    );

    public static async Task Main()
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddEnvironmentVariables();
        ConfigurationManager configuration = builder.Configuration;

        await using SqlConnection appConnection = new(GetAppDbConnectionString(configuration));
        await appConnection.OpenAsync();

        // The restore replaces the staging data that a load reads, so the lock must include the two
        // operations.
        await AcquireStagingLoadLockAsync(appConnection);

        if (File.Exists(BackupPipelineFileName))
        {
            RestorationSettings settings = LoadRestorationSettings(configuration);
            await RestoreSeedDatabaseAsync(settings);
        }

        await RunTransformLoadPipelineAsync(configuration, appConnection);
    }

    private static RestorationSettings LoadRestorationSettings(IConfiguration configuration)
    {
        string targetDatabaseName = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.PipelineDbName
        );

        string backupPath = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.PipelineBakRestorePath
        );

        string dataDirectory = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.PipelineDataDirectory
        );

        if (
            !SqlConnectionStringHelper.TryGetMasterConnectionString(
                configuration,
                out string? masterConnectionString
            )
        )
        {
            throw new InvalidOperationException(
                "Could not resolve a master database connection string. Set DB_SERVER, DB_USER, DB_PASSWORD env vars."
            );
        }

        return new RestorationSettings(
            BackupPath: backupPath,
            DataDirectory: dataDirectory,
            TargetDatabaseName: targetDatabaseName,
            MasterConnectionString: masterConnectionString
        );
    }

    private static async Task RestoreSeedDatabaseAsync(RestorationSettings settings)
    {
        string? backupDirectory = Path.GetDirectoryName(settings.BackupPath);
        if (!string.IsNullOrEmpty(backupDirectory))
        {
            Directory.CreateDirectory(backupDirectory);
        }

        File.Copy(BackupPipelineFileName, settings.BackupPath, overwrite: true);

        string dataFilePath = Path.Combine(
            settings.DataDirectory,
            $"{settings.TargetDatabaseName}.mdf"
        );
        string logFilePath = Path.Combine(
            settings.DataDirectory,
            $"{settings.TargetDatabaseName}_log.ldf"
        );

        string restoreSql = $"""
            RESTORE DATABASE [{settings.TargetDatabaseName}]
            FROM DISK = N'{settings.BackupPath}'
            WITH MOVE N'BiergartenPipeline' TO N'{dataFilePath}',
                 MOVE N'BiergartenPipeline_log' TO N'{logFilePath}',
                 REPLACE;
            """;

        await using SqlConnection connection = new(settings.MasterConnectionString);
        await connection.OpenAsync();

        await using SqlCommand command = new(restoreSql, connection) { CommandTimeout = 300 };
        await command.ExecuteNonQueryAsync();

        Console.WriteLine($"Restored '{settings.TargetDatabaseName}' from {settings.BackupPath}.");
    }

    private static async Task RunTransformLoadPipelineAsync(
        IConfiguration configuration,
        SqlConnection appConnection
    )
    {
        if (File.Exists(BackupPipelineFileName))
        {
            RestorationSettings settings = LoadRestorationSettings(configuration);
            await GenerateAndUploadAvatarsAsync(configuration, settings);
        }

        await ExecuteStagingLoadAsync(appConnection);
    }

    private static async Task GenerateAndUploadAvatarsAsync(
        IConfiguration configuration,
        RestorationSettings settings
    )
    {
        SqlConnectionStringBuilder pipelineBuilder = new(settings.MasterConnectionString)
        {
            InitialCatalog = settings.TargetDatabaseName,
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

    private static string GetAppDbConnectionString(IConfiguration configuration)
    {
        if (
            !SqlConnectionStringHelper.TryGetStandardDbConnectionString(
                configuration,
                out string appDbConnectionString
            )
        )
        {
            throw new InvalidOperationException(
                "Could not resolve an application database connection string. Set DB_SERVER, DB_NAME, DB_USER, DB_PASSWORD env vars."
            );
        }

        return appDbConnectionString;
    }

    /// <summary>Locks the staging load until the connection closes.</summary>
    /// <remarks>
    ///     SqlClient does not reconnect a session that holds an application lock, so a lost lock
    ///     makes the load fail.
    /// </remarks>
    private static async Task AcquireStagingLoadLockAsync(SqlConnection appConnection)
    {
        int lockResult = await appConnection.ExecuteScalarAsync<int>(
            """
            DECLARE @Result INT;
            EXEC @Result = sp_getapplock
                @Resource = @Resource,
                @LockMode = N'Exclusive',
                @LockOwner = N'Session',
                @LockTimeout = 0;
            SELECT @Result;
            """,
            new { Resource = StagingLoadLockResource }
        );

        if (lockResult == LockTimeoutResult)
        {
            throw new InvalidOperationException(
                $"Cannot start the staging load: another load holds the '{StagingLoadLockResource}' application lock."
            );
        }

        if (lockResult < 0)
        {
            throw new InvalidOperationException(
                $"Cannot start the staging load: the request for the '{StagingLoadLockResource}' application lock failed (sp_getapplock returned {lockResult})."
            );
        }
    }

    private static async Task ExecuteStagingLoadAsync(SqlConnection appConnection)
    {
        // The procedures send a message for each designed fallback, for example a skipped
        // duplicate.
        appConnection.InfoMessage += (_, e) => Console.Error.WriteLine($"warn: {e.Message}");

        await using SqlTransaction transaction = (SqlTransaction)
            await appConnection.BeginTransactionAsync();

        foreach (string procedure in StagingLoadProcedures)
        {
            try
            {
                await appConnection.ExecuteAsync(
                    procedure,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 120
                );
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException(
                    $"Stored procedure {procedure} failed during the staging load. The load was rolled back.",
                    ex
                );
            }
        }

        await transaction.CommitAsync();

        Console.WriteLine("Loaded staging data into the application database.");
    }
}
