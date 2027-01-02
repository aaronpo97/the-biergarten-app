namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>The unique values of a user that the staging database already contains.</summary>
public sealed record ExportedUserIdentity(string Username, string Email);
