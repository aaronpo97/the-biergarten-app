namespace Biergarten.Pipeline.Domain.Models.Breweries;

/// <summary>
///     The subjects that one brewery description must use, so that descriptions in a run differ.
/// </summary>
/// <param name="Opening">Subject of the first sentence.</param>
/// <param name="BuildingDetail">Part of the building that the description covers.</param>
/// <param name="EndingPlace">Place that the last sentence points to.</param>
/// <param name="BrewingMethod">Technical brewing detail that the description explains.</param>
public sealed record BreweryBrief(
    string Opening,
    string BuildingDetail,
    string EndingPlace,
    string BrewingMethod
);
