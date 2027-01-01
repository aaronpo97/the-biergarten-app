using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using Biergarten.Data;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Repository;

/// <summary>Tests the argument checks that run before a connection opens.</summary>
/// <remarks>These tests need no database.</remarks>
public class RepositoryGuardTests
{
    private static readonly DateTime Local = new(2026, 12, 28, 0, 0, 0, DateTimeKind.Local);
    private static readonly DateTime Utc = new(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);

    private readonly FeaturedBreweryRepository _featured = new(Mock.Of<ISqlConnectionFactory>());

    [Fact]
    public async Task GetFeatured_Throws_WhenTheInstantIsNotUtc()
    {
        Func<Task> act = () => _featured.GetFeaturedAsync(Local);

        await act.Should().ThrowAsync<InvariantViolationException>();
    }

    [Fact]
    public async Task FeatureRandom_Throws_WhenTheInstantIsNotUtc()
    {
        Func<Task> act = () => _featured.FeatureRandomAsync(Local, 7);

        await act.Should().ThrowAsync<InvariantViolationException>();
    }

    [Fact]
    public async Task FeatureRandom_Throws_WhenTheCooldownIsNegative()
    {
        Func<Task> act = () => _featured.FeatureRandomAsync(Utc, -1);

        await act.Should().ThrowAsync<InvariantViolationException>();
    }

    [Fact]
    public async Task FeatureManual_Throws_WhenTheDayIsNotUtc()
    {
        Func<Task> act = () => _featured.FeatureManualAsync(Guid.NewGuid(), Local);

        await act.Should().ThrowAsync<InvariantViolationException>();
    }

    [Fact]
    public async Task Create_Throws_WhenTheLocationIsMissing()
    {
        BreweryRepository repository = new(Mock.Of<ISqlConnectionFactory>());

        Func<Task> act = () => repository.CreateAsync(new BreweryPost());

        await act.Should().ThrowAsync<InvariantViolationException>();
    }
}
