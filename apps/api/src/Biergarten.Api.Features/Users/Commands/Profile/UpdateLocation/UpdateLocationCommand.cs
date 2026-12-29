using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateLocation;

/// <summary>Sets the city the given user account's profile shows as its location.</summary>
/// <param name="UserAccountId">
///     The authenticated caller's own ID, extracted from the access token -- never bind this from
///     client-supplied input.
/// </param>
/// <param name="CityId">
///     A city in <c>Geolocation.City</c>, or <c>null</c> to clear the profile's location.
/// </param>
public record UpdateLocationCommand(Guid UserAccountId, Guid? CityId) : IRequest;
