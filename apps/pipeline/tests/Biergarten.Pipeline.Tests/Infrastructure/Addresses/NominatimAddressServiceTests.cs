using System.Globalization;
using System.Net;
using System.Text;
using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Pipeline.Tests.Infrastructure.Addresses;

public class NominatimAddressServiceTests
{
    private static NominatimAddressService Create(StubHttpMessageHandler handler) =>
        new(handler.AsFactory(), NullLogger<NominatimAddressService>.Instance);

    [Fact]
    public async Task ReverseGeocodeAsync_BuildsTheExpectedQuery()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"house_number":"12","road":"Rue Saint-Paul","postcode":"H2Y 1G6"}}"""
        );

        await Create(handler)
            .ReverseGeocodeAsync(-73.5673, 45.5017, TestContext.Current.CancellationToken);

        string url = handler.RequestedUrls[0];
        url.Should().StartWith("https://nominatim.openstreetmap.org/reverse");
        url.Should().Contain("format=jsonv2");
        url.Should().Contain("lat=45.5017");
        url.Should().Contain("lon=-73.5673");
        url.Should().Contain("zoom=18");
        url.Should().Contain("addressdetails=1");
    }

    [Fact]
    public async Task ReverseGeocodeAsync_SendsTheUserAgentNominatimRequires()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue Saint-Paul"}}"""
        );

        await Create(handler)
            .ReverseGeocodeAsync(-73.5673, 45.5017, TestContext.Current.CancellationToken);

        handler.Requests[0].Headers.UserAgent.ToString().Should().Be(HttpClientNames.UserAgent);
    }

    [Theory]
    [InlineData(
        """{"address":{"house_number":"12","road":"Rue Saint-Paul"}}""",
        "12 Rue Saint-Paul"
    )]
    [InlineData("""{"address":{"road":"Rue Saint-Paul"}}""", "Rue Saint-Paul")]
    [InlineData("""{"address":{"house_number":"12"}}""", "12")]
    public async Task ReverseGeocodeAsync_ComposesAddressLine1(string json, string expected)
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(json);

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.AddressLine1.Should().Be(expected);
    }

    [Fact]
    public async Task ReverseGeocodeAsync_ReadsThePostcode()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue Saint-Paul","postcode":"H2Y 1G6"}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.PostalCode.Should().Be("H2Y 1G6");
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WithNoPostcode_YieldsAnEmptyOne()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue Saint-Paul"}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.PostalCode.Should().BeEmpty();
    }

    [Theory]
    [InlineData("""{"error":"Unable to geocode"}""")]
    [InlineData("""{"place_id":1}""")]
    [InlineData("""{"address":{"country":"Canada"}}""")]
    [InlineData("""{"address":[]}""")]
    public async Task ReverseGeocodeAsync_WithNoUsableAddress_ReturnsNull(string json)
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(json);

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WhenTheRequestFails_ReturnsNullWithoutThrowing()
    {
        StubHttpMessageHandler handler = new(_ =>
            throw new HttpRequestException("nominatim is unreachable")
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Theory]
    [InlineData("""{"address":{"road":"   "}}""")]
    [InlineData("""{"address":{"house_number":" ","road":"\t"}}""")]
    public async Task ReverseGeocodeAsync_WithOnlyWhitespaceStreetParts_ReturnsNull(string json)
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(json);

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ReverseGeocodeAsync_TrimsAddressParts()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"house_number":" 12 ","road":" Rue Saint-Paul ","postcode":" H2Y 1G6 "}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.AddressLine1.Should().Be("12 Rue Saint-Paul");
        result.PostalCode.Should().Be("H2Y 1G6");
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WithSeveralPostcodes_KeepsTheFirst()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue de Rivoli","postcode":"75001;75002;75003;75004"}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.PostalCode.Should().Be("75001");
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WithAPostcodeLongerThanTheColumn_YieldsAnEmptyOne()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue Saint-Paul","postcode":"123456789012345678901"}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result!.AddressLine1.Should().Be("Rue Saint-Paul");
        result.PostalCode.Should().BeEmpty();
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WithALoneSurrogateEscape_ReturnsNullWithoutThrowing()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"\uD800"}}"""
        );

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WithInvalidUtf8InAString_ReturnsNullWithoutThrowing()
    {
        byte[] body =
        [
            .. Encoding.ASCII.GetBytes("""{"address":{"road":"Stra"""),
            0xDF,
            .. Encoding.ASCII.GetBytes("e\"}}"),
        ];
        StubHttpMessageHandler handler = new(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(body),
        });

        AddressLookupResult? result = await Create(handler)
            .ReverseGeocodeAsync(0, 0, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ReverseGeocodeAsync_WhenTheRequestFails_LogsTheException()
    {
        HttpRequestException failure = new("nominatim is unreachable");
        StubHttpMessageHandler handler = new(_ => throw failure);
        CapturingLogger logger = new();

        await new NominatimAddressService(handler.AsFactory(), logger).ReverseGeocodeAsync(
            0,
            0,
            TestContext.Current.CancellationToken
        );

        logger.Exceptions.Should().ContainSingle().Which.Should().BeSameAs(failure);
    }

    [Fact]
    public async Task ReverseGeocodeAsync_FormatsCoordinatesInvariantly()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue"}}"""
        );

        Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

        await Create(handler)
            .ReverseGeocodeAsync(-73.5673, 45.5017, TestContext.Current.CancellationToken);

        handler.RequestedUrls[0].Should().Contain("lat=45.5017").And.NotContain("45,5017");
    }

    private sealed class CapturingLogger : ILogger<NominatimAddressService>
    {
        public List<Exception> Exceptions { get; } = [];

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
            if (exception is not null)
                Exceptions.Add(exception);
        }
    }
}
