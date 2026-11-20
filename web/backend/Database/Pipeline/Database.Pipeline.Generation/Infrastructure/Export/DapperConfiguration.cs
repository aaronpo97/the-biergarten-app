using System.Data;
using Dapper;

namespace Biergarten.Pipeline.Infrastructure.Export;

/// <summary>Registers Dapper type handlers this pipeline needs that Dapper does not provide out of the box.</summary>
public static class DapperConfiguration
{
    private static bool _registered;
    private static readonly Lock Gate = new();

    /// <summary>
    ///     Registers a <see cref="DateOnly" /> type handler. Idempotent and thread-safe; safe to call
    ///     from every repository's startup path.
    /// </summary>
    public static void EnsureRegistered()
    {
        lock (Gate)
        {
            if (_registered)
                return;
            SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
            _registered = true;
        }
    }

    private sealed class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.DbType = DbType.Date;
            parameter.Value = value.ToDateTime(TimeOnly.MinValue);
        }

        public override DateOnly Parse(object value) =>
            value switch
            {
                DateOnly dateOnly => dateOnly,
                DateTime dateTime => DateOnly.FromDateTime(dateTime),
                string text => DateOnly.Parse(text),
                _ => throw new DataException(
                    $"Cannot convert {value.GetType()} to {nameof(DateOnly)}"
                ),
            };
    }
}
