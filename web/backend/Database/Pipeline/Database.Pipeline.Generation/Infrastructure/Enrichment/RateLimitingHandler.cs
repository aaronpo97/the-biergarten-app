namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     A <see cref="DelegatingHandler" /> that serializes requests and delays each one so at least
///     <paramref name="minimumInterval" /> elapses since the previous request started, for use
///     against rate-limited third-party APIs (Nominatim, Wikipedia).
/// </summary>
public sealed class RateLimitingHandler(TimeSpan minimumInterval, TimeProvider timeProvider)
    : DelegatingHandler
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private long _lastRequestTicks;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            TimeSpan elapsed = timeProvider.GetElapsedTime(_lastRequestTicks);
            if (_lastRequestTicks != 0 && elapsed < minimumInterval)
                await Task.Delay(minimumInterval - elapsed, timeProvider, cancellationToken);
            _lastRequestTicks = timeProvider.GetTimestamp();
        }
        finally
        {
            _gate.Release();
        }
        return await base.SendAsync(request, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _gate.Dispose();
        base.Dispose(disposing);
    }
}
