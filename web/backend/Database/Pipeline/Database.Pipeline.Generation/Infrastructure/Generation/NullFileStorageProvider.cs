using Features.PhotoUpload.Services;

namespace Biergarten.Pipeline.Infrastructure.Generation;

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
