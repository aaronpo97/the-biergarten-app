using Biergarten.Api.Features.Breweries.Commands;
using Biergarten.Api.Features.Breweries.Commands.UpdateBrewery;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class UpdateBreweryValidatorTests
{
    private readonly UpdateBreweryValidator _validator = new(new FoundingYearOptions(4));

    private static UpdateBreweryCommand ValidCommand() =>
        new(Guid.NewGuid(), Guid.NewGuid(), [0x01, 0x02], "Name", "Description", null);

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        TestValidationResult<UpdateBreweryCommand> result = _validator.TestValidate(ValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyRowVersion_HasErrorForRowVersion()
    {
        UpdateBreweryCommand command = ValidCommand() with { RowVersion = [] };

        TestValidationResult<UpdateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.RowVersion)
            .WithErrorMessage("RowVersion is required to detect conflicting concurrent updates.");
    }

    [Theory]
    [InlineData((short)1000, 1000, "http://brewery.example.com")]
    [InlineData((short)1998, 4000, "https://brewery.example.com/visit")]
    [InlineData(null, null, null)]
    public void Validate_ValidDetails_HasNoValidationErrors(
        short? foundedYear,
        int? breweryTypeId,
        string? website
    )
    {
        UpdateBreweryCommand command = ValidCommand() with
        {
            FoundedYear = foundedYear,
            BreweryTypeId = breweryTypeId,
            Website = website,
        };

        _validator.TestValidate(command).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_FoundedYearFourYearsAhead_HasNoError()
    {
        short year = (short)(DateTime.UtcNow.Year + 4);

        _validator
            .TestValidate(ValidCommand() with { FoundedYear = year })
            .ShouldNotHaveValidationErrorFor(x => x.FoundedYear);
    }

    [Fact]
    public void Validate_FoundedYearFiveYearsAhead_HasError()
    {
        short year = (short)(DateTime.UtcNow.Year + 5);

        _validator
            .TestValidate(ValidCommand() with { FoundedYear = year })
            .ShouldHaveValidationErrorFor(x => x.FoundedYear)
            .WithErrorMessage($"Founding year must be from 1000 to {DateTime.UtcNow.Year + 4}.");
    }

    [Theory]
    [InlineData((short)0)]
    [InlineData((short)999)]
    public void Validate_FoundedYearTooEarly_HasError(short year)
    {
        UpdateBreweryCommand command = ValidCommand() with { FoundedYear = year };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.FoundedYear)
            .WithErrorMessage($"Founding year must be from 1000 to {DateTime.UtcNow.Year + 4}.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("brewery.example.com")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://brewery.example.com")]
    public void Validate_WebsiteNotAWebUrl_HasError(string website)
    {
        UpdateBreweryCommand command = ValidCommand() with { Website = website };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Website)
            .WithErrorMessage("Website must be an absolute http or https URL.");
    }

    [Fact]
    public void Validate_WebsiteTooLong_HasError()
    {
        UpdateBreweryCommand command = ValidCommand() with
        {
            Website = "https://example.com/" + new string('a', 2048),
        };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Website)
            .WithErrorMessage("Website cannot exceed 2048 characters.");
    }
}
