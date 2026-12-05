using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands.UpdateBeer;

/// <summary>
///     Applies update rules to <see cref="UpdateBeerCommand" />.
/// </summary>
public class UpdateBeerValidator : AbstractValidator<UpdateBeerCommand>
{
    public UpdateBeerValidator()
    {
        RuleFor(x => x.RowVersion)
            .NotEmpty()
            .WithMessage("RowVersion is required to detect conflicting concurrent updates.");
        RuleFor(x => x.Name).BeerName();
        RuleFor(x => x.Description).BeerDescription();
        RuleFor(x => x.Abv).BeerAbv();
        RuleFor(x => x.Ibu).BeerIbu();
        RuleFor(x => x.BeerStyleId).NotEmpty().WithMessage("Beer style ID is required.");
    }
}
