using Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetAllBeerStylesValidatorTests
{
    private readonly GetAllBeerStylesValidator _validator = new();

    [Fact]
    public void Validate_NoPaging_HasNoValidationErrors()
    {
        _validator
            .TestValidate(new GetAllBeerStylesQuery(null, null))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ZeroLimit_HasErrorForLimit()
    {
        _validator
            .TestValidate(new GetAllBeerStylesQuery(0, null))
            .ShouldHaveValidationErrorFor(x => x.Limit);
    }

    [Fact]
    public void Validate_NegativeOffset_HasErrorForOffset()
    {
        _validator
            .TestValidate(new GetAllBeerStylesQuery(null, -1))
            .ShouldHaveValidationErrorFor(x => x.Offset);
    }
}
