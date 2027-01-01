using Biergarten.Api.Features.Users.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.RefreshToken;

/// <summary>
///     Exchanges a valid refresh token for a new access token and a new refresh token.
/// </summary>
/// <remarks>
///     The value comes from the <c>X-Refresh-Token</c> header of <c>POST /api/auth/refresh</c>.
/// </remarks>
public record RefreshTokenCommand(string RefreshToken) : IRequest<LoginPayload>;
