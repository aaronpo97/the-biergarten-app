using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetFeaturedBrewery;

/// <summary>
///     Requests the brewery post that is featured now.
/// </summary>
/// <param name="RequestingUserId">
///     The user ID of the authenticated caller. The value <see langword="null" /> means an
///     anonymous request. The result contains the rating of this user.
/// </param>
/// <remarks>
///     The handler returns <see langword="null" /> when no brewery posts exist.
/// </remarks>
public record GetFeaturedBreweryQuery(Guid? RequestingUserId = null) : IRequest<BreweryDto?>;
