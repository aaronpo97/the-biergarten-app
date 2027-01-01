namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>
///     A curated character that gives a generated user a personality and preferences.
/// </summary>
/// <param name="StyleAffinities">
///     The beer styles that this persona prefers. The prompt contains them.
/// </param>
public sealed record UserPersona(
    string Name,
    string Description,
    IReadOnlyList<string> StyleAffinities
);
