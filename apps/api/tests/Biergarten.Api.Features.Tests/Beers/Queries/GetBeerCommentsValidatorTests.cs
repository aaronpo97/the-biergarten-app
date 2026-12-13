using Biergarten.Api.Features.Beers.Queries;
using Biergarten.Api.Features.Beers.Queries.GetBeerComments;
using FluentValidation.TestHelper;

namespace Biergarten.Api.Features.Tests.Beers.Queries;

public class GetBeerCommentsValidatorTests
{
    private readonly GetBeerCommentsValidator _validator = new();

    [Theory]
    [InlineData(null, null)]
    [InlineData(1, 0)]
    [InlineData(50, 100)]
    [InlineData(BeerListLimits.MaxLimit, 0)]
    public void Validate_ValidPaging_HasNoValidationErrors(int? limit, int? offset)
    {
        _validator
            .TestValidate(new GetBeerCommentsQuery(Guid.NewGuid(), limit, offset))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Validate_NonPositiveLimit_HasErrorForLimit(int limit)
    {
        _validator
            .TestValidate(new GetBeerCommentsQuery(Guid.NewGuid(), limit, null))
            .ShouldHaveValidationErrorFor(x => x.Limit)
            .WithErrorMessage("Limit must be greater than 0.");
    }

    [Fact]
    public void Validate_LimitAboveMax_HasErrorForLimit()
    {
        _validator
            .TestValidate(
                new GetBeerCommentsQuery(Guid.NewGuid(), BeerListLimits.MaxLimit + 1, null)
            )
            .ShouldHaveValidationErrorFor(x => x.Limit)
            .WithErrorMessage($"Limit cannot be greater than {BeerListLimits.MaxLimit}.");
    }

    [Fact]
    public void Validate_NegativeOffset_HasErrorForOffset()
    {
        _validator
            .TestValidate(new GetBeerCommentsQuery(Guid.NewGuid(), null, -1))
            .ShouldHaveValidationErrorFor(x => x.Offset)
            .WithErrorMessage("Offset cannot be negative.");
    }
}
