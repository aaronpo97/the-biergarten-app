using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeerComment;

/// <summary>
///     Validates the text of a beer comment.
/// </summary>
public class CreateBeerCommentValidator : AbstractValidator<CreateBeerCommentCommand>
{
    private const int MaxLength = 250;

    public CreateBeerCommentValidator()
    {
        // NotEmpty also rejects text that holds only white space.
        RuleFor(x => x.Comment).NotEmpty().WithMessage("Comment is required.");

        // The limit applies to the trimmed text, which is the text that the handler stores.
        RuleFor(x => x.Comment)
            .Must(comment => comment is null || comment.Trim().Length <= MaxLength)
            .WithMessage($"Comment cannot be longer than {MaxLength} characters.");
    }
}
