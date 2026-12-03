using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands.CreateBeer;

/// <summary>
///     Applies creation rules to <see cref="CreateBeerCommand" />.
/// </summary>
/// <remarks>
///     The field limits come from <see cref="BeerRules" />.
/// </remarks>
public class CreateBeerValidator : AbstractValidator<CreateBeerCommand>
{
    public CreateBeerValidator()
    {
        RuleFor(x => x.PostedById).NotEmpty().WithMessage("PostedById is required.");
        RuleFor(x => x.Name).BeerName();
        RuleFor(x => x.Description).BeerDescription();
        RuleFor(x => x.Abv).BeerAbv();
        RuleFor(x => x.Ibu).BeerIbu();
        RuleFor(x => x.BreweryPostId).NotEmpty().WithMessage("Brewery ID is required.");
        RuleFor(x => x.BeerStyleId).NotEmpty().WithMessage("Beer style ID is required.");
    }
}
