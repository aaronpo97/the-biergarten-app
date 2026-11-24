namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     A <see cref="DelegatingHandler" /> that holds each request until <paramref name="throttle" />
///     releases it, for use against rate-limited third-party APIs (Nominatim, Wikipedia).
/// </summary>
public sealed class RateLimitingHandler(RequestThrottle throttle) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        await throttle.WaitAsync(cancellationToken);
        return await base.SendAsync(request, cancellationToken);
    }
}
