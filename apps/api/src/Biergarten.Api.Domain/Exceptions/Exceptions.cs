namespace Biergarten.Api.Domain.Exceptions;

/// <summary>
///     Thrown when a resource conflict occurs (e.g. duplicate username, email already
///     in use). Maps to HTTP 409 Conflict.
/// </summary>
public class ConflictException(string message) : Exception(message);

/// <summary>
///     Thrown when a requested resource is not found. Maps to HTTP 404 Not Found.
/// </summary>
public class NotFoundException(string message) : Exception(message);

/// <summary>
///     Thrown when authentication fails or is required. Maps to HTTP 401 Unauthorized.
/// </summary>
public class UnauthorizedException(string message) : Exception(message);

/// <summary>
///     Thrown when an authenticated user lacks permission to access a resource. Maps to
///     HTTP 403 Forbidden.
/// </summary>
public class ForbiddenException(string message) : Exception(message);

/// <summary>
///     Thrown when business rule validation fails (distinct from FluentValidation's
///     <see cref="FluentValidation.ValidationException" />). Maps to HTTP 400 Bad Request.
/// </summary>
public class ValidationException(string message) : Exception(message);

/// <summary>
///     Thrown when code or data breaks a rule that the application relies on. Surfaces as HTTP
///     500 Internal Server Error with a generic message.
/// </summary>
public class InvariantViolationException(string message) : Exception(message);

/// <summary>
///     Thrown at startup when a setting is invalid. Surfaces as HTTP 500 Internal Server Error
///     with a generic message.
/// </summary>
public class ConfigurationException(string message) : Exception(message);

/// <summary>
///     Thrown when an email cannot be delivered through SMTP. Surfaces as HTTP 500 Internal
///     Server Error with a generic message.
/// </summary>
public class EmailDeliveryException(string message, Exception innerException)
    : Exception(message, innerException);
