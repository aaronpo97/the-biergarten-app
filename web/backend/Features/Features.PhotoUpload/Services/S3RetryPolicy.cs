using System.Net;
using Amazon.S3;

namespace Features.PhotoUpload.Services;

/// <summary>
///     Retries an S3 operation with exponential backoff on transient errors (e.g. a momentary
///     internal error from an ephemeral SeaweedFS instance), so a single blip doesn't fail the
///     whole operation. Permanent errors (access denied, not found, etc.) propagate immediately.
/// </summary>
public class S3RetryPolicy
{
    private readonly TimeSpan _initialDelay;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;
    private readonly int _maxAttempts;

    /// <param name="maxAttempts">
    ///     The total number of attempts, including the first, before giving up.
    /// </param>
    /// <param name="initialDelay">
    ///     The delay before the second attempt. Each subsequent retry doubles the previous delay.
    /// </param>
    /// <param name="delay">
    ///     The delegate used to wait between attempts. Defaults to
    ///     <see cref="Task.Delay(TimeSpan, CancellationToken)" />; overridable so tests can
    ///     exercise the retry/backoff behavior without waiting in real time.
    /// </param>
    public S3RetryPolicy(
        int maxAttempts = 4,
        TimeSpan? initialDelay = null,
        Func<TimeSpan, CancellationToken, Task>? delay = null
    )
    {
        if (maxAttempts < 1)
            throw new ArgumentOutOfRangeException(
                nameof(maxAttempts),
                maxAttempts,
                "At least one attempt is required."
            );

        _maxAttempts = maxAttempts;
        _initialDelay = initialDelay ?? TimeSpan.FromMilliseconds(250);
        _delay = delay ?? Task.Delay;
    }

    /// <summary>
    ///     Runs <paramref name="operation" />, retrying with exponential backoff on transient
    ///     <see cref="AmazonS3Exception" /> failures.
    /// </summary>
    /// <param name="operation">The S3 operation to run.</param>
    /// <param name="operationDescription">
    ///     A human-readable description of the operation, used in the error message raised once the
    ///     retry budget is exhausted.
    /// </param>
    /// <param name="cancellationToken">
    ///     A token to cancel the operation and any pending backoff delay.
    /// </param>
    /// <exception cref="S3OperationFailedException">
    ///     Thrown when every attempt fails with a transient error.
    /// </exception>
    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> operation,
        string operationDescription,
        CancellationToken cancellationToken = default
    )
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (AmazonS3Exception ex) when (IsTransient(ex))
            {
                if (attempt >= _maxAttempts)
                    throw new S3OperationFailedException(
                        $"{operationDescription} failed after {_maxAttempts} attempt(s) against "
                            + $"the S3-compatible endpoint, last error: \"{ex.Message}\" "
                            + "(error code: "
                            + $"{ex.ErrorCode}). The endpoint may be down or persistently failing; "
                            + "check its health and connectivity before retrying.",
                        ex
                    );

                TimeSpan backoff = TimeSpan.FromMilliseconds(
                    _initialDelay.TotalMilliseconds * Math.Pow(2, attempt - 1)
                );
                await _delay(backoff, cancellationToken);
            }
        }
    }

    /// <summary>
    ///     Determines whether an <see cref="AmazonS3Exception" /> represents a transient failure
    ///     worth retrying, rather than a persistent client or configuration error.
    /// </summary>
    internal static bool IsTransient(AmazonS3Exception ex) =>
        ex.StatusCode
            is HttpStatusCode.InternalServerError
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout
                or HttpStatusCode.RequestTimeout
        || ex.ErrorCode
            is "InternalError"
                or "SlowDown"
                or "RequestTimeout"
                or "ServiceUnavailable";
}
