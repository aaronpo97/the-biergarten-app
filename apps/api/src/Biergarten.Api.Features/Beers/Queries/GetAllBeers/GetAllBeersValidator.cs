using FluentValidation;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeers;

/// <summary>
///     Applies paging rules to <see cref="GetAllBeersQuery" />.
/// </summary>
public class GetAllBeersValidator : AbstractValidator<GetAllBeersQuery>
{
    public GetAllBeersValidator()
    {
        RuleFor(x => x.Limit)
            .GreaterThan(0)
            .When(x => x.Limit.HasValue)
            .WithMessage("Limit must be greater than 0.");

        RuleFor(x => x.Limit)
            .LessThanOrEqualTo(BeerListLimits.MaxLimit)
            .When(x => x.Limit.HasValue)
            .WithMessage($"Limit cannot be greater than {BeerListLimits.MaxLimit}.");

        RuleFor(x => x.Offset)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Offset.HasValue)
            .WithMessage("Offset cannot be negative.");
    }
}
