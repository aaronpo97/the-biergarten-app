namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>Holds each request until <paramref name="throttle" /> releases it.</summary>
/// <remarks>Use this handler for APIs with a rate limit, such as Nominatim and Wikipedia.</remarks>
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
