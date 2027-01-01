using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Users;

/// <summary>The profile content of a user from the model.</summary>
/// <param name="ActivityWeight">
///     How frequently this user checks in at breweries, relative to other users. The range is 0 to
///     1.
/// </param>
public sealed record GeneratedUser(
    [property: JsonPropertyName("username")] [property: JsonPropertyOrder(0)] string Username,
    [property: JsonPropertyName("bio")] [property: JsonPropertyOrder(1)] string Bio,
    [property: JsonPropertyName("activity_weight")]
    [property: JsonPropertyOrder(2)]
        double ActivityWeight
);
