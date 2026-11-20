using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Pipeline.Tests.Infrastructure.Enrichment;

public class WikipediaEnrichmentServiceTests
{
    private static readonly City Montreal = new(
        CityName: "Montréal",
        StateProvince: "Quebec",
        Iso31662: "CA-QC",
        Country: "Canada",
        Iso31661: "CA",
        Longitude: -73.5673,
        Latitude: 45.5017,
        LocalLanguages: ["fr"],
        PostalCode: PostalCodeSpec.Empty
    );

    private static readonly City Brussels = Montreal with
    {
        CityName = "Brussels",
        Country = "Belgium",
        Iso31661 = "BE",
    };

    private static string PageJson(string extract) =>
        System.Text.Json.JsonSerializer.Serialize(
            new
            {
                query = new
                {
                    pages = new Dictionary<string, object>
                    {
                        ["12345"] = new
                        {
                            pageid = 12345,
                            title = "t",
                            extract,
                        },
                    },
                },
            }
        );

    private static WikipediaEnrichmentService Create(StubHttpMessageHandler handler) =>
        new(handler.AsFactory(), NullLogger<WikipediaEnrichmentService>.Instance);

    [Fact]
    public async Task GetLocationContextAsync_QueriesTheBrewingArticleAndTheCountryArticle()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(PageJson("ctx"));

        await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        handler.RequestedUrls.Should().HaveCount(2);

        handler.RequestedUrls[0].Should().Contain("titles=brewing");
        handler.RequestedUrls[1].Should().Contain("titles=beer%20in%20Canada");
        handler
            .RequestedUrls.Should()
            .AllSatisfy(url =>
            {
                url.Should().StartWith("https://en.wikipedia.org/w/api.php");
                url.Should().Contain("prop=extracts");
                url.Should().Contain("explaintext=1");
                url.Should().Contain("format=json");
            });
    }

    [Fact]
    public async Task GetLocationContextAsync_SendsTheRequiredUserAgent()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(PageJson("ctx"));

        await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        handler.Requests[0].Headers.UserAgent.ToString().Should().Be(HttpClientNames.UserAgent);
    }

    [Fact]
    public async Task GetLocationContextAsync_JoinsBothExtracts()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningSequence(
            PageJson("Brewing is old."),
            PageJson("Belgium brews a lot.")
        );

        string context = await Create(handler)
            .GetLocationContextAsync(Brussels, TestContext.Current.CancellationToken);

        context.Should().Be("Brewing is old.\n\nBelgium brews a lot.");
    }

    [Fact]
    public async Task GetLocationContextAsync_CachesByQuerySoTheBrewingArticleIsFetchedOnce()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(PageJson("ctx"));
        WikipediaEnrichmentService service = Create(handler);

        await service.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);
        await service.GetLocationContextAsync(Brussels, TestContext.Current.CancellationToken);

        handler.RequestedUrls.Should().HaveCount(3);
        handler.RequestedUrls.Count(url => url.Contains("titles=brewing")).Should().Be(1);
    }

    [Fact]
    public async Task GetLocationContextAsync_WithSameCityTwice_MakesNoSecondRequest()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(PageJson("ctx"));
        WikipediaEnrichmentService service = Create(handler);

        await service.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);
        await service.GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        handler.RequestedUrls.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetLocationContextAsync_WithMalformedJson_SoftFailsToEmpty()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson("{not json");

        string context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context.Should().BeEmpty();
    }

    [Fact]
    public async Task GetLocationContextAsync_WithNoPagesBlock_SoftFailsToEmpty()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson("""{"query":{}}""");

        string context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context.Should().BeEmpty();
    }

    [Fact]
    public async Task GetLocationContextAsync_WhenTheRequestFails_SoftFailsToEmpty()
    {
        StubHttpMessageHandler handler = new(_ =>
            throw new HttpRequestException("wikipedia is unreachable")
        );

        string context = await Create(handler)
            .GetLocationContextAsync(Montreal, TestContext.Current.CancellationToken);

        context.Should().BeEmpty();
    }
}
