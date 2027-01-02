using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Orchestration.Derivation;

namespace Biergarten.Pipeline.Tests.Orchestration.Derivation;

public class UserIdentityTests
{
    [Fact]
    public void BuildEmail_WithARepeatedName_CountsFromTwo()
    {
        HashSet<string> usedEmails = [];
        SampledName name = new("Peter", "Abelard", "M");

        string[] emails =
        [
            .. Enumerable.Range(0, 3).Select(_ => UserIdentity.BuildEmail(name, usedEmails)),
        ];

        emails
            .Should()
            .Equal(
                "peter.abelard@thebiergarten.app",
                "peter.abelard_2@thebiergarten.app",
                "peter.abelard_3@thebiergarten.app"
            );
    }

    [Fact]
    public void BuildUsername_WithARepeatedCandidate_CountsFromTwo()
    {
        HashSet<string> usedUsernames = [];

        string[] usernames =
        [
            .. Enumerable
                .Range(0, 3)
                .Select(_ => UserIdentity.BuildUsername("peter_abelard", usedUsernames)),
        ];

        usernames.Should().Equal("peter_abelard", "peter_abelard_2", "peter_abelard_3");
    }
}
