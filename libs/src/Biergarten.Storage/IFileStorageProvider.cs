namespace Biergarten.Storage;

/// <summary>Stores and gets files in S3-compatible object storage.</summary>
public interface IFileStorageProvider
{
    /// <summary>Uploads a file to the bucket.</summary>
    /// <param name="key">The object key (path) of the file.</param>
    Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    );

    /// <summary>Deletes a file from the bucket.</summary>
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Returns a URL that gives direct access to a file for a limited time.</summary>
    /// <param name="expiresIn">The time for which the URL is valid.</param>
    string GetPresignedUrl(string key, TimeSpan expiresIn);
}
