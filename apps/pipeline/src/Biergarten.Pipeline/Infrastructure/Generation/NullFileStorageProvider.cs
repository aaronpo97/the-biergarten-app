using Biergarten.Storage;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Ignores each upload and delete, for runs that do not need avatar images.</summary>
public sealed class NullFileStorageProvider : IFileStorageProvider
{
    /// <inheritdoc />
    public Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    ) => Task.CompletedTask;

    /// <inheritdoc />
    public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <exception cref="NotSupportedException">
    ///     Thrown on each call, because this provider stores no objects.
    /// </exception>
    /// <inheritdoc />
    public string GetPresignedUrl(string key, TimeSpan expiresIn) =>
        throw new NotSupportedException(
            $"{nameof(NullFileStorageProvider)} does not support presigned URLs."
        );
}
