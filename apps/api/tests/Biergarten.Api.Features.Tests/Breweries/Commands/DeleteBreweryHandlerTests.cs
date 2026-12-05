using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Commands.DeleteBrewery;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class DeleteBreweryHandlerTests
{
    private readonly DeleteBreweryHandler _handler;
    private readonly Mock<IBreweryRepository> _repoMock = new();

    public DeleteBreweryHandlerTests()
    {
        _handler = new DeleteBreweryHandler(_repoMock.Object);
    }

    private void SetupOwnership(Guid breweryPostId, BreweryPostOwnership? ownership) =>
        _repoMock
            .Setup(r => r.GetOwnershipAsync(breweryPostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ownership);

    private void VerifyNoDelete() =>
        _repoMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
            Times.Never
        );

    [Fact]
    public async Task Handle_DeletesTheRowVersionThatTheCheckRead()
    {
        Guid breweryPostId = Guid.NewGuid();
        Guid requestingUserId = Guid.NewGuid();
        byte[] rowVersion = [1, 2, 3];
        SetupOwnership(breweryPostId, new BreweryPostOwnership(requestingUserId, rowVersion));

        await _handler.Handle(
            new DeleteBreweryCommand(breweryPostId, requestingUserId),
            CancellationToken.None
        );

        _repoMock.Verify(
            r => r.DeleteAsync(breweryPostId, rowVersion, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ThrowsNotFound_WhenTheBreweryDoesNotExist()
    {
        Guid breweryPostId = Guid.NewGuid();
        SetupOwnership(breweryPostId, null);

        Func<Task> act = () =>
            _handler.Handle(
                new DeleteBreweryCommand(breweryPostId, Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
        VerifyNoDelete();
    }

    [Fact]
    public async Task Handle_ThrowsForbidden_WhenTheCallerDidNotCreateTheBrewery()
    {
        Guid breweryPostId = Guid.NewGuid();
        SetupOwnership(breweryPostId, new BreweryPostOwnership(Guid.NewGuid(), [1]));

        Func<Task> act = () =>
            _handler.Handle(
                new DeleteBreweryCommand(breweryPostId, Guid.NewGuid()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<ForbiddenException>();
        VerifyNoDelete();
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Brewery not found."),
            new ConflictException("Brewery was modified by another request."),
            new ConflictException("Delete the beers of this brewery first."),
        ];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        Guid breweryPostId = Guid.NewGuid();
        Guid requestingUserId = Guid.NewGuid();
        SetupOwnership(breweryPostId, new BreweryPostOwnership(requestingUserId, [1]));
        _repoMock
            .Setup(r =>
                r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>())
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new DeleteBreweryCommand(breweryPostId, requestingUserId),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
