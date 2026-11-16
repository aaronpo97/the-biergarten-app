namespace Biergarten.Pipeline.Models.Users;

public sealed record UserPersona(
    string Name,
    string Description,
    IReadOnlyList<string> StyleAffinities
);
