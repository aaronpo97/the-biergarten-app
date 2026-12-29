using System.Data;
using System.Globalization;
using Biergarten.Api.Domain.Exceptions;
using Dapper;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Converts a comma-separated list of ISO 8601 dates into a list of dates.
/// </summary>
public sealed class FeaturedDatesTypeHandler : SqlMapper.TypeHandler<IReadOnlyList<DateOnly>>
{
    public override IReadOnlyList<DateOnly> Parse(object value) =>
        [
            .. ((string)value)
                .Split(',')
                .Select(date =>
                    DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                ),
        ];

    public override void SetValue(IDbDataParameter parameter, IReadOnlyList<DateOnly>? value) =>
        throw new InvariantViolationException(
            "Featured dates cannot be bound as a query parameter."
        );
}
