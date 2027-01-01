using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCountry;

/// <summary>Requests the ID of a country.</summary>
/// <remarks>The result is <see langword="null" /> when there is no match.</remarks>
/// <param name="IsoCode">The ISO 3166-1 alpha-2 code.</param>
public record GetCountryQuery(string IsoCode) : IRequest<int?>;
