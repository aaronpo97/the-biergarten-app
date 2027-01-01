using Amazon.S3;
using Amazon.S3.Model;
using Biergarten.Configuration;
using Microsoft.Extensions.Configuration;

namespace Biergarten.Storage;

/// <summary>
///     Stores files in an S3-compatible object store, for example SeaweedFS or AWS S3.
/// </summary>
public class S3FileStorageProvider : IFileStorageProvider, IDisposable
{
    private readonly string _bucket;
    private readonly IAmazonS3 _client;
    private readonly IAmazonS3 _presignClient;
    private readonly Protocol _presignProtocol;
    private readonly S3RetryPolicy _retryPolicy = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="S3FileStorageProvider" /> class from the
    ///     <c>SEAWEEDFS_*</c> settings.
    /// </summary>
    /// <remarks>Only <c>SEAWEEDFS_PUBLIC_URL</c> is optional.</remarks>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when a required setting is absent.
    /// </exception>
    public S3FileStorageProvider(IConfiguration configuration)
    {
        string serviceUrl = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.SeaweedFsServiceUrl
        );
        string accessKeyId = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.SeaweedFsAccessKeyId
        );
        string secretAccessKey = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.SeaweedFsSecretAccessKey
        );

        _bucket = ConfigurationHelpers.GetKeyOrThrow(
            configuration,
            ConfigurationKeys.SeaweedFsBucket
        );

        AmazonS3Config config = new() { ServiceURL = serviceUrl, ForcePathStyle = true };

        _client = new AmazonS3Client(accessKeyId, secretAccessKey, config);

        // The signature of a URL includes the host. A browser cannot reach the internal endpoint,
        // so the provider signs download URLs for the public endpoint.
        string? configuredPublicUrl = configuration[ConfigurationKeys.SeaweedFsPublicUrl];
        string publicUrl = string.IsNullOrWhiteSpace(configuredPublicUrl)
            ? serviceUrl
            : configuredPublicUrl;

        _presignClient =
            publicUrl == serviceUrl
                ? _client
                : new AmazonS3Client(
                    accessKeyId,
                    secretAccessKey,
                    new AmazonS3Config { ServiceURL = publicUrl, ForcePathStyle = true }
                );

        // GetPreSignedUrlRequest.Protocol is HTTPS by default and ignores the scheme of ServiceURL.
        // Thus, the scheme must come from the endpoint of the signature.
        _presignProtocol =
            Uri.TryCreate(publicUrl, UriKind.Absolute, out Uri? publicUri)
            && publicUri.Scheme == Uri.UriSchemeHttp
                ? Protocol.HTTP
                : Protocol.HTTPS;
    }

    /// <summary>Initializes a new instance with an S3 client from a test.</summary>
    internal S3FileStorageProvider(IAmazonS3 client, string bucket)
    {
        _client = client;
        _presignClient = client;
        _bucket = bucket;
        _presignProtocol = Protocol.HTTPS;
    }

    /// <inheritdoc/>
    public async Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    )
    {
        // The SDK closes InputStream after each attempt, also after a failed one, because
        // PutObjectRequest.AutoCloseStream is true by default. The buffer gives each attempt its
        // own stream.
        await using MemoryStream buffer = new();
        await content.CopyToAsync(buffer, cancellationToken);
        byte[] bufferedContent = buffer.GetBuffer();
        int bufferedLength = (int)buffer.Length;

        await _retryPolicy.ExecuteAsync(
            () =>
            {
                PutObjectRequest request = new()
                {
                    BucketName = _bucket,
                    Key = key,
                    InputStream = new MemoryStream(bufferedContent, 0, bufferedLength),
                    ContentType = contentType,
                };
                return _client.PutObjectAsync(request, cancellationToken);
            },
            $"Uploading '{key}' to bucket '{_bucket}'",
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        DeleteObjectRequest request = new() { BucketName = _bucket, Key = key };

        await _client.DeleteObjectAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public string GetPresignedUrl(string key, TimeSpan expiresIn)
    {
        GetPreSignedUrlRequest request = new()
        {
            BucketName = _bucket,
            Key = key,
            Expires = DateTime.UtcNow.Add(expiresIn),
            Protocol = _presignProtocol,
        };

        return _presignClient.GetPreSignedURL(request);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!ReferenceEquals(_presignClient, _client))
            _presignClient.Dispose();

        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}
