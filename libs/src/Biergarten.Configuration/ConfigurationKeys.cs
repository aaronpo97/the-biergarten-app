namespace Biergarten.Configuration;

/// <summary>The names of the configuration settings.</summary>
/// <remarks>Each name is also the name of an environment variable.</remarks>
public static class ConfigurationKeys
{
    public const string AccessTokenSecret = "ACCESS_TOKEN_SECRET";
    public const string RefreshTokenSecret = "REFRESH_TOKEN_SECRET";
    public const string ConfirmationTokenSecret = "CONFIRMATION_TOKEN_SECRET";

    public const string WebsiteBaseUrl = "WEBSITE_BASE_URL";

    public const string SmtpHost = "SMTP_HOST";
    public const string SmtpPort = "SMTP_PORT";
    public const string SmtpUsername = "SMTP_USERNAME";
    public const string SmtpPassword = "SMTP_PASSWORD";
    public const string SmtpUseSsl = "SMTP_USE_SSL";
    public const string SmtpFromEmail = "SMTP_FROM_EMAIL";
    public const string SmtpFromName = "SMTP_FROM_NAME";

    public const string SeaweedFsServiceUrl = "SEAWEEDFS_SERVICE_URL";

    /// <summary>The public base URL of the object store, for signed download URLs.</summary>
    /// <remarks>
    ///     The default is <see cref="SeaweedFsServiceUrl" />. The signature includes the host, so a
    ///     browser cannot use a URL that was signed for the internal endpoint.
    /// </remarks>
    public const string SeaweedFsPublicUrl = "SEAWEEDFS_PUBLIC_URL";

    public const string SeaweedFsAccessKeyId = "SEAWEEDFS_ACCESS_KEY_ID";
    public const string SeaweedFsSecretAccessKey = "SEAWEEDFS_SECRET_ACCESS_KEY";
    public const string SeaweedFsBucket = "SEAWEEDFS_BUCKET";

    public const string DbServer = "DB_SERVER";
    public const string DbUser = "DB_USER";
    public const string DbPassword = "DB_PASSWORD";
    public const string DbName = "DB_NAME";
    public const string DbConnectionString = "DB_CONNECTION_STRING";
    public const string DbTrustServerCertificate = "DB_TRUST_SERVER_CERTIFICATE";

    /// <summary>
    ///     The name of the pipeline staging database, on the same SQL Server instance as
    ///     <see cref="DbName" />.
    /// </summary>
    public const string PipelineDbName = "PIPELINE_DB_NAME";
    public const string PipelineDbConnectionString = "PIPELINE_DB_CONNECTION_STRING";
    public const string PipelineBakRestorePath = "PIPELINE_BAK_RESTORE_PATH";
    public const string PipelineDataDirectory = "PIPELINE_DATA_DIRECTORY";

    /// <summary>The name of the featured-brewery selection strategy.</summary>
    /// <remarks>The default is <c>Random</c>.</remarks>
    public const string FeaturedBrewerySelectionStrategy = "FEATURED_BREWERY_SELECTION_STRATEGY";

    /// <summary>
    ///     The number of days for which the rotation does not select a featured brewery again.
    /// </summary>
    /// <remarks>
    ///     If all breweries are in cooldown, the rotation selects the one with the oldest feature.
    ///     The range is 1 to 30, and the default is 7.
    /// </remarks>
    public const string FeaturedBreweryCooldownDays = "FEATURED_BREWERY_COOLDOWN_DAYS";

    /// <summary>The maximum number of retries for a failed startup rotation.</summary>
    /// <remarks>The range is 0 to 5, and the default is 5.</remarks>
    public const string FeaturedBreweryStartupMaxRetries = "FEATURED_BREWERY_STARTUP_MAX_RETRIES";

    /// <summary>The number of years after the current year that a founding year can be.</summary>
    /// <remarks>The range is 0 to 100, and the default is 4.</remarks>
    public const string BreweryMaxFoundingYearsAhead = "BREWERY_MAX_FOUNDING_YEARS_AHEAD";

    public const string ClearDatabase = "CLEAR_DATABASE";
}
