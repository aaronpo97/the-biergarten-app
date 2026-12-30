using Biergarten.Api.Features.Breweries.Dtos;

namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Reads brewery types.
/// </summary>
public interface IBreweryTypeRepository
{
    /// <summary>
    ///     Returns every brewery type, ordered by description.
    /// </summary>
    Task<IEnumerable<BreweryTypeDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
