using Biergarten.Api.Features.Beers.Dtos;

namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Defines read operations for beer styles.
/// </summary>
public interface IBeerStyleRepository
{
    /// <summary>
    ///     Gets beer styles ordered by name, with optional paging.
    /// </summary>
    /// <param name="limit">
    ///     Limits returned styles; <see langword="null" /> applies no limit.
    /// </param>
    /// <param name="offset">
    ///     Skips returned styles; <see langword="null" /> skips none.
    /// </param>
    Task<IEnumerable<BeerStyleDto>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );
}
