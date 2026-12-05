using System.Data.Common;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Implements beer-style reads with Dapper.
/// </summary>
public class BeerStyleRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IBeerStyleRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<BeerStyleDto>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryAsync<BeerStyleDto>(
            new CommandDefinition(
                """
                SELECT
                    BeerStyleID AS BeerStyleId,
                    StyleName,
                    Description
                FROM Beer.BeerStyle
                ORDER BY StyleName ASC
                OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY
                """,
                new { Offset = offset ?? 0, Limit = limit ?? int.MaxValue },
                cancellationToken: cancellationToken
            )
        );
    }
}
