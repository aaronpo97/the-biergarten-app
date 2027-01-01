using FluentValidation;

namespace Biergarten.Api.Features.Beers.Commands;

/// <summary>
///     Holds the field rules that every beer-post command shares.
/// </summary>
/// <remarks>
///     The name, ABV and IBU limits match the <c>Beer.BeerPost</c> columns and <c>CHECK</c>
///     constraints. The <c>Description</c> column is <c>NVARCHAR(MAX)</c>, so the description limit
///     is an API rule only.
/// </remarks>
public static class BeerRules
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 4000;
    public const decimal AbvMin = 0;
    public const decimal AbvMax = 67;
    public const int IbuMin = 0;
    public const int IbuMax = 120;

    /// <summary>
    ///     Requires a name of at most <see cref="NameMaxLength" /> characters.
    /// </summary>
    public static IRuleBuilderOptions<T, string> BeerName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .WithMessage("Beer name is required.")
            .MaximumLength(NameMaxLength)
            .WithMessage($"Beer name cannot exceed {NameMaxLength} characters.");

    /// <summary>
    ///     Requires a description of at most <see cref="DescriptionMaxLength" /> characters.
    /// </summary>
    public static IRuleBuilderOptions<T, string> BeerDescription<T>(
        this IRuleBuilder<T, string> rule
    ) =>
        rule.NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(DescriptionMaxLength)
            .WithMessage($"Description cannot exceed {DescriptionMaxLength} characters.");

    /// <summary>
    ///     Requires an ABV from <see cref="AbvMin" /> to <see cref="AbvMax" /> with at most two
    ///     decimal places, so that the <c>DECIMAL(4, 2)</c> column does not round it.
    /// </summary>
    public static IRuleBuilderOptions<T, decimal> BeerAbv<T>(this IRuleBuilder<T, decimal> rule) =>
        rule.InclusiveBetween(AbvMin, AbvMax)
            .WithMessage($"ABV must be between {AbvMin} and {AbvMax}.")
            .PrecisionScale(4, 2, ignoreTrailingZeros: true)
            .WithMessage("ABV can have at most two decimal places.");

    /// <summary>
    ///     Requires an IBU from <see cref="IbuMin" /> to <see cref="IbuMax" />.
    /// </summary>
    public static IRuleBuilderOptions<T, int> BeerIbu<T>(this IRuleBuilder<T, int> rule) =>
        rule.InclusiveBetween(IbuMin, IbuMax)
            .WithMessage($"IBU must be between {IbuMin} and {IbuMax}.");
}
