namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Represents a beer style returned by the API.
/// </summary>
/// <param name="Description">The description, or null when the style has none.</param>
public record BeerStyleDto(Guid BeerStyleId, string StyleName, string? Description);
