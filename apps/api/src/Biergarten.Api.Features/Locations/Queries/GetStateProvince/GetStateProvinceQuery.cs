using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetStateProvince;

/// <summary>Requests the ID of a state or province.</summary>
/// <remarks>The result is <see langword="null" /> when there is no match.</remarks>
/// <param name="IsoCode">The ISO 3166-2 code.</param>
public record GetStateProvinceQuery(string IsoCode) : IRequest<int?>;
