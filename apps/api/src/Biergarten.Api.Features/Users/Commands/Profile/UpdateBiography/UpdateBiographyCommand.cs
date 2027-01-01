using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Profile.UpdateBiography;

/// <summary>Updates the biography on the profile of a user account.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record UpdateBiographyCommand(Guid UserAccountId, string Biography) : IRequest;
