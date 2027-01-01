using System.Net;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

namespace Biergarten.Pipeline.Tests.Infrastructure.Enrichment;

public sealed class WikipediaEnrichmentServiceTests : IDisposable
{
    private static readonly Citation CityArticle = TestSources.Article("Montreal", "en", 1001);
    private static readonly Citation BeerArticle = TestSources.Article(
        "Beer in Canada",
        "en",
        1002
    );
    private static readonly Citation FrenchArticle = TestSources.Article("Montréal", "fr", 2001);

    private static readonly City Montreal = new(
        "Montréal",
        "Quebec",
        "CA-QC",
        "Canada",
        "CA",
        -73.5673,
        45.5017,
        ["fr"],
        PostalCodeSpec.Empty,
        [CityArticle, BeerArticle, FrenchArticle],
        [TestSources.GeoNames]
    );

    private readonly string _cacheDirectory = Path.Combine(
        Path.GetTempPath(),
        "biergarten-wikipedia-tests",
        Guid.NewGuid().ToString("N")
    );

    private readonly CapturingLogger _logger = new();

    public void Dispose()
    {
        if (Directory.Exists(_cacheDirectory))
            Directory.Delete(_cacheDirectory, recursive: true);
    }

    private static HttpResponseMessage Html(
        string body,
        HttpStatusCode status = HttpStatusCode.OK
    ) => new(status) { Content = new StringContent(body, Encoding.UTF8, "text/html") };

    private static string Page(string paragraph) =>
        $"<html><body><section><p id=\"a\">{paragraph}<sup class=\"mw-ref reference\">"
        + "<a href=\"#cite_note-1\">[1]</a></sup></p><table><tr><td><p>infobox</p></td></tr></table>"
        + "</section></body></html>";

    private static StubHttpMessageHandler Serving(Func<string, string> paragraphFor) =>
        new(request => Html(Page(paragraphFor(request.RequestUri!.AbsoluteUri))));

    private WikipediaEnrichmentService Create(
        StubHttpMessageHandler handler,
        string? cacheDirectory = null
    ) =>
        new(
            handler.AsFactory(),
            new WikipediaCacheOptions(cacheDirectory ?? _cacheDirectory),
            new FakeTimeProvider(new DateTimeOffset(2026, 11, 26, 0, 0, 0, TimeSpan.Zero)),
            _logger
        );

    private string CachePath(Citation source) =>
        Path.Combine(
            _cacheDirectory,
            source.Revision!.Language,
            $"{source.Revision.RevisionId}.json"
        );

    [Fact]
    public async Task GetLocationContextAsync_FetchesEachCitedRevisionFromItsLanguageSite()
    {
        StubHttpMessageHandler handler = Serving(url => $"text of {url}");

        IReadOnlyList<SourceExtract> context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        handler
            .RequestedUrls.Should()
            .Equal(
                "https://en.wikipedia.org/w/rest.php/v1/revision/1001/html",
                "https://en.wikipedia.org/w/rest.php/v1/revision/1002/html",
                "https://fr.wikipedia.org/w/rest.php/v1/revision/2001/html"
            );
        context.Select(extract => extract.Source).Should().Equal(Montreal.Sources);
    }

    [Fact]
    public async Task GetLocationContextAsync_AsksForHtmlWithTheContactUserAgent()
    {
        StubHttpMessageHandler handler = Serving(_ => "text");

        await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        HttpRequestMessage request = handler.Requests[0];
        request.Headers.UserAgent.ToString().Should().Be(HttpClientNames.UserAgent);
        request.Headers.Accept.Should().ContainSingle(value => value.MediaType == "text/html");
    }

    [Fact]
    public async Task GetLocationContextAsync_KeepsParagraphProseAndDropsReferencesAndTables()
    {
        StubHttpMessageHandler handler = Serving(_ => "Montréal &amp; beer");

        IReadOnlyList<SourceExtract> context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context[0].Text.Should().Be("Montréal & beer");
    }

    [Fact]
    public async Task GetLocationContextAsync_WritesEachRevisionToTheCache()
    {
        StubHttpMessageHandler handler = Serving(_ => "cached text");

        await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        using JsonDocument entry = JsonDocument.Parse(
            await File.ReadAllTextAsync(
                CachePath(FrenchArticle),
                TestContext.Current.CancellationToken
            )
        );
        entry.RootElement.GetProperty("revision_id").GetInt64().Should().Be(2001);
        entry.RootElement.GetProperty("language").GetString().Should().Be("fr");
        entry.RootElement.GetProperty("extract").GetString().Should().StartWith("cached text");
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheCacheMoveFails_WarnsAndLeavesNoTemporaryFile()
    {
        // A folder at the path of the entry makes File.Move fail after the write of the temporary
        // file.
        Directory.CreateDirectory(CachePath(CityArticle));
        StubHttpMessageHandler handler = Serving(_ => "fresh");

        IReadOnlyList<SourceExtract> context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context[0].Text.Should().StartWith("fresh");
        _logger.Warnings.Should().ContainSingle(message => message.Contains("write failed"));
        Directory
            .EnumerateFiles(_cacheDirectory, "*.tmp", SearchOption.AllDirectories)
            .Should()
            .BeEmpty();
    }

    [Fact]
    public async Task GetLocationContextAsync_WithTwoRunsWritingTheSameRevision_CachesItOnce()
    {
        WikipediaEnrichmentService first = Create(Serving(_ => "text"));
        WikipediaEnrichmentService second = Create(Serving(_ => "text"));

        await Task.WhenAll(
            first.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken),
            second.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken)
        );

        _logger.Warnings.Should().BeEmpty();
        File.Exists(CachePath(CityArticle)).Should().BeTrue();
        Directory
            .EnumerateFiles(_cacheDirectory, "*.tmp", SearchOption.AllDirectories)
            .Should()
            .BeEmpty();
    }

    [Fact]
    public async Task GetLocationContextAsync_WithACachedRevision_MakesNoRequest()
    {
        await Create(Serving(_ => "first run"))
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);
        StubHttpMessageHandler secondRun = Serving(_ => "second run");

        IReadOnlyList<SourceExtract> context = await Create(secondRun)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        secondRun.Requests.Should().BeEmpty();
        context.Should().AllSatisfy(extract => extract.Text.Should().StartWith("first run"));
    }

    [Fact]
    public async Task GetLocationContextAsync_WithTheSameRevisionTwice_FetchesItOnce()
    {
        StubHttpMessageHandler handler = Serving(_ => "text");
        WikipediaEnrichmentService service = Create(handler);
        City quebec = Montreal with { CityName = "Québec", Sources = [BeerArticle] };

        await service.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);
        await service.GetLocationContextAsync(quebec, TestContext.Current.CancellationToken);

        handler.RequestedUrls.Count(url => url.Contains("/1002/")).Should().Be(1);
    }

    [Fact]
    public async Task GetLocationContextAsync_WithACorruptCacheEntry_WarnsFetchesAgainAndOverwrites()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CachePath(CityArticle))!);
        await File.WriteAllTextAsync(
            CachePath(CityArticle),
            "{not json",
            TestContext.Current.CancellationToken
        );
        StubHttpMessageHandler handler = Serving(_ => "fresh");

        IReadOnlyList<SourceExtract> context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context[0].Text.Should().StartWith("fresh");
        handler.RequestedUrls.Should().Contain(url => url.Contains("/1001/"));
        _logger.Warnings.Should().Contain(message => message.Contains(CachePath(CityArticle)));
        (await File.ReadAllTextAsync(CachePath(CityArticle), TestContext.Current.CancellationToken))
            .Should()
            .Contain("fresh");
    }

    [Fact]
    public async Task GetLocationContextAsync_WithACacheEntryForAnotherRevision_FetchesAgain()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CachePath(CityArticle))!);
        await File.WriteAllTextAsync(
            CachePath(CityArticle),
            """{"title":"x","language":"en","revision_id":999,"fetched_at":"2026-01-01T00:00:00Z","extract":"stale"}""",
            TestContext.Current.CancellationToken
        );
        StubHttpMessageHandler handler = Serving(_ => "fresh");

        IReadOnlyList<SourceExtract> context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context[0].Text.Should().StartWith("fresh");
        _logger.Warnings.Should().ContainSingle();
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheCacheCannotBeWritten_WarnsAndReturnsTheText()
    {
        string blocked = Path.Combine(_cacheDirectory, "blocked");
        Directory.CreateDirectory(_cacheDirectory);
        await File.WriteAllTextAsync(
            blocked,
            "a file, not a folder",
            TestContext.Current.CancellationToken
        );

        IReadOnlyList<SourceExtract> context = await Create(Serving(_ => "text"), blocked)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context.Should().HaveCount(3);
        _logger
            .Warnings.Should()
            .HaveCount(3)
            .And.AllSatisfy(m => m.Should().Contain("write failed"));
    }

    [Fact]
    public async Task GetLocationContextAsync_WithACorruptCacheEntryAndAFailedFetch_Throws()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CachePath(CityArticle))!);
        await File.WriteAllTextAsync(
            CachePath(CityArticle),
            "{not json",
            TestContext.Current.CancellationToken
        );
        StubHttpMessageHandler handler = new(_ => Html("gone", HttpStatusCode.NotFound));

        Func<Task> act = () =>
            Create(handler)
                .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<EnrichmentException>())
            .Which.Url.Should()
            .Be(CityArticle.Url);
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheRevisionIsNotFound_ThrowsNamingTheCityAndUrl()
    {
        StubHttpMessageHandler handler = new(_ => Html("gone", HttpStatusCode.NotFound));

        Func<Task> act = () =>
            Create(handler)
                .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        EnrichmentException error = (await act.Should().ThrowAsync<EnrichmentException>()).Which;
        error.CityName.Should().Be("Montréal");
        error.Url.Should().Be(CityArticle.Url);
        error.Message.Should().Contain("404");
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheRequestFails_ThrowsWithTheCause()
    {
        StubHttpMessageHandler handler = new(_ =>
            throw new HttpRequestException("wikipedia is unreachable")
        );

        Func<Task> act = () =>
            Create(handler)
                .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        (
            await act.Should().ThrowAsync<EnrichmentException>()
        ).WithInnerException<HttpRequestException>();
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheRevisionHasNoParagraphText_Throws()
    {
        StubHttpMessageHandler handler = new(_ =>
            Html("<html><body><table></table></body></html>")
        );

        Func<Task> act = () =>
            Create(handler)
                .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<EnrichmentException>())
            .Which.Message.Should()
            .Contain("no paragraph text");
    }

    [Fact]
    public async Task GetLocationContextAsync_WithNoSources_Throws()
    {
        StubHttpMessageHandler handler = Serving(_ => "text");

        Func<Task> act = () =>
            Create(handler)
                .GetLocationContextAsync(
                    Montreal with
                    {
                        Sources = [],
                    },
                    TestContext.Current.CancellationToken
                );

        (await act.Should().ThrowAsync<EnrichmentException>())
            .Which.Message.Should()
            .Contain("no sources");
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task GetLocationContextAsync_WithAnInvalidLanguageCode_ThrowsWithoutARequest()
    {
        StubHttpMessageHandler handler = Serving(_ => "text");
        City hostile = Montreal with
        {
            Sources =
            [
                CityArticle with
                {
                    Revision = CityArticle.Revision! with { Language = "evil.example.com/x" },
                },
            ],
        };

        Func<Task> act = () =>
            Create(handler).GetLocationContextAsync(hostile, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<EnrichmentException>();
        handler.Requests.Should().BeEmpty();
    }

    private sealed class CapturingLogger : ILogger<WikipediaEnrichmentService>
    {
        public List<string> Warnings { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        )
        {
            if (logLevel == LogLevel.Warning)
                Warnings.Add(formatter(state, exception));
        }
    }
}
