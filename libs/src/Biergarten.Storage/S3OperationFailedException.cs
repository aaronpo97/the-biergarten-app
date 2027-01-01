namespace Biergarten.Storage;

/// <summary>
///     The exception that is thrown when the last attempt of <see cref="S3RetryPolicy" /> fails
///     with a temporary error.
/// </summary>
public class S3OperationFailedException(string message, Exception innerException)
    : Exception(message, innerException);
