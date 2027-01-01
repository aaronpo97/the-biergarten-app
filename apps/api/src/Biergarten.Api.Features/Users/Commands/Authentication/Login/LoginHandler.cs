using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Biergarten.Api.Features.Users.Commands.Authentication.Login;

/// <summary>
///     Handles <see cref="LoginCommand" /> with <see cref="UserManager{TUser}" /> and
///     <see cref="ITokenService" />.
/// </summary>
public class LoginHandler(UserManager<ApplicationUser> userManager, ITokenService tokenService)
    : IRequestHandler<LoginCommand, LoginPayload>
{
    /// <exception cref="UnauthorizedException">
    ///     Thrown when no account has the username, or when the password is incorrect.
    /// </exception>
    public async Task<LoginPayload> Handle(
        LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationUser user =
            await userManager.FindByNameAsync(request.Username)
            ?? throw new UnauthorizedException("Invalid username or password.");

        if (!await userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedException("Invalid username or password.");

        string accessToken = tokenService.GenerateAccessToken(user.Id, user.UserName);
        string refreshToken = await tokenService.GenerateRefreshToken(user.Id, user.UserName);

        return new LoginPayload(user.Id, user.UserName, refreshToken, accessToken);
    }
}
