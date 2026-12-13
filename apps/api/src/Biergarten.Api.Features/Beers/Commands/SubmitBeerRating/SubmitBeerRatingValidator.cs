using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;

/// <summary>
///     Validates the rating value for a beer rating submission.
/// </summary>
public class SubmitBeerRatingValidator : AbstractValidator<SubmitBeerRatingCommand>
{
    public SubmitBeerRatingValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5.");
    }
}
