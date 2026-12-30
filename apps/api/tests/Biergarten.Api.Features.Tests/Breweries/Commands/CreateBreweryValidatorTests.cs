using Biergarten.Api.Features.Breweries.Commands;
using Biergarten.Api.Features.Breweries.Commands.CreateBrewery;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Breweries.Commands;

public class CreateBreweryValidatorTests
{
    private readonly CreateBreweryValidator _validator = new(new FoundingYearOptions(4));

    private static CreateBreweryLocation ValidLocation() =>
        new(Guid.NewGuid(), "123 Main St", null, "12345", null);

    private static CreateBreweryCommand ValidCommand() =>
        new(Guid.NewGuid(), "Valid Brewery", "A valid description.", ValidLocation());

    [Fact]
    public void Validate_ValidCommand_HasNoValidationErrors()
    {
        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(ValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyPostedById_HasErrorForPostedById()
    {
        CreateBreweryCommand command = ValidCommand() with { PostedById = Guid.Empty };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.PostedById)
            .WithErrorMessage("PostedById is required.");
    }

    [Fact]
    public void Validate_EmptyBreweryName_HasErrorForBreweryName()
    {
        CreateBreweryCommand command = ValidCommand() with { BreweryName = "" };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.BreweryName)
            .WithErrorMessage("Brewery name is required.");
    }

    [Fact]
    public void Validate_BreweryNameTooLong_HasErrorForBreweryName()
    {
        CreateBreweryCommand command = ValidCommand() with { BreweryName = new string('a', 257) };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.BreweryName)
            .WithErrorMessage("Brewery name cannot exceed 256 characters.");
    }

    [Fact]
    public void Validate_EmptyDescription_HasErrorForDescription()
    {
        CreateBreweryCommand command = ValidCommand() with { Description = "" };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description is required.");
    }

    [Fact]
    public void Validate_DescriptionTooLong_HasErrorForDescription()
    {
        CreateBreweryCommand command = ValidCommand() with { Description = new string('a', 513) };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description cannot exceed 512 characters.");
    }

    [Fact]
    public void Validate_NullLocation_HasErrorForLocationOnly()
    {
        CreateBreweryCommand command = ValidCommand() with { Location = null! };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location)
            .WithErrorMessage("Location is required.");
        result.ShouldNotHaveValidationErrorFor("Location.CityId");
        result.ShouldNotHaveValidationErrorFor("Location.AddressLine1");
        result.ShouldNotHaveValidationErrorFor("Location.PostalCode");
    }

    [Fact]
    public void Validate_EmptyCityId_HasErrorForCityId()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Location = ValidLocation() with { CityId = Guid.Empty },
        };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location.CityId)
            .WithErrorMessage("CityId is required.");
    }

    [Fact]
    public void Validate_EmptyAddressLine1_HasErrorForAddressLine1()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Location = ValidLocation() with { AddressLine1 = "" },
        };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location.AddressLine1)
            .WithErrorMessage("Address line 1 is required.");
    }

    [Fact]
    public void Validate_AddressLine1TooLong_HasErrorForAddressLine1()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Location = ValidLocation() with { AddressLine1 = new string('a', 257) },
        };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location.AddressLine1)
            .WithErrorMessage("Address line 1 cannot exceed 256 characters.");
    }

    [Fact]
    public void Validate_EmptyPostalCode_HasErrorForPostalCode()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Location = ValidLocation() with { PostalCode = "" },
        };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location.PostalCode)
            .WithErrorMessage("Postal code is required.");
    }

    [Fact]
    public void Validate_PostalCodeTooLong_HasErrorForPostalCode()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Location = ValidLocation() with { PostalCode = new string('1', 21) },
        };

        TestValidationResult<CreateBreweryCommand> result = _validator.TestValidate(command);

        result
            .ShouldHaveValidationErrorFor(x => x.Location.PostalCode)
            .WithErrorMessage("Postal code cannot exceed 20 characters.");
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
        CreateBreweryCommand command = ValidCommand() with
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
        CreateBreweryCommand command = ValidCommand() with { FoundedYear = year };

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
        CreateBreweryCommand command = ValidCommand() with { Website = website };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Website)
            .WithErrorMessage("Website must be an absolute http or https URL.");
    }

    [Fact]
    public void Validate_WebsiteTooLong_HasError()
    {
        CreateBreweryCommand command = ValidCommand() with
        {
            Website = "https://example.com/" + new string('a', 2048),
        };

        _validator
            .TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Website)
            .WithErrorMessage("Website cannot exceed 2048 characters.");
    }
}
