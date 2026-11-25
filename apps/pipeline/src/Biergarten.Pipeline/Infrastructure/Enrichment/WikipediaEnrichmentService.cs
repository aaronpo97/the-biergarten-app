using System.Text.Json;
using Biergarten.Pipeline.Domain.Models.Cities;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     Builds a city's brewing context by combining the Wikipedia extracts for "brewing" and
///     "beer in {country}".
/// </summary>
public sealed partial class WikipediaEnrichmentService(
    IHttpClientFactory httpClientFactory,
    ILogger<WikipediaEnrichmentService> logger
) : IEnrichmentService
{
    private const string ApiBase = "https://en.wikipedia.org/w/api.php";
    private const string BrewingQuery = "brewing";

    /// <summary>Per-query extract cache; the "brewing" extract in particular is reused across every city.</summary>
    private readonly Dictionary<string, string> _extractCache = [];

    /// <remarks>Never throws: a failed or empty lookup for either query is logged and contributes nothing.</remarks>
    /// <inheritdoc />
    public async Task<string> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    )
    {
        string countryQuery = $"beer in {city.Country}";
        string brewingExtract = await FetchExtractAsync(BrewingQuery, cancellationToken);
        string countryExtract = await FetchExtractAsync(countryQuery, cancellationToken);
        string combined = string.Join(
            "\n\n",
            new[] { brewingExtract, countryExtract }.Where(extract => extract.Length > 0)
        );

        if (combined.Length == 0)
            LogNoContext(city.CityName, city.Country);
        return combined;
    }

    private async Task<string> FetchExtractAsync(string query, CancellationToken cancellationToken)
    {
        if (_extractCache.TryGetValue(query, out string? cached))
        {
            LogCacheHit(query);
            return cached;
        }

        string url = QueryHelpers.AddQueryString(
            ApiBase,
            new Dictionary<string, string?>
            {
                ["action"] = "query",
                ["titles"] = query,
                ["prop"] = "extracts",
                ["explaintext"] = "1",
                ["format"] = "json",
            }
        );

        string extract;
        try
        {
            HttpClient client = httpClientFactory.CreateClient(HttpClientNames.RateLimited);
            using HttpResponseMessage response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            await using Stream body = await response.Content.ReadAsStreamAsync(cancellationToken);
            using JsonDocument document = await JsonDocument.ParseAsync(
                body,
                cancellationToken: cancellationToken
            );
            extract = ReadFirstExtract(document.RootElement);
        }
        catch (Exception exception)
            when (exception is HttpRequestException or JsonException or TaskCanceledException
                && cancellationToken.IsCancellationRequested is false
            )
        {
            // Leave the cache unset on failure -- caching an empty result here would permanently
            // suppress context for this query after what may be a transient network error.
            LogLookupFailed(query, exception.Message);
            return string.Empty;
        }

        _extractCache[query] = extract;
        return extract;
    }

    private static string ReadFirstExtract(JsonElement root)
    {
        if (
            root.ValueKind != JsonValueKind.Object
            || root.TryGetProperty("query", out JsonElement query) is false
            || query.TryGetProperty("pages", out JsonElement pages) is false
            || pages.ValueKind != JsonValueKind.Object
        )
            return string.Empty;

        foreach (JsonProperty page in pages.EnumerateObject())
        {
            if (
                page.Value.TryGetProperty("extract", out JsonElement extract)
                && extract.ValueKind == JsonValueKind.String
            )
                return extract.GetString() ?? string.Empty;
        }
        return string.Empty;
    }

    [LoggerMessage(LogLevel.Warning, "No Wikipedia context found for {City} ({Country})")]
    private partial void LogNoContext(string city, string country);

    [LoggerMessage(LogLevel.Debug, "Wikipedia cache hit for {Query}")]
    private partial void LogCacheHit(string query);

    [LoggerMessage(LogLevel.Warning, "Wikipedia lookup failed for {Query}: {Message}")]
    private partial void LogLookupFailed(string query, string message);
}
