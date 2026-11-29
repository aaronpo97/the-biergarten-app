namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     The chat endpoint rejected or failed a generation request. The cause is the endpoint or
///     its configuration (model name, API key, unsupported parameter, network), not one city's
///     input, so every later request fails the same way and the run stops.
/// </summary>
public sealed class GenerationEndpointException(
    string schemaName,
    string model,
    Exception innerException
)
    : Exception(
        $"The chat endpoint failed a {schemaName} request for model '{model}': "
            + innerException.Message,
        innerException
    )
{
    /// <summary>The payload kind that was requested, such as <c>brewery</c>.</summary>
    public string SchemaName { get; } = schemaName;

    /// <summary>The model the request named.</summary>
    public string Model { get; } = model;
}
