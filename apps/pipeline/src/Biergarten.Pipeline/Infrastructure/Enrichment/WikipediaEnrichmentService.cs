using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Biergarten.Pipeline.Domain.Models.Cities;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Where <see cref="WikipediaEnrichmentService" /> keeps its revision cache.</summary>
/// <param name="Directory">Root of the cache; files are stored as <c>&lt;lang&gt;/&lt;revid&gt;.json</c>.</param>
public sealed record WikipediaCacheOptions(string Directory)
{
    /// <summary>The git-ignored <c>.cache/wikipedia</c> folder under the working directory.</summary>
    public static WikipediaCacheOptions Default { get; } = new(Path.Combine(".cache", "wikipedia"));
}

/// <summary>
///     Builds a city's context from the exact Wikipedia revisions its curated sources cite, read
///     through a file cache keyed by language and revision ID.
/// </summary>
public sealed partial class WikipediaEnrichmentService(
    IHttpClientFactory httpClientFactory,
    WikipediaCacheOptions cacheOptions,
    TimeProvider timeProvider,
    ILogger<WikipediaEnrichmentService> logger
) : IEnrichmentService
{
    private static readonly JsonSerializerOptions CacheJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    /// <summary>Extracts already read this run; country articles repeat across many cities.</summary>
    private readonly Dictionary<WikipediaRevision, string> _memory = [];

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceExtract>> GetLocationContextAsync(
        City city,
        CancellationToken cancellationToken = default
    )
    {
        if (city.Sources.Count == 0)
            throw new EnrichmentException(city.CityName, null, "the city has no sources");

        List<SourceExtract> extracts = [];
        foreach (Citation source in city.Sources)
        {
            WikipediaRevision revision =
                source.Revision
                ?? throw new EnrichmentException(
                    city.CityName,
                    source.Url,
                    "the source is not a Wikipedia revision"
                );
            extracts.Add(
                new SourceExtract(
                    source,
                    await ReadAsync(city, source, revision, cancellationToken)
                )
            );
        }
        return extracts;
    }

    private async Task<string> ReadAsync(
        City city,
        Citation source,
        WikipediaRevision revision,
        CancellationToken cancellationToken
    )
    {
        if (LanguagePattern().IsMatch(revision.Language) is false)
            throw new EnrichmentException(
                city.CityName,
                source.Url,
                $"'{revision.Language}' is not a Wikipedia language code"
            );
        if (_memory.TryGetValue(revision, out string? remembered))
            return remembered;

        string path = Path.Combine(
            cacheOptions.Directory,
            revision.Language,
            revision.RevisionId.ToString(CultureInfo.InvariantCulture) + ".json"
        );
        string? cached = await TryReadCacheAsync(path, revision, cancellationToken);
        if (cached is not null)
        {
            _memory[revision] = cached;
            return cached;
        }

        string text = await FetchAsync(city, source, revision, cancellationToken);
        await TryWriteCacheAsync(path, source, revision, text, cancellationToken);
        _memory[revision] = text;
        return text;
    }

    private async Task<string> FetchAsync(
        City city,
        Citation source,
        WikipediaRevision revision,
        CancellationToken cancellationToken
    )
    {
        string url =
            $"https://{revision.Language}.wikipedia.org/w/rest.php/v1/revision/"
            + $"{revision.RevisionId.ToString(CultureInfo.InvariantCulture)}/html";
        string html;
        try
        {
            HttpClient client = httpClientFactory.CreateClient(HttpClientNames.RateLimited);
            using HttpRequestMessage request = new(HttpMethod.Get, url);
            // The named client defaults to JSON; this endpoint serves the revision as HTML.
            request.Headers.Accept.ParseAdd("text/html");
            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode is false)
                throw new EnrichmentException(
                    city.CityName,
                    source.Url,
                    $"GET {url} returned {(int)response.StatusCode} {response.StatusCode}"
                );
            html = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new EnrichmentException(
                city.CityName,
                source.Url,
                $"GET {url} failed: {exception.Message}",
                exception
            );
        }
        catch (TaskCanceledException exception)
            when (cancellationToken.IsCancellationRequested is false)
        {
            throw new EnrichmentException(
                city.CityName,
                source.Url,
                $"GET {url} timed out",
                exception
            );
        }

        string text = WikipediaHtml.ToPlainText(html);
        if (text.Length == 0)
            throw new EnrichmentException(
                city.CityName,
                source.Url,
                $"revision {revision.RevisionId} has no paragraph text"
            );
        return text;
    }

    // Cache faults are designed fallbacks (project rule "Errors and fallbacks"): a corrupt,
    // mismatched or unreadable entry is a miss and the revision is fetched again; a failed write
    // still returns the fetched text. Both log at warn level because they hide a fault.
    private async Task<string?> TryReadCacheAsync(
        string path,
        WikipediaRevision revision,
        CancellationToken cancellationToken
    )
    {
        if (File.Exists(path) is false)
            return null;
        try
        {
            await using FileStream stream = File.OpenRead(path);
            CacheEntry? entry = await JsonSerializer.DeserializeAsync<CacheEntry>(
                stream,
                CacheJson,
                cancellationToken
            );
            if (
                entry is null
                || entry.RevisionId != revision.RevisionId
                || entry.Language != revision.Language
                || string.IsNullOrWhiteSpace(entry.Extract)
            )
            {
                LogCacheMiss(path, "entry does not match the requested revision");
                return null;
            }
            return entry.Extract;
        }
        catch (Exception exception)
            when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            LogCacheMiss(path, exception.Message);
            return null;
        }
    }

    private async Task TryWriteCacheAsync(
        string path,
        Citation source,
        WikipediaRevision revision,
        string text,
        CancellationToken cancellationToken
    )
    {
        // A unique name per write, so concurrent runs that cache the same revision do not collide.
        string temporary = $"{path}.{Path.GetRandomFileName()}.tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            CacheEntry entry = new(
                source.Title,
                revision.Language,
                revision.RevisionId,
                timeProvider.GetUtcNow(),
                text
            );
            await using (FileStream stream = File.Create(temporary))
                await JsonSerializer.SerializeAsync(stream, entry, CacheJson, cancellationToken);
            File.Move(temporary, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            LogCacheWriteFailed(path, exception.Message);
        }
        finally
        {
            // After a cancelled or failed write the partial file must not stay in the cache folder.
            TryDelete(temporary);
        }
    }

    private void TryDelete(string temporary)
    {
        if (File.Exists(temporary) is false)
            return;
        try
        {
            File.Delete(temporary);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            LogTemporaryDeleteFailed(temporary, exception.Message);
        }
    }

    private sealed record CacheEntry(
        string Title,
        string Language,
        long RevisionId,
        DateTimeOffset FetchedAt,
        string Extract
    );

    [GeneratedRegex("^[a-z]{2,3}(?:-[a-z0-9]+)*$")]
    private static partial Regex LanguagePattern();

    [LoggerMessage(
        LogLevel.Warning,
        "Wikipedia cache miss on a bad entry {Path}: {Reason}; fetching again"
    )]
    private partial void LogCacheMiss(string path, string reason);

    [LoggerMessage(LogLevel.Warning, "Wikipedia cache write failed for {Path}: {Reason}")]
    private partial void LogCacheWriteFailed(string path, string reason);

    [LoggerMessage(LogLevel.Warning, "Wikipedia cache could not delete {Path}: {Reason}")]
    private partial void LogTemporaryDeleteFailed(string path, string reason);
}
