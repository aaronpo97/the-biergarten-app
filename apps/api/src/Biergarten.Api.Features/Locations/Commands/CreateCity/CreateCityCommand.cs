using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCity;

public record CreateCityCommand(string CityName, Guid StateProvinceId) : IRequest<Guid>;
