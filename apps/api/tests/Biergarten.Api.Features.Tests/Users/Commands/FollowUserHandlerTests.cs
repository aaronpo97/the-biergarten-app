using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Commands.Follows.FollowUser;
using Biergarten.Api.Features.Users.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Commands;

public class FollowUserHandlerTests
{
    private readonly FollowUserHandler _handler;
    private readonly Mock<IUserFollowRepository> _followRepoMock = new();

    public FollowUserHandlerTests()
    {
        _handler = new FollowUserHandler(_followRepoMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingTarget_RecordsTheFollow()
    {
        Guid followerId = Guid.NewGuid();
        Guid followingId = Guid.NewGuid();
        await _handler.Handle(
            new FollowUserCommand(followerId, followingId),
            CancellationToken.None
        );

        _followRepoMock.Verify(
            r => r.FollowAsync(followerId, followingId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenRepeated_SucceedsEachTime()
    {
        Guid followerId = Guid.NewGuid();
        Guid followingId = Guid.NewGuid();
        await _handler.Handle(
            new FollowUserCommand(followerId, followingId),
            CancellationToken.None
        );
        Func<Task> act = async () =>
            await _handler.Handle(
                new FollowUserCommand(followerId, followingId),
                CancellationToken.None
            );

        await act.Should().NotThrowAsync();
        _followRepoMock.Verify(
            r => r.FollowAsync(followerId, followingId, It.IsAny<CancellationToken>()),
            Times.Exactly(2)
        );
    }

    [Fact]
    public async Task Handle_WhenFollowingSelf_ThrowsValidationException()
    {
        Guid userId = Guid.NewGuid();

        Func<Task> act = async () =>
            await _handler.Handle(new FollowUserCommand(userId, userId), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        _followRepoMock.Verify(
            r => r.FollowAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_WithUnknownTarget_PropagatesNotFoundException()
    {
        _followRepoMock
            .Setup(r =>
                r.FollowAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(new NotFoundException("User not found."));

        Func<Task> act = async () =>
            await _handler.Handle(
                new FollowUserCommand(Guid.NewGuid(), Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
