using FluentValidation;

namespace Biergarten.Api.Features.Users.Commands.Authentication.Login;

/// <summary>
///     Requires <see cref="LoginCommand.Username" /> and <see cref="LoginCommand.Password" />.
/// </summary>
public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required");

        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
    }
}
