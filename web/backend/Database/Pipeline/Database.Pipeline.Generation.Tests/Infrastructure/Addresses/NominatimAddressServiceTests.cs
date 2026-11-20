using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Addresses;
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

        handler
            .Requests[0]
            .Headers.UserAgent.ToString()
            .Should()
            .Be(global::Biergarten.Pipeline.Infrastructure.Enrichment.HttpClientNames.UserAgent);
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

    [Fact]
    public async Task ReverseGeocodeAsync_FormatsCoordinatesInvariantly()
    {
        StubHttpMessageHandler handler = StubHttpMessageHandler.ReturningJson(
            """{"address":{"road":"Rue"}}"""
        );

        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-DE");

        await Create(handler)
            .ReverseGeocodeAsync(-73.5673, 45.5017, TestContext.Current.CancellationToken);

        handler.RequestedUrls[0].Should().Contain("lat=45.5017").And.NotContain("45,5017");
    }
}
