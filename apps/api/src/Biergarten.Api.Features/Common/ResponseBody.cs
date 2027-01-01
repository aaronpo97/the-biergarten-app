namespace Biergarten.Api.Features.Common;

/// <summary>Wraps an API response that has a message and a data payload.</summary>
public record ResponseBody<T>
{
    public required string Message { get; init; }

    public required T Payload { get; init; }
}

/// <summary>Wraps an API response that has only a message.</summary>
public record ResponseBody
{
    public required string Message { get; init; }
}
