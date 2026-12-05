using FluentValidation;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;

/// <summary>
///     Applies paging rules to <see cref="GetAllBeerStylesQuery" />.
/// </summary>
public class GetAllBeerStylesValidator : AbstractValidator<GetAllBeerStylesQuery>
{
    public GetAllBeerStylesValidator()
    {
        RuleFor(x => x.Limit)
            .GreaterThan(0)
            .When(x => x.Limit.HasValue)
            .WithMessage("Limit must be greater than 0.");

        RuleFor(x => x.Offset)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Offset.HasValue)
            .WithMessage("Offset cannot be negative.");
    }
}
