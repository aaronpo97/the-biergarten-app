using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Commands.CreateBeerComment;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class CreateBeerCommentHandlerTests
{
    private readonly CreateBeerCommentHandler _handler;
    private readonly Mock<IBeerCommentRepository> _commentRepoMock = new();

    public CreateBeerCommentHandlerTests()
    {
        _handler = new CreateBeerCommentHandler(_commentRepoMock.Object);
    }

    [Fact]
    public async Task Handle_StoresTheTrimmedText_AndReturnsTheNewComment()
    {
        Guid beerPostId = Guid.NewGuid();
        BeerComment stored = new()
        {
            CommentId = Guid.NewGuid(),
            Comment = "Crisp.",
            CommentedById = Guid.NewGuid(),
            CommentedByUsername = "taster",
            CreatedAt = DateTime.UtcNow,
        };
        _commentRepoMock
            .Setup(r =>
                r.CreateAsync(
                    beerPostId,
                    stored.CommentedById,
                    "Crisp.",
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(stored);

        BeerCommentDto result = await _handler.Handle(
            new CreateBeerCommentCommand(beerPostId, stored.CommentedById, "  Crisp. \n"),
            CancellationToken.None
        );

        result.Should().BeEquivalentTo(stored);
    }

    public static TheoryData<Exception> RepositoryFailures =>
        [
            new NotFoundException("Beer not found."),
            new NotFoundException("User not found."),
            new InvalidOperationException("Write failed."),
        ];

    [Theory]
    [MemberData(nameof(RepositoryFailures))]
    public async Task Handle_PropagatesTheRepositoryFailure(Exception failure)
    {
        _commentRepoMock
            .Setup(r =>
                r.CreateAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(failure);

        Func<Task> act = () =>
            _handler.Handle(
                new CreateBeerCommentCommand(Guid.NewGuid(), Guid.NewGuid(), "Crisp."),
                CancellationToken.None
            );

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeSameAs(failure);
    }
}
