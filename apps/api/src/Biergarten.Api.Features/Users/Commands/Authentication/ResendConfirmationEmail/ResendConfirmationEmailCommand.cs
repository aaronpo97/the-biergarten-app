using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.ResendConfirmationEmail;

/// <summary>Sends the account confirmation email again, with a new confirmation token.</summary>
public record ResendConfirmationEmailCommand(Guid UserId) : IRequest;
