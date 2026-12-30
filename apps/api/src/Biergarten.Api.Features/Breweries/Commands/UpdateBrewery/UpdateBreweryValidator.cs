using FluentValidation;

namespace Biergarten.Api.Features.Breweries.Commands.UpdateBrewery;

/// <summary>
///     Applies update rules to <see cref="UpdateBreweryCommand" />.
/// </summary>
public class UpdateBreweryValidator : AbstractValidator<UpdateBreweryCommand>
{
    public UpdateBreweryValidator(FoundingYearOptions foundingYear)
    {
        RuleFor(x => x.RowVersion)
            .NotEmpty()
            .WithMessage("RowVersion is required to detect conflicting concurrent updates.");

        RuleFor(x => x.FoundedYear).FoundingYear(foundingYear);
        RuleFor(x => x.Website).WebsiteUrl();
    }
}
