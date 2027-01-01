using System.Net;

namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Sends a request again after a 429 or 503 response.</summary>
/// <remarks>
///     The delay is the <c>Retry-After</c> value of the server. If that header is absent, the delay
///     increases exponentially. Register this handler before <see cref="RateLimitingHandler" />, so
///     that each retry also goes through the throttle.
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
