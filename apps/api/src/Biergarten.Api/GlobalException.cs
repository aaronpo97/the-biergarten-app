using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using ValidationException = FluentValidation.ValidationException;

namespace Biergarten.Api;

/// <summary>
///     MVC exception filter that converts unhandled exceptions raised by controller actions
///     into consistent JSON error responses with appropriate HTTP status codes.
/// </summary>
public class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger) : IExceptionFilter
{
    /// <summary>
    ///     Maps an exception type to the HTTP status code its message should be reported under.
    /// </summary>
    private static readonly Dictionary<Type, int> StatusCodesByExceptionType = new()
    {
        [typeof(ConflictException)] = 409,
        [typeof(NotFoundException)] = 404,
        [typeof(UnauthorizedException)] = 401,
        [typeof(ForbiddenException)] = 403,
        [typeof(Biergarten.Api.Domain.Exceptions.ValidationException)] = 400,
    };

    /// <summary>
    ///     Logs the exception and sets <see cref="ExceptionContext.Result" /> to an appropriate
    ///     error response.
    /// </summary>
    /// <remarks>
    ///     Maps <see cref="ValidationException" /> to 400, <see cref="SqlException" /> to 503,
    ///     every type in <see cref="StatusCodesByExceptionType" /> to its mapped status, and
    ///     anything else to 500.
    /// </remarks>
    public void OnException(ExceptionContext context)
    {
        logger.LogError(context.Exception, "Unhandled exception occurred");

        context.Result = context.Exception switch
        {
            ValidationException fluentValidationException => new BadRequestObjectResult(
                new
                {
                    message = "Validation failed",
                    errors = fluentValidationException
                        .Errors.GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()),
                }
            ),

            SqlException => new ObjectResult(
                new ResponseBody { Message = "A database error occurred." }
            )
            {
                StatusCode = 503,
            },

            _ when StatusCodesByExceptionType.TryGetValue(
                    context.Exception.GetType(),
                    out int statusCode
                ) => new ObjectResult(new ResponseBody { Message = context.Exception.Message })
            {
                StatusCode = statusCode,
            },

            _ => new ObjectResult(new ResponseBody { Message = "An unexpected error occurred" })
            {
                StatusCode = 500,
            },
        };

        context.ExceptionHandled = true;
    }
}
