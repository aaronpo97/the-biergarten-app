namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     The exception that is thrown when the chat endpoint rejects or fails a request.
/// </summary>
/// <remarks>
///     The cause is the endpoint or its configuration, for example the model name, the API key or
///     the network. Each subsequent request fails in the same way, so the run stops.
/// </remarks>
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
    /// <summary>Gets the type of the requested content, for example <c>brewery</c>.</summary>
    public string SchemaName { get; } = schemaName;

    /// <summary>Gets the model name in the request.</summary>
    public string Model { get; } = model;
}
