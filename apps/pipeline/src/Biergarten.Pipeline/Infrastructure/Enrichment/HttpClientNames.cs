namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Named <see cref="IHttpClientFactory" /> client registrations used by the pipeline.</summary>
public static class HttpClientNames
{
    /// <summary>The client fitted with <see cref="RateLimitingHandler" />, for calls to Nominatim and Wikipedia.</summary>
    public const string RateLimited = "rate-limited";

    /// <summary>User-Agent header value sent on <see cref="RateLimited" /> requests.</summary>
    public const string UserAgent = "biergarten-pipeline/1.0";
}
