using System.Diagnostics.CodeAnalysis;
using Biergarten.Api.Domain.Exceptions;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Common;

/// <summary>
///     Maps the error numbers that single-batch writes raise with <c>THROW</c> to
///     <see cref="Biergarten.Api.Domain.Exceptions" /> types.
/// </summary>
/// <remarks>
///     A write batch tries the write first. If the write changes no rows, the batch finds the
///     reason and raises one of these numbers, so the success path and the failure path each take
///     one round trip. See <c>docs/web/database.md</c>, section "Writes".
/// </remarks>
public static class SqlWriteErrors
{
    /// <summary>The batch rejected the caller's credentials. Maps to 401.</summary>
    public const int Unauthorized = 50401;

    /// <summary>The caller does not own the row. Maps to 403.</summary>
    public const int Forbidden = 50403;

    /// <summary>The row, or a row that it references, does not exist. Maps to 404.</summary>
    public const int NotFound = 50404;

    /// <summary>The row version is stale, or the row state blocks the write. Maps to 409.</summary>
    public const int Conflict = 50409;

    /// <summary>
    ///     Converts a <see cref="SqlException" /> that a write batch raised with <c>THROW</c> to
    ///     its domain exception.
    /// </summary>
    /// <returns>
    ///     <see langword="true" /> if the error number is one of the constants on this class;
    ///     <see langword="false" /> for every other database error, which the caller lets propagate.
    /// </returns>
    public static bool TryTranslate(
        SqlException exception,
        [NotNullWhen(true)] out Exception? domainException
    )
    {
        domainException = ToDomainException(exception.Number, exception.Errors[0].Message);
        return domainException is not null;
    }

    /// <summary>
    ///     Converts a <c>THROW</c> error number and message to its domain exception.
    /// </summary>
    /// <returns>The domain exception, or <see langword="null" /> for any other number.</returns>
    public static Exception? ToDomainException(int number, string message) =>
        number switch
        {
            Unauthorized => new UnauthorizedException(message),
            Forbidden => new ForbiddenException(message),
            NotFound => new NotFoundException(message),
            Conflict => new ConflictException(message),
            _ => null,
        };
}
