using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCity;

public record CreateCityCommand(string CityName, int StateProvinceId) : IRequest<Guid>;
