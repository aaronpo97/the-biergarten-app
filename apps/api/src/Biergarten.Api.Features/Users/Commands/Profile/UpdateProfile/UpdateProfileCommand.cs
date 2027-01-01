using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateProfile;

/// <summary>Updates the first name, last name and date of birth of a user account.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record UpdateProfileCommand(
    Guid UserAccountId,
    string FirstName,
    string LastName,
    DateTime DateOfBirth
) : IRequest<UpdateProfilePayload>;
