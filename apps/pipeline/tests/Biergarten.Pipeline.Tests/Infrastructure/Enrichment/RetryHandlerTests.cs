using System.Net;
using System.Net.Http.Headers;
using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Microsoft.Extensions.Time.Testing;

namespace Biergarten.Pipeline.Tests.Infrastructure.Enrichment;

public class RetryHandlerTests
{
    [Fact]
    public async Task SendAsync_RetriesAfterTheRetryAfterDelayOn429()
    {
        FakeTimeProvider time = new();
        SequenceHandler inner = new(
            TooManyRequests(TimeSpan.FromSeconds(5)),
            new HttpResponseMessage(HttpStatusCode.OK)
        );
        using HttpClient client = new(new RetryHandler(time) { InnerHandler = inner });

        Task<HttpResponseMessage> pending = client.GetAsync(
            "https://example.test/",
            TestContext.Current.CancellationToken
        );

        pending.IsCompleted.Should().BeFalse();
        time.Advance(TimeSpan.FromSeconds(5));
        HttpResponseMessage response = await pending;

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        inner.Calls.Should().Be(2);
    }

    [Fact]
    public async Task SendAsync_ReturnsTheLastResponseOnceRetriesAreExhausted()
    {
        FakeTimeProvider time = new();
        SequenceHandler inner = new(
            TooManyRequests(null),
            TooManyRequests(null),
            TooManyRequests(null)
        );
        using HttpClient client = new(
            new RetryHandler(time, maxRetries: 2) { InnerHandler = inner }
        );

        Task<HttpResponseMessage> pending = client.GetAsync(
            "https://example.test/",
            TestContext.Current.CancellationToken
        );
        while (!pending.IsCompleted)
        {
            time.Advance(TimeSpan.FromSeconds(10));
            await Task.Yield();
        }
        HttpResponseMessage response = await pending;

        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        inner.Calls.Should().Be(3);
    }

    [Fact]
    public async Task SendAsync_DoesNotRetryOtherStatuses()
    {
        SequenceHandler inner = new(new HttpResponseMessage(HttpStatusCode.NotFound));
        using HttpClient client = new(
            new RetryHandler(new FakeTimeProvider()) { InnerHandler = inner }
        );

        HttpResponseMessage response = await client.GetAsync(
            "https://example.test/",
            TestContext.Current.CancellationToken
        );

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        inner.Calls.Should().Be(1);
    }

    private static HttpResponseMessage TooManyRequests(TimeSpan? retryAfter)
    {
        HttpResponseMessage response = new(HttpStatusCode.TooManyRequests);
        if (retryAfter is not null)
            response.Headers.RetryAfter = new RetryConditionHeaderValue(retryAfter.Value);
        return response;
    }

    private sealed class SequenceHandler(params HttpResponseMessage[] responses)
        : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(responses[Calls++]);
    }
}
