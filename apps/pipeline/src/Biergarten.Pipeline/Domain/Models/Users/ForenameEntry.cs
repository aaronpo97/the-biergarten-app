namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A curated forename and its gender.</summary>
/// <param name="Gender">
///     The gender as the curated data gives it. The value is empty when the data does not have one.
/// </param>
public sealed record ForenameEntry(string Name, string Gender);
