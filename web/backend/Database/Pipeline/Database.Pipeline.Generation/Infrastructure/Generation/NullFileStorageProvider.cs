using Features.PhotoUpload.Services;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     No-op <see cref="IFileStorageProvider" /> used when <c>--skip-avatar-upload</c> is passed,
///     for environments with no SeaweedFS instance (CI's mocked pipeline run).
///     <see cref="Features.PhotoUpload.Services.S3FileStorageProvider" /> would otherwise throw
///     immediately, since its constructor requires the <c>SEAWEEDFS_*</c> configuration.
/// </summary>
public sealed class NullFileStorageProvider : IFileStorageProvider
{
    public Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    ) => Task.CompletedTask;

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public string GetPresignedUrl(string key, TimeSpan expiresIn) =>
        throw new NotSupportedException(
            $"{nameof(NullFileStorageProvider)} does not support presigned URLs."
        );
}
