using AwesomeAssertions;
using Biergarten.Api.Features.Breweries.Repository;

namespace Biergarten.Api.Features.Tests.Breweries.Repository;

public class FeaturedDatesTypeHandlerTests
{
    private readonly FeaturedDatesTypeHandler _handler = new();

    [Fact]
    public void Parse_KeepsTheOrderOfTheList() =>
        _handler
            .Parse("2026-12-27,2026-11-02")
            .Should()
            .Equal(new DateOnly(2026, 12, 27), new DateOnly(2026, 11, 2));

    [Fact]
    public void Parse_ThrowsForAnInvalidDate()
    {
        Action act = () => _handler.Parse("27/12/2026");

        act.Should().Throw<FormatException>();
    }
}
