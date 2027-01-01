using System.Net;
using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Time.Testing;

namespace Biergarten.Pipeline.Tests.Infrastructure.Enrichment;

public class RateLimitingHandlerTests
{
    [Fact]
    public async Task SendAsync_LetsTheFirstRequestThroughImmediately()
    {
        FakeTimeProvider time = new();
        CountingHandler inner = new();
        RateLimitingHandler handler = new(new RequestThrottle(TimeSpan.FromSeconds(1), time))
        {
            InnerHandler = inner,
        };
        using HttpClient client = new(handler);

        await client.GetAsync("https://example.test/", TestContext.Current.CancellationToken);

        inner.Calls.Should().Be(1);
    }

    [Fact]
    public async Task SendAsync_DelaysASecondRequestUntilTheIntervalHasPassed()
    {
        FakeTimeProvider time = new();
        CountingHandler inner = new();
        RateLimitingHandler handler = new(new RequestThrottle(TimeSpan.FromSeconds(1), time))
        {
            InnerHandler = inner,
        };
        using HttpClient client = new(handler);

        await client.GetAsync("https://example.test/one", TestContext.Current.CancellationToken);

        Task<HttpResponseMessage> second = client.GetAsync(
            "https://example.test/two",
            TestContext.Current.CancellationToken
        );

        second.IsCompleted.Should().BeFalse();
        inner.Calls.Should().Be(1);

        time.Advance(TimeSpan.FromSeconds(1));
        await second;

        inner.Calls.Should().Be(2);
    }

    [Fact]
    public async Task SendAsync_DoesNotDelayWhenTheIntervalAlreadyElapsed()
    {
        FakeTimeProvider time = new();
        CountingHandler inner = new();
        RateLimitingHandler handler = new(new RequestThrottle(TimeSpan.FromSeconds(1), time))
        {
            InnerHandler = inner,
        };
        using HttpClient client = new(handler);

        await client.GetAsync("https://example.test/one", TestContext.Current.CancellationToken);
        time.Advance(TimeSpan.FromSeconds(5));

        await client.GetAsync("https://example.test/two", TestContext.Current.CancellationToken);

        inner.Calls.Should().Be(2);
    }

    [Fact]
    public async Task SendAsync_SpacesRequestsAcrossHandlersSharingAThrottle()
    {
        // IHttpClientFactory creates a new handler when it replaces the old one. The shared
        // throttle must also hold the first request through the new handler.
        FakeTimeProvider time = new();
        RequestThrottle throttle = new(TimeSpan.FromSeconds(1), time);
        CountingHandler firstInner = new();
        CountingHandler secondInner = new();
        using HttpClient first = new(
            new RateLimitingHandler(throttle) { InnerHandler = firstInner }
        );
        using HttpClient second = new(
            new RateLimitingHandler(throttle) { InnerHandler = secondInner }
        );

        await first.GetAsync("https://example.test/one", TestContext.Current.CancellationToken);

        Task<HttpResponseMessage> pending = second.GetAsync(
            "https://example.test/two",
            TestContext.Current.CancellationToken
        );

        pending.IsCompleted.Should().BeFalse();
        secondInner.Calls.Should().Be(0);

        time.Advance(TimeSpan.FromSeconds(1));
        await pending;

        secondInner.Calls.Should().Be(1);
    }

    private sealed class CountingHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
