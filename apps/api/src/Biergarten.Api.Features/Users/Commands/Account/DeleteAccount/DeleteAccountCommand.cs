using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Account.DeleteAccount;

/// <summary>Deletes a user account permanently.</summary>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record DeleteAccountCommand(Guid UserAccountId) : IRequest;
