using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Api.Features.Breweries.Selection;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Selection;

public class SelectionStrategyTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);
    private readonly Mock<IFeaturedBreweryRepository> _repository = new();

    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Random_ReturnsTheFeaturedPost()
    {
        Guid featured = Guid.NewGuid();
        _repository
            .Setup(r => r.FeatureRandomAsync(Now, 3, TestToken))
            .ReturnsAsync(FeaturedBrewerySelectionResult.Featured(featured));

        FeaturedBrewerySelectionResult result = await new RandomSelection(
            _repository.Object,
            new(RandomSelection.Name, 3)
        ).SelectAsync(Now, TestToken);

        result.Should().Be(FeaturedBrewerySelectionResult.Featured(featured));
    }

    [Fact]
    public async Task Random_PropagatesTheRepositoryError()
    {
        _repository
            .Setup(r => r.FeatureRandomAsync(Now, 3, TestToken))
            .ThrowsAsync(new InvalidOperationException("query failed"));

        Func<Task> select = () =>
            new RandomSelection(_repository.Object, new(RandomSelection.Name, 3)).SelectAsync(
                Now,
                TestToken
            );

        await select.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Manual_FeaturesTheSpecifiedPost()
    {
        Guid id = Guid.NewGuid();

        FeaturedBrewerySelectionResult result = await new ManualSelection(
            _repository.Object,
            id
        ).SelectAsync(Now, TestToken);

        result.Should().Be(FeaturedBrewerySelectionResult.Featured(id));
        _repository.Verify(r => r.FeatureManualAsync(id, Now, TestToken), Times.Once);
    }

    [Fact]
    public async Task Manual_PropagatesTheRepositoryError()
    {
        Guid id = Guid.NewGuid();
        _repository
            .Setup(r => r.FeatureManualAsync(id, Now, TestToken))
            .ThrowsAsync(new ConflictException("taken"));

        Func<Task> select = () =>
            new ManualSelection(_repository.Object, id).SelectAsync(Now, TestToken);

        await select.Should().ThrowAsync<ConflictException>();
    }
}
