namespace Biergarten.Api.Domain.Exceptions;

/// <summary>
///     The exception that is thrown when a resource conflict occurs, for example a duplicate
///     username.
/// </summary>
/// <remarks>The API returns HTTP 409 Conflict.</remarks>
public class ConflictException(string message) : Exception(message);

/// <summary>The exception that is thrown when a requested resource does not exist.</summary>
/// <remarks>The API returns HTTP 404 Not Found.</remarks>
public class NotFoundException(string message) : Exception(message);

/// <summary>The exception that is thrown when authentication fails or is absent.</summary>
/// <remarks>The API returns HTTP 401 Unauthorized.</remarks>
public class UnauthorizedException(string message) : Exception(message);

/// <summary>
///     The exception that is thrown when an authenticated user does not have permission for a
///     resource.
/// </summary>
/// <remarks>The API returns HTTP 403 Forbidden.</remarks>
public class ForbiddenException(string message) : Exception(message);

/// <summary>The exception that is thrown when a request breaks a business rule.</summary>
/// <remarks>
///     The API returns HTTP 400 Bad Request. Field rules use
///     <c>FluentValidation.ValidationException</c> instead.
/// </remarks>
public class ValidationException(string message) : Exception(message);

/// <summary>
///     The exception that is thrown when code or data breaks a rule that the application relies on.
/// </summary>
/// <remarks>The API returns HTTP 500 Internal Server Error with a generic message.</remarks>
public class InvariantViolationException(string message) : Exception(message);

/// <summary>The exception that is thrown at startup when a setting is invalid.</summary>
public class ConfigurationException(string message) : Exception(message);

/// <summary>The exception that is thrown when SMTP cannot deliver an email.</summary>
/// <remarks>The API returns HTTP 500 Internal Server Error with a generic message.</remarks>
public class EmailDeliveryException(string message, Exception innerException)
    : Exception(message, innerException);
