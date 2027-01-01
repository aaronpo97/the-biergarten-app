using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;

/// <summary>Sets the city that the profile of a user account shows as its location.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
/// <param name="CityId">
///     The ID of a city in <c>Geolocation.City</c>. The value <see langword="null" /> removes the
///     location.
/// </param>
public record UpdateLocationCommand(Guid UserAccountId, Guid? CityId) : IRequest;
