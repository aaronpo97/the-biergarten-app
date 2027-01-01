using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.Login;

/// <summary>Authenticates a user by username and password and issues new tokens.</summary>
/// <remarks>The request body of <c>POST /api/auth/login</c> binds to this type.</remarks>
public record LoginCommand(string Username, string Password) : IRequest<LoginPayload>;
