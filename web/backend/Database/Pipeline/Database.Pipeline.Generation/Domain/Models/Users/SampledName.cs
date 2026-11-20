namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>A first and last name sampled for a user, drawn from curated forename/surname data for a country.</summary>
public sealed record SampledName(string FirstName, string LastName, string Gender);
