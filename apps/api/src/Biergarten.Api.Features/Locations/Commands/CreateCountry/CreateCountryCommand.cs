using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateCountry;

/// <summary>Creates a country and returns its new ID.</summary>
/// <param name="IsoCode">The ISO 3166-1 alpha-2 code.</param>
public record CreateCountryCommand(string CountryName, string IsoCode) : IRequest<int>;
