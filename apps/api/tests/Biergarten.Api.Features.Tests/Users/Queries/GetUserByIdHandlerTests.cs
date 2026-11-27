using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Queries.GetUserById;
using Biergarten.Api.Features.Users.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Queries;

public class GetUserByIdHandlerTests
{
    private readonly GetUserByIdHandler _handler;
    private readonly Mock<IUserListRepository> _repoMock = new();

    public GetUserByIdHandlerTests()
    {
        _handler = new GetUserByIdHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsUser_WhenFound()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            Email = "test@example.com",
            UserCredential = new UserCredential { Hash = "secret-hash" },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        UserAccountDto result = await _handler.Handle(
            new GetUserByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.UserAccountId.Should().Be(user.UserAccountId);
        result.Username.Should().Be("test");
        result.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task Handle_Throws_WhenNotFound()
    {
        Guid id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((UserAccount?)null);

        Func<Task<UserAccountDto>> act = async () =>
            await _handler.Handle(new GetUserByIdQuery(id), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
