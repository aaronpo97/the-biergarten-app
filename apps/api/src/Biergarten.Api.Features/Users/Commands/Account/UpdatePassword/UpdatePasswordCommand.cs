using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdatePassword;

/// <summary>Changes the password of a user account after a check of the current password.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record UpdatePasswordCommand(Guid UserAccountId, string CurrentPassword, string NewPassword)
    : IRequest<UpdatePasswordPayload>;
