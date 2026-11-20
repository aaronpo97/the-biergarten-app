using Features.PhotoUpload.Services;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Discards every upload and delete without touching storage, for pipeline runs where avatar content does not matter.</summary>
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

    /// <exception cref="NotSupportedException">Always thrown; this provider has no backing storage to generate a URL against.</exception>
    /// <inheritdoc />
    public string GetPresignedUrl(string key, TimeSpan expiresIn) =>
        throw new NotSupportedException(
            $"{nameof(NullFileStorageProvider)} does not support presigned URLs."
        );
}
