namespace Features.ImageUploads.Services;

/// <summary>
///     The exception that is thrown when an S3 operation keeps failing with a transient error after
///     the retry budget configured in <see cref="S3RetryPolicy" /> has been exhausted.
/// </summary>
public class S3OperationFailedException(string message, Exception innerException)
    : Exception(message, innerException);
