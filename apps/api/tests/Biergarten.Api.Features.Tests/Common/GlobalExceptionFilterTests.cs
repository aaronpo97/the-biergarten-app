using AwesomeAssertions;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Api.Features.Tests.Common;

public class GlobalExceptionFilterTests
{
    public static TheoryData<Exception> InternalFailures =>
        [
            new InvariantViolationException("secret detail"),
            new ConfigurationException("secret detail"),
            new EmailDeliveryException("secret detail", new IOException()),
        ];

    [Theory]
    [MemberData(nameof(InternalFailures))]
    public void InternalFailure_Gives500WithoutItsMessage(Exception failure)
    {
        ExceptionContext context = new(
            new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
            []
        )
        {
            Exception = failure,
        };

        new GlobalExceptionFilter(NullLogger<GlobalExceptionFilter>.Instance).OnException(context);

        ObjectResult result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(500);
        result
            .Value.Should()
            .BeOfType<ResponseBody>()
            .Which.Message.Should()
            .Be("An unexpected error occurred");
    }
}
