using Biergarten.Pipeline.Infrastructure.Generation;
using Configuration;
using Dapper;
using Database.Connection;
using Features.PhotoUpload.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

internal class Program
{
    private const string BackupPipelineFileName = "pipeline.bak";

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

        if (File.Exists(BackupPipelineFileName))
        {
            RestorationSettings settings = LoadRestorationSettings(configuration);
            await RestoreSeedDatabaseAsync(settings);
        }

        await RunTransformLoadPipelineAsync(configuration);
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

    private static async Task RunTransformLoadPipelineAsync(IConfiguration configuration)
    {
        if (File.Exists(BackupPipelineFileName))
        {
            RestorationSettings settings = LoadRestorationSettings(configuration);
            await GenerateAndUploadAvatarsAsync(configuration, settings);
        }

        await ExecuteStagingLoadAsync(configuration);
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

    private static async Task ExecuteStagingLoadAsync(IConfiguration configuration)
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

        await using SqlConnection appConnection = new(appDbConnectionString);
        await appConnection.OpenAsync();
        await appConnection.ExecuteAsync("EXEC Load.LoadAll;", commandTimeout: 120);

        Console.WriteLine("Loaded staging data into the application database.");
    }
}
