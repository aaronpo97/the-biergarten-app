using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;

namespace Biergarten.Api.Features.Tests.Common;

public class SqlWriteErrorsTests
{
    [Theory]
    [InlineData(SqlWriteErrors.Unauthorized, typeof(UnauthorizedException))]
    [InlineData(SqlWriteErrors.Forbidden, typeof(ForbiddenException))]
    [InlineData(SqlWriteErrors.NotFound, typeof(NotFoundException))]
    [InlineData(SqlWriteErrors.Conflict, typeof(ConflictException))]
    public void ToDomainException_KnownNumber_ReturnsMappedTypeWithMessage(
        int number,
        Type expectedType
    )
    {
        Exception? result = SqlWriteErrors.ToDomainException(number, "Beer not found.");

        result.Should().BeOfType(expectedType);
        result!.Message.Should().Be("Beer not found.");
    }

    [Theory]
    [InlineData(547)]
    [InlineData(2627)]
    [InlineData(50000)]
    public void ToDomainException_OtherNumber_ReturnsNull(int number)
    {
        SqlWriteErrors.ToDomainException(number, "Any message.").Should().BeNull();
    }
}
