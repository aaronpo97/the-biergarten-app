namespace Biergarten.Configuration;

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

    /// <summary>
    ///     The browser-reachable base URL of the object store, used to sign download URLs. Falls
    ///     back to <see cref="SeaweedFsServiceUrl" /> when unset: SigV4 covers the host, so a URL
    ///     signed against the container-internal endpoint is only usable by callers that can
    ///     resolve that host.
    /// </summary>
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
    ///     The pipeline staging database's name, on the same SQL Server instance as <see cref="DbName" />.
    /// </summary>
    public const string PipelineDbName = "PIPELINE_DB_NAME";
    public const string PipelineDbConnectionString = "PIPELINE_DB_CONNECTION_STRING";
    public const string PipelineBakRestorePath = "PIPELINE_BAK_RESTORE_PATH";
    public const string PipelineDataDirectory = "PIPELINE_DATA_DIRECTORY";

    /// <summary>
    ///     The name of the featured-brewery selection strategy. Defaults to <c>Random</c>.
    /// </summary>
    public const string FeaturedBrewerySelectionStrategy = "FEATURED_BREWERY_SELECTION_STRATEGY";

    /// <summary>
    ///     The number of days for which the rotation does not select a featured brewery again. If each
    ///     brewery is in cooldown, the rotation selects the least recently featured one. From 1 to 30;
    ///     defaults to 7.
    /// </summary>
    public const string FeaturedBreweryCooldownDays = "FEATURED_BREWERY_COOLDOWN_DAYS";

    /// <summary>
    ///     The number of times that a failed startup rotation is tried again. From 0 to 5; defaults to 5.
    /// </summary>
    public const string FeaturedBreweryStartupMaxRetries = "FEATURED_BREWERY_STARTUP_MAX_RETRIES";

    /// <summary>
    ///     The number of years after the current year that a founding year can be. From 0 to 100;
    ///     defaults to 4.
    /// </summary>
    public const string BreweryMaxFoundingYearsAhead = "BREWERY_MAX_FOUNDING_YEARS_AHEAD";

    public const string ClearDatabase = "CLEAR_DATABASE";
}
