using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCity;

/// <summary>Requests the ID of a city.</summary>
/// <remarks>The result is <see langword="null" /> when there is no match.</remarks>
/// <param name="StateProvinceIsoCode">The ISO 3166-2 code of the state or province.</param>
public record GetCityQuery(string CityName, string StateProvinceIsoCode) : IRequest<Guid?>;
