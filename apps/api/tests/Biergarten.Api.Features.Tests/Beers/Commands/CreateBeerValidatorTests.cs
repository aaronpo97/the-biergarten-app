using Biergarten.Api.Features.Beers.Commands.CreateBeer;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class CreateBeerValidatorTests
{
    private readonly CreateBeerValidator _validator = new();

    private static CreateBeerCommand ValidCommand() =>
        new(
            Guid.NewGuid(),
            "Test Lager",
            "A crisp lager.",
            4.8m,
            22,
            Guid.NewGuid(),
            Guid.NewGuid()
        );

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        _validator.TestValidate(ValidCommand()).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(67)]
    [InlineData(12.25)]
    public void Validate_AbvAtOrInsideTheLimits_HasNoErrorForAbv(double abv)
    {
        CreateBeerCommand command = ValidCommand() with { Abv = (decimal)abv };

        _validator.TestValidate(command).ShouldNotHaveValidationErrorFor(x => x.Abv);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(67.01)]
    public void Validate_AbvOutsideTheLimits_HasErrorForAbv(double abv)
    {
        CreateBeerCommand command = ValidCommand() with { Abv = (decimal)abv };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Abv)
            .WithErrorMessage("ABV must be between 0 and 67.");
    }

    [Fact]
    public void Validate_AbvWithThreeDecimals_HasErrorForAbv()
    {
        CreateBeerCommand command = ValidCommand() with { Abv = 4.875m };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Abv)
            .WithErrorMessage("ABV can have at most two decimal places.");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(121)]
    public void Validate_IbuOutsideTheLimits_HasErrorForIbu(int ibu)
    {
        CreateBeerCommand command = ValidCommand() with { Ibu = ibu };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Ibu)
            .WithErrorMessage("IBU must be between 0 and 120.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(120)]
    public void Validate_IbuAtTheLimits_HasNoErrorForIbu(int ibu)
    {
        CreateBeerCommand command = ValidCommand() with { Ibu = ibu };

        _validator.TestValidate(command).ShouldNotHaveValidationErrorFor(x => x.Ibu);
    }

    [Fact]
    public void Validate_EmptyName_HasErrorForName()
    {
        CreateBeerCommand command = ValidCommand() with { Name = "" };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Beer name is required.");
    }

    [Fact]
    public void Validate_NameTooLong_HasErrorForName()
    {
        CreateBeerCommand command = ValidCommand() with { Name = new string('a', 101) };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Beer name cannot exceed 100 characters.");
    }

    [Fact]
    public void Validate_EmptyDescription_HasErrorForDescription()
    {
        CreateBeerCommand command = ValidCommand() with { Description = "" };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description is required.");
    }

    [Fact]
    public void Validate_DescriptionTooLong_HasErrorForDescription()
    {
        CreateBeerCommand command = ValidCommand() with { Description = new string('a', 4001) };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description cannot exceed 4000 characters.");
    }

    [Fact]
    public void Validate_EmptyIds_HaveErrors()
    {
        CreateBeerCommand command = ValidCommand() with
        {
            PostedById = Guid.Empty,
            BreweryPostId = Guid.Empty,
            BeerStyleId = Guid.Empty,
        };

        TestValidationResult<CreateBeerCommand> result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PostedById);
        result
            .ShouldHaveValidationErrorFor(x => x.BreweryPostId)
            .WithErrorMessage("Brewery ID is required.");
        result
            .ShouldHaveValidationErrorFor(x => x.BeerStyleId)
            .WithErrorMessage("Beer style ID is required.");
    }
}
