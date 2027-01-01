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
    ///     Limits the number of styles. The value <see langword="null" /> means no limit.
    /// </param>
    /// <param name="offset">
    ///     The number of styles to skip. The value <see langword="null" /> means zero.
    /// </param>
    Task<IEnumerable<BeerStyleDto>> GetAllAsync(
        int? limit,
        int? offset,
        CancellationToken cancellationToken = default
    );
}
