using System.Net;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     A <see cref="DelegatingHandler" /> that retries 429 and 503 responses, waiting for the
///     server's <c>Retry-After</c> value or an exponential backoff when the header is absent.
/// </summary>
/// <remarks>
///     Register it ahead of <see cref="RateLimitingHandler" /> so every retry passes back through
///     the throttle.
/// </remarks>
public sealed class RetryHandler(TimeProvider timeProvider, int maxRetries = 4) : DelegatingHandler
{
    private static readonly TimeSpan BaseDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan MaxDelay = TimeSpan.FromSeconds(60);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        for (int attempt = 0; ; attempt++)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            if (
                response.StatusCode
                    is not (HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable)
                || attempt >= maxRetries
            )
                return response;

            TimeSpan delay = GetDelay(response, attempt);
            response.Dispose();
            await Task.Delay(delay, timeProvider, cancellationToken);
        }
    }

    private TimeSpan GetDelay(HttpResponseMessage response, int attempt)
    {
        TimeSpan? retryAfter = response.Headers.RetryAfter switch
        {
            { Delta: { } delta } => delta,
            { Date: { } date } => date - timeProvider.GetUtcNow(),
            _ => null,
        };
        TimeSpan delay = retryAfter ?? BaseDelay * Math.Pow(2, attempt);
        return delay < TimeSpan.Zero ? TimeSpan.Zero
            : delay > MaxDelay ? MaxDelay
            : delay;
    }
}
