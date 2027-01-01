using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeerComment;

/// <summary>Validates the text of a beer comment.</summary>
/// <remarks>
///     The length limit applies to the trimmed text, because the handler stores that text.
/// </remarks>
public class CreateBeerCommentValidator : AbstractValidator<CreateBeerCommentCommand>
{
    private const int MaxLength = 250;

    public CreateBeerCommentValidator()
    {
        RuleFor(x => x.Comment).NotEmpty().WithMessage("Comment is required.");

        RuleFor(x => x.Comment)
            .Must(comment => comment is null || comment.Trim().Length <= MaxLength)
            .WithMessage($"Comment cannot be longer than {MaxLength} characters.");
    }
}
