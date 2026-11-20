using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>LLM-generated profile content for a user persona.</summary>
/// <param name="ActivityWeight">
///     How often this persona checks in at breweries relative to other users, in the range 0 to 1 inclusive.
/// </param>
public sealed record GeneratedUser(
    [property: JsonPropertyName("username")] [property: JsonPropertyOrder(0)] string Username,
    [property: JsonPropertyName("bio")] [property: JsonPropertyOrder(1)] string Bio,
    [property: JsonPropertyName("activity_weight")]
    [property: JsonPropertyOrder(2)]
        double ActivityWeight
);
