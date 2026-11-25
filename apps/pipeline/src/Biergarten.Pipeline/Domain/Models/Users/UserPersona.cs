namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A curated archetype that seeds an LLM-generated user's personality and preferences.</summary>
/// <param name="StyleAffinities">Beer styles this persona favors, included as context for generation.</param>
public sealed record UserPersona(
    string Name,
    string Description,
    IReadOnlyList<string> StyleAffinities
);
