using FluentValidation;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdatePassword;

/// <summary>
///     Applies the password rules of <c>RegisterUserValidator</c> to
///     <see cref="UpdatePasswordCommand" />.
/// </summary>
public class UpdatePasswordValidator : AbstractValidator<UpdatePasswordCommand>
{
    public UpdatePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("New password is required")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]")
            .WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]")
            .WithMessage("Password must contain at least one number")
            .Matches("[^a-zA-Z0-9]")
            .WithMessage("Password must contain at least one special character")
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password must be different from the current password");
    }
}
