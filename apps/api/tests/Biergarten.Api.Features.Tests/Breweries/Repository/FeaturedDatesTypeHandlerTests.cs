using System.Data;
using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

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

    [Fact]
    public void SetValue_Throws()
    {
        Action act = () => _handler.SetValue(Mock.Of<IDbDataParameter>(), []);

        act.Should().Throw<InvariantViolationException>();
    }
}
