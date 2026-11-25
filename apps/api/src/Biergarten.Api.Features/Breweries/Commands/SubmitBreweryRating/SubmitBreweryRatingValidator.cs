using FluentValidation;

namespace Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;

/// <summary>
///     Validates the rating value for a brewery rating submission.
/// </summary>
public class SubmitBreweryRatingValidator : AbstractValidator<SubmitBreweryRatingCommand>
{
    public SubmitBreweryRatingValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5.");
    }
}
