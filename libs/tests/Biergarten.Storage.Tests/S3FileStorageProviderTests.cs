using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using AwesomeAssertions;
using Moq;

namespace Biergarten.Storage.Tests;

public class S3FileStorageProviderTests
{
    [Fact]
    public async Task UploadAsync_SucceedsOnRetry_AfterSdkConsumesAndClosesStreamOnFirstAttempt()
    {
        int attempts = 0;
        Mock<IAmazonS3> clientMock = new();
        clientMock
            .Setup(c =>
                c.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>())
            )
            .Returns<PutObjectRequest, CancellationToken>(
                async (request, _) =>
                {
                    attempts++;

                    // The mock reads the full stream and then closes it, as the SDK does when
                    // PutObjectRequest.AutoCloseStream is true. The SDK also closes the stream
                    // after a failed attempt.
                    using MemoryStream read = new();
                    await request.InputStream.CopyToAsync(read);
                    request.InputStream.Close();

                    if (attempts == 1)
                        throw new AmazonS3Exception(
                            "We encountered an internal error, please try again."
                        )
                        {
                            StatusCode = HttpStatusCode.InternalServerError,
                            ErrorCode = "InternalError",
                        };

                    return new PutObjectResponse();
                }
            );

        S3FileStorageProvider provider = new(clientMock.Object, "avatars");
        byte[] content = [1, 2, 3, 4];

        Func<Task> act = () =>
            provider.UploadAsync("avatar.png", new MemoryStream(content), "image/png");

        await act.Should().NotThrowAsync();
        attempts.Should().Be(2);
    }
}
