using Biergarten.Api.Features.Beers.Commands.UpdateBeer;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Commands;

public class UpdateBeerValidatorTests
{
    private readonly UpdateBeerValidator _validator = new();

    private static UpdateBeerCommand ValidCommand() =>
        new(Guid.NewGuid(), Guid.NewGuid(), [1], "Lager", "A lager.", 4.8m, 22, Guid.NewGuid());

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        _validator.TestValidate(ValidCommand()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyRowVersion_HasErrorForRowVersion()
    {
        _validator
            .TestValidate(ValidCommand() with { RowVersion = [] })
            .ShouldHaveValidationErrorFor(x => x.RowVersion)
            .WithErrorMessage("RowVersion is required to detect conflicting concurrent updates.");
    }

    [Fact]
    public void Validate_EmptyName_HasErrorForName()
    {
        _validator
            .TestValidate(ValidCommand() with { Name = "" })
            .ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Beer name is required.");
    }

    [Fact]
    public void Validate_AbvOutsideTheLimits_HasErrorForAbv()
    {
        _validator
            .TestValidate(ValidCommand() with { Abv = 68m })
            .ShouldHaveValidationErrorFor(x => x.Abv)
            .WithErrorMessage("ABV must be between 0 and 67.");
    }

    [Fact]
    public void Validate_IbuOutsideTheLimits_HasErrorForIbu()
    {
        _validator
            .TestValidate(ValidCommand() with { Ibu = -1 })
            .ShouldHaveValidationErrorFor(x => x.Ibu)
            .WithErrorMessage("IBU must be between 0 and 120.");
    }

    [Fact]
    public void Validate_EmptyBeerStyleId_HasErrorForBeerStyleId()
    {
        _validator
            .TestValidate(ValidCommand() with { BeerStyleId = Guid.Empty })
            .ShouldHaveValidationErrorFor(x => x.BeerStyleId)
            .WithErrorMessage("Beer style ID is required.");
    }
}
