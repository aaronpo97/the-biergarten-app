using MediatR;

namespace Biergarten.Api.Features.Locations.Queries.GetCountry;

public record GetCountryQuery(string IsoCode) : IRequest<Guid?>;
