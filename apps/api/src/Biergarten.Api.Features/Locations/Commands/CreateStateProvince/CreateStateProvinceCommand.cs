using MediatR;

namespace Biergarten.Api.Features.Locations.Commands.CreateStateProvince;

/// <summary>Creates a state or province and returns its new ID.</summary>
/// <param name="IsoCode">The ISO 3166-2 code.</param>
public record CreateStateProvinceCommand(string StateProvinceName, string IsoCode, int CountryId)
    : IRequest<int>;
