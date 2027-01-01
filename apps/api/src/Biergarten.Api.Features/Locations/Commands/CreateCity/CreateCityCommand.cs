using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCity;

/// <summary>Creates a city and returns its new ID.</summary>
public record CreateCityCommand(string CityName, int StateProvinceId) : IRequest<Guid>;
