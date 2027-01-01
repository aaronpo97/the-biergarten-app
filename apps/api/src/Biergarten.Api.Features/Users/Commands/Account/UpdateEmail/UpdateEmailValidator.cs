using FluentValidation;

namespace Biergarten.Api.Features.Users.Commands.Account.UpdateEmail;

/// <summary>
///     Applies the email rules of <c>RegisterUserValidator</c> to
///     <see cref="UpdateEmailCommand" />.
/// </summary>
public class UpdateEmailValidator : AbstractValidator<UpdateEmailCommand>
{
    public UpdateEmailValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email format")
            .MaximumLength(128)
            .WithMessage("Email cannot exceed 128 characters");
    }
}
