namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Represents a beer style returned by the API.
/// </summary>
/// <param name="Description">Contains the style description, or null when it has none.</param>
public record BeerStyleDto(Guid BeerStyleId, string StyleName, string? Description);
