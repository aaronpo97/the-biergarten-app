namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A first name and a last name from the curated data of one country.</summary>
public sealed record SampledName(string FirstName, string LastName, string Gender);
