using Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class SubmitBreweryRatingValidatorTests
{
    private readonly SubmitBreweryRatingValidator _validator = new();

    private static SubmitBreweryRatingCommand ValidCommand() =>
        new(Guid.NewGuid(), Guid.NewGuid(), 3);

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        TestValidationResult<SubmitBreweryRatingCommand> result = _validator.TestValidate(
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
        SubmitBreweryRatingCommand command = ValidCommand() with { Rating = rating };

        TestValidationResult<SubmitBreweryRatingCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Rating)
            .WithErrorMessage("Rating must be between 1 and 5.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Validate_RatingAtBounds_HasNoValidationErrors(int rating)
    {
        SubmitBreweryRatingCommand command = ValidCommand() with { Rating = rating };

        TestValidationResult<SubmitBreweryRatingCommand> result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
