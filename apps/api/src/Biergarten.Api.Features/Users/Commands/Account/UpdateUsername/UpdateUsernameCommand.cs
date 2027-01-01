using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdateUsername;

/// <summary>Changes the username of a user account.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record UpdateUsernameCommand(Guid UserAccountId, string NewUsername)
    : IRequest<UpdateUsernamePayload>;
