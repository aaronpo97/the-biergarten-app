using System.Data;
using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Repository;

public class CoordinateDataTypeHandlerTests
{
    [Fact]
    public void SetValue_Throws()
    {
        Action act = () =>
            new CoordinateDataTypeHandler().SetValue(
                Mock.Of<IDbDataParameter>(),
                new CoordinateData(0, 0)
            );

        act.Should().Throw<InvariantViolationException>();
    }
}
