using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Services;
using MediatR;

namespace Biergarten.Api.Features.Users.Commands.Authentication.RefreshToken;

/// <summary>
///     Handles <see cref="RefreshTokenCommand" /> by validating the refresh token and issuing a new
///     access/refresh token pair.
/// </summary>
public class RefreshTokenHandler(ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, LoginPayload>
{
    /// <exception cref="Biergarten.Api.Domain.Exceptions.UnauthorizedException">
    ///     Thrown when the refresh token is invalid or expired, or when the user account it refers
    ///     to no longer exists.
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
