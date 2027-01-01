namespace Biergarten.Pipeline.Infrastructure.Enrichment;

/// <summary>
///     Keeps a minimum of <paramref name="minimumInterval" /> between the starts of two calls.
/// </summary>
/// <remarks>
///     The limit applies to all <see cref="RateLimitingHandler" /> instances that share this
///     object. Register one instance as a singleton. <see cref="IHttpClientFactory" /> replaces its
///     handlers at intervals. If a handler kept the time of the last call, a new handler would
///     release the next request too early.
/// </remarks>
public sealed class RequestThrottle(TimeSpan minimumInterval, TimeProvider timeProvider)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private long _lastRequestTicks;

    /// <summary>
    ///     Waits until the interval after the previous call is complete, then records the start of
    ///     this call.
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
