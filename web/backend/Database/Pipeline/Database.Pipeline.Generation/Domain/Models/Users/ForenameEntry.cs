namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A curated forename and the gender it is associated with, used when sampling user names by country.</summary>
/// <param name="Gender">Free-form value as supplied by curated data; empty when curated data omits it.</param>
public sealed record ForenameEntry(string Name, string Gender);
