using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdateEmail;

/// <summary>Changes the email address of a user account.</summary>
/// <remarks>The new address is not confirmed.</remarks>
/// <param name="UserAccountId">
///     The ID of the authenticated caller, from the access token. Do not bind this value from
///     client input.
/// </param>
public record UpdateEmailCommand(Guid UserAccountId, string NewEmail)
    : IRequest<UpdateEmailPayload>;
