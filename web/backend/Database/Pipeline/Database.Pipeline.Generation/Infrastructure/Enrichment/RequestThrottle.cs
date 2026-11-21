namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     Spaces calls so at least <paramref name="minimumInterval" /> elapses between the start of
///     one and the next, across every <see cref="RateLimitingHandler" /> that shares it.
/// </summary>
/// <remarks>
///     Register one instance as a singleton. <see cref="IHttpClientFactory" /> rebuilds its
///     handler chains periodically, so spacing state kept on a handler would reset with each
///     rebuild and let the next request through early.
/// </remarks>
public sealed class RequestThrottle(TimeSpan minimumInterval, TimeProvider timeProvider)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private long _lastRequestTicks;

    /// <summary>
    ///     Waits until the interval since the previous call has elapsed, then records this call's
    ///     start.
    /// </summary>
    public async Task WaitAsync(CancellationToken cancellationToken)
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
    }
}
