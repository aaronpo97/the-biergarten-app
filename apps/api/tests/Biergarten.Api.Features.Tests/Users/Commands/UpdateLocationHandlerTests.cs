using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;
using Biergarten.Api.Features.Users.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Commands;

public class UpdateLocationHandlerTests
{
    private readonly UpdateLocationHandler _handler;
    private readonly Mock<IUserProfileRepository> _profileRepoMock = new();

    public UpdateLocationHandlerTests()
    {
        _handler = new UpdateLocationHandler(_profileRepoMock.Object);
    }

    [Fact]
    public async Task Handle_StoresTheCity_AgainstTheCallersProfile()
    {
        Guid userAccountId = Guid.NewGuid();
        Guid cityId = Guid.NewGuid();

        await _handler.Handle(
            new UpdateLocationCommand(userAccountId, cityId),
            CancellationToken.None
        );

        _profileRepoMock.Verify(
            r => r.UpdateLocationAsync(userAccountId, cityId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    /// <summary>
    ///    A <c>null</c> city is how a user takes their location back off their profile.
    /// </summary>
    [Fact]
    public async Task Handle_PassesThroughANullCity_ToClearTheLocation()
    {
        Guid userAccountId = Guid.NewGuid();

        await _handler.Handle(
            new UpdateLocationCommand(userAccountId, null),
            CancellationToken.None
        );

        _profileRepoMock.Verify(
            r => r.UpdateLocationAsync(userAccountId, null, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_Throws_WhenTheProfileOrCityIsUnknown()
    {
        Guid userAccountId = Guid.NewGuid();
        Guid cityId = Guid.NewGuid();
        _profileRepoMock
            .Setup(r => r.UpdateLocationAsync(userAccountId, cityId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException($"No city found with ID {cityId}"));

        Func<Task> act = async () =>
            await _handler.Handle(
                new UpdateLocationCommand(userAccountId, cityId),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
