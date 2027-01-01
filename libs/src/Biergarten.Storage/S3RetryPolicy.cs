using System.Net;
using Amazon.S3;

namespace Biergarten.Storage;

/// <summary>
///     Tries an S3 operation again after a temporary error, with a delay that doubles each time.
/// </summary>
/// <remarks>
///     Permanent errors, for example "access denied" and "not found", go to the caller immediately.
/// </remarks>
public class S3RetryPolicy
{
    private readonly TimeSpan _initialDelay;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;
    private readonly int _maxAttempts;

    /// <param name="maxAttempts">
    ///     The maximum number of attempts. The first attempt is included.
    /// </param>
    /// <param name="initialDelay">
    ///     The delay before the second attempt. Each subsequent delay is two times the previous
    ///     one.
    /// </param>
    /// <param name="delay">
    ///     The function that waits between attempts. The default is
    ///     <see cref="Task.Delay(TimeSpan, CancellationToken)" />. Tests can replace it to run
    ///     without a delay.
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
    ///     Runs an operation, and tries it again after a temporary
    ///     <see cref="AmazonS3Exception" />.
    /// </summary>
    /// <param name="operationDescription">The name of the operation for the error message.</param>
    /// <param name="cancellationToken">
    ///     Cancels the operation and the delay between attempts.
    /// </param>
    /// <exception cref="S3OperationFailedException">
    ///     Thrown when all attempts fail with a temporary error.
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
    ///     Returns <see langword="true" /> for a temporary error, and <see langword="false" /> for
    ///     a client or configuration error.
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
