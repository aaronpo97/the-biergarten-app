using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Orchestration;

namespace Biergarten.Pipeline.Tests.Orchestration;

public class RoundRobinBreweryOwnerStrategyTests
{
    private static readonly City Montreal = new(
        "Montréal",
        "Quebec",
        "CA-QC",
        "Canada",
        "CA",
        -73.5673,
        45.5017,
        ["fr"],
        PostalCodeSpec.Empty,
        [TestSources.Article()],
        [TestSources.GeoNames]
    );

    private readonly RoundRobinBreweryOwnerStrategy _strategy = new();

    private static UserRecord User(string username) =>
        new(
            Montreal,
            new SampledName("Marie", "Tremblay", "F"),
            new GeneratedUser(username, "I drink saisons.", 0.5),
            $"{username}@example.test",
            new DateOnly(1991, 4, 17),
            new GenerationMetadata(Guid.NewGuid(), "mock", "v1"),
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"avatars/{username}",
            "hash"
        );

    [Fact]
    public void SelectOwner_UsesEachUserInOrderAndThenStartsAgain()
    {
        UserRecord[] users = [User("first"), User("second"), User("third")];

        IEnumerable<UserRecord> owners = Enumerable
            .Range(0, 5)
            .Select(index => _strategy.SelectOwner(users, index));

        owners.Should().Equal(users[0], users[1], users[2], users[0], users[1]);
    }

    [Fact]
    public void SelectOwner_WithNoUsers_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            _strategy.SelectOwner([], 0)
        );

        exception.ParamName.Should().Be("users");
    }

    [Fact]
    public void SelectOwner_WithANegativeIndex_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _strategy.SelectOwner([User("first")], -1)
        );
}
