using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Services;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.RefreshToken;

/// <summary>Handles <see cref="RefreshTokenCommand" /> with <see cref="ITokenService" />.</summary>
public class RefreshTokenHandler(ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, LoginPayload>
{
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the refresh token is invalid or expired, or when its user account does not
    ///     exist.
    /// </exception>
    public async Task<LoginPayload> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken
    )
    {
        RefreshTokenResult result = await tokenService.RefreshTokenAsync(request.RefreshToken);
        return new LoginPayload(
            result.UserId,
            result.Username,
            result.RefreshToken,
            result.AccessToken
        );
    }
}
