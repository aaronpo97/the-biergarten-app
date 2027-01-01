using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Biergarten.Api.Features.Common.Behaviors;

public abstract class JsonLogger
{
    private static readonly string[] SensitiveFieldNames = ["password", "token"];

    protected static readonly JsonSerializerOptions SerializerOptions = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { RedactSensitiveProperties },
        },
    };

    private static void RedactSensitiveProperties(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
            return;

        foreach (JsonPropertyInfo property in typeInfo.Properties)
        {
            if (property.PropertyType != typeof(string))
                continue;

            if (
                SensitiveFieldNames.Any(name =>
                    property.Name.Contains(name, StringComparison.OrdinalIgnoreCase)
                )
            )
                property.Get = static _ => "***REDACTED***";
        }
    }
}

/// <summary>
///     Logs each unhandled exception with the type and payload of the request, then rethrows it
///     unchanged.
/// </summary>
/// <remarks>
///     <c>GlobalExceptionFilter</c> maps the exception to a status code. The log does not contain
///     passwords or tokens. <see cref="ValidationException" /> is an expected condition, because
///     <see cref="ValidationBehavior{TRequest,TResponse}" /> reports it as a request error. This
///     behavior does not log it.
/// </remarks>
public partial class UnhandledExceptionLoggingBehavior<TRequest, TResponse>
    : JsonLogger,
        IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<UnhandledExceptionLoggingBehavior<TRequest, TResponse>> _logger;

    public UnhandledExceptionLoggingBehavior(
        ILogger<UnhandledExceptionLoggingBehavior<TRequest, TResponse>> logger
    )
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (ValidationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            if (_logger.IsEnabled(LogLevel.Error))
                LogUnhandledException(ex, typeof(TRequest).Name, Serialize(request));

            throw;
        }
    }

    private static string Serialize(TRequest request)
    {
        try
        {
            return JsonSerializer.Serialize(request, SerializerOptions);
        }
        catch (Exception)
        {
            return "<unable to serialize request payload>";
        }
    }

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Unhandled exception while processing {RequestName}: {RequestPayload}"
    )]
    private partial void LogUnhandledException(
        Exception ex,
        string requestName,
        string requestPayload
    );
}
