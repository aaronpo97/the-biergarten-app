using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.ConfirmUser;

/// <summary>Validates a confirmation token and confirms its user account.</summary>
public record ConfirmUserCommand(string Token) : IRequest<ConfirmationPayload>;
