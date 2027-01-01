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
///     reason and raises one of these numbers. Thus, a success and a failure each take one round
///     trip. A write that checks for an existing row before it inserts locks and checks first
///     instead. See <c>docs/web/database.md</c>, section "Writes".
/// </remarks>
public static class SqlWriteErrors
{
    /// <summary>The batch rejected the caller's credentials.</summary>
    /// <remarks>Maps to 401.</remarks>
    public const int Unauthorized = 50401;

    /// <summary>The row, or a row that it references, does not exist.</summary>
    /// <remarks>Maps to 404.</remarks>
    public const int NotFound = 50404;

    /// <summary>The row version is stale, or the row state blocks the write.</summary>
    /// <remarks>Maps to 409.</remarks>
    public const int Conflict = 50409;

    /// <summary>
    ///     Converts a <see cref="SqlException" /> that a write batch raised with <c>THROW</c> to
    ///     its domain exception.
    /// </summary>
    /// <returns>
    ///     <see langword="true" /> if the error number is one of the constants in this class. If
    ///     the value is <see langword="false" />, the caller must rethrow the error.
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
            NotFound => new NotFoundException(message),
            Conflict => new ConflictException(message),
            _ => null,
        };
}
