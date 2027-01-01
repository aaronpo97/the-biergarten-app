using FluentValidation;

namespace Biergarten.Api.Features.Users.Commands.Authentication.RefreshToken;

/// <summary>Requires <see cref="RefreshTokenCommand.RefreshToken" />.</summary>
public class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token is required");
    }
}
