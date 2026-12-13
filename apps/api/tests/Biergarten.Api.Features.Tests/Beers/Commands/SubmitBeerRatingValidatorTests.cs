using Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class SubmitBeerRatingValidatorTests
{
    private readonly SubmitBeerRatingValidator _validator = new();

    private static SubmitBeerRatingCommand ValidCommand() => new(Guid.NewGuid(), Guid.NewGuid(), 3);

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        TestValidationResult<SubmitBeerRatingCommand> result = _validator.TestValidate(
            ValidCommand()
        );

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Validate_RatingOutsideRange_HasErrorForRating(int rating)
    {
        SubmitBeerRatingCommand command = ValidCommand() with { Rating = rating };

        TestValidationResult<SubmitBeerRatingCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Rating)
            .WithErrorMessage("Rating must be between 1 and 5.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Validate_RatingAtBounds_HasNoValidationErrors(int rating)
    {
        SubmitBeerRatingCommand command = ValidCommand() with { Rating = rating };

        TestValidationResult<SubmitBeerRatingCommand> result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
