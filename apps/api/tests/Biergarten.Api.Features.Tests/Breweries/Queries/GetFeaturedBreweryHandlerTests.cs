using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetFeaturedBrewery;
using Biergarten.Api.Features.Breweries.Repository;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Queries;

public class GetFeaturedBreweryHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 20, 15, 30, 0, TimeSpan.Zero);

    private readonly Mock<IFeaturedBreweryRepository> _repoMock = new();
    private readonly GetFeaturedBreweryHandler _handler;

    public GetFeaturedBreweryHandlerTests()
    {
        _handler = new GetFeaturedBreweryHandler(_repoMock.Object, new FakeTimeProvider(Now));
    }

    [Fact]
    public async Task Handle_ReturnsBrewery_FromRepository()
    {
        BreweryPost brewery = new() { BreweryPostId = Guid.NewGuid(), BreweryName = "Featured" };
        _repoMock
            .Setup(r =>
                r.GetFeaturedAsync(It.IsAny<DateTime>(), null, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetFeaturedBreweryQuery(),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result.BreweryPostId.Should().Be(brewery.BreweryPostId);
    }

    [Fact]
    public async Task Handle_PassesCurrentUtcInstant_ToRepository()
    {
        await _handler.Handle(new GetFeaturedBreweryQuery(), CancellationToken.None);

        _repoMock.Verify(r =>
            r.GetFeaturedAsync(
                It.Is<DateTime>(d => d == Now.UtcDateTime && d.Kind == DateTimeKind.Utc),
                null,
                It.IsAny<CancellationToken>()
            )
        );
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenNoBreweryPostsExist()
    {
        _repoMock
            .Setup(r =>
                r.GetFeaturedAsync(It.IsAny<DateTime>(), null, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((BreweryPost?)null);

        BreweryDto? result = await _handler.Handle(
            new GetFeaturedBreweryQuery(),
            CancellationToken.None
        );

        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_WithRequestingUserId_IncludesYourRating()
    {
        Guid userId = Guid.NewGuid();
        BreweryPost brewery = new()
        {
            BreweryPostId = Guid.NewGuid(),
            BreweryName = "Featured",
            YourRating = 4,
        };
        _repoMock
            .Setup(r =>
                r.GetFeaturedAsync(It.IsAny<DateTime>(), userId, It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetFeaturedBreweryQuery(userId),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result.YourRating.Should().Be(4);
    }

    [Fact]
    public async Task Handle_PropagatesRepositoryFailure()
    {
        _repoMock
            .Setup(r =>
                r.GetFeaturedAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(new InvalidOperationException("read failed"));

        Func<Task> act = () =>
            _handler.Handle(new GetFeaturedBreweryQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("read failed");
    }
}
