using System.Text.Json.Serialization;

namespace Biergarten.Pipeline.Domain.Models.Users;

public sealed record GeneratedUser(
    [property: JsonPropertyName("username")] [property: JsonPropertyOrder(0)] string Username,
    [property: JsonPropertyName("bio")] [property: JsonPropertyOrder(1)] string Bio,
    [property: JsonPropertyName("activity_weight")]
    [property: JsonPropertyOrder(2)]
        double ActivityWeight
);
