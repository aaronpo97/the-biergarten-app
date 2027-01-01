namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>The names of the <see cref="IHttpClientFactory" /> clients of the pipeline.</summary>
public static class HttpClientNames
{
    /// <summary>
    ///     The client with <see cref="RateLimitingHandler" />, for requests to Nominatim and
    ///     Wikipedia.
    /// </summary>
    public const string RateLimited = "rate-limited";

    /// <summary>The User-Agent header of <see cref="RateLimited" /> requests.</summary>
    /// <remarks>
    ///     The Wikimedia and Nominatim policies ask for a contact URL. A client without one gets
    ///     lower rate limits.
    /// </remarks>
    public const string UserAgent = "biergarten-pipeline/1.0 (https://thebiergarten.app)";
}
