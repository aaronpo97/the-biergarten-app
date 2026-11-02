using System.Net;
using Amazon.S3;
using AwesomeAssertions;
using Features.PhotoUpload.Services;

namespace Features.PhotoUpload.Tests.Services;

public class S3RetryPolicyTests
{
    private static AmazonS3Exception TransientException() =>
        new("We encountered an internal error, please try again.")
        {
            StatusCode = HttpStatusCode.InternalServerError,
            ErrorCode = "InternalError",
        };

    private static AmazonS3Exception PermanentException() =>
        new("Access Denied") { StatusCode = HttpStatusCode.Forbidden, ErrorCode = "AccessDenied" };

    [Fact]
    public async Task ExecuteAsync_SucceedsWithoutRetrying_WhenOperationSucceedsFirstTry()
    {
        List<TimeSpan> delays = [];
        S3RetryPolicy policy = new(
            delay: (delay, _) =>
            {
                delays.Add(delay);
                return Task.CompletedTask;
            }
        );
        int attempts = 0;

        string result = await policy.ExecuteAsync(
            () =>
            {
                attempts++;
                return Task.FromResult("ok");
            },
            "test operation",
            TestContext.Current.CancellationToken
        );

        result.Should().Be("ok");
        attempts.Should().Be(1);
        delays.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_RetriesWithExponentialBackoff_OnTransientError_ThenSucceeds()
    {
        List<TimeSpan> delays = [];
        S3RetryPolicy policy = new(
            maxAttempts: 4,
            initialDelay: TimeSpan.FromMilliseconds(100),
            delay: (delay, _) =>
            {
                delays.Add(delay);
                return Task.CompletedTask;
            }
        );
        int attempts = 0;

        string result = await policy.ExecuteAsync(
            () =>
            {
                attempts++;
                if (attempts < 3)
                    throw TransientException();
                return Task.FromResult("ok");
            },
            "test operation",
            TestContext.Current.CancellationToken
        );

        result.Should().Be("ok");
        attempts.Should().Be(3);
        delays.Should().Equal(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(200));
    }

    [Fact]
    public async Task ExecuteAsync_ThrowsClearError_WhenRetryBudgetIsExhausted()
    {
        S3RetryPolicy policy = new(
            maxAttempts: 3,
            initialDelay: TimeSpan.FromMilliseconds(1),
            delay: (_, _) => Task.CompletedTask
        );
        int attempts = 0;

        Func<Task> act = () =>
            policy.ExecuteAsync<string>(
                () =>
                {
                    attempts++;
                    throw TransientException();
                },
                "Uploading 'avatar.png' to bucket 'avatars'"
            );

        S3OperationFailedException exception = (
            await act.Should()
                .ThrowAsync<S3OperationFailedException>()
                .Where(ex =>
                    ex.Message.Contains("Uploading 'avatar.png' to bucket 'avatars'")
                    && ex.Message.Contains("3 attempt")
                )
        ).Subject.Single();
        exception.InnerException.Should().BeOfType<AmazonS3Exception>();
        attempts.Should().Be(3);
    }

    [Fact]
    public async Task ExecuteAsync_DoesNotRetry_OnNonTransientError()
    {
        int attempts = 0;
        S3RetryPolicy policy = new(delay: (_, _) => Task.CompletedTask);

        Func<Task> act = () =>
            policy.ExecuteAsync<string>(
                () =>
                {
                    attempts++;
                    throw PermanentException();
                },
                "test operation"
            );

        await act.Should().ThrowAsync<AmazonS3Exception>();
        attempts.Should().Be(1);
    }
}
