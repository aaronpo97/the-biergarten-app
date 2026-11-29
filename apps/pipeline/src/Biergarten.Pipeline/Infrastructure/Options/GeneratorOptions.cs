namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>Configures which LLM backend generates content and how.</summary>
/// <param name="BaseUrl">Overrides the backend's default endpoint. <see langword="null" /> to use <see cref="ResolvedEndpoint" />'s default.</param>
/// <param name="ApiKey"><see langword="null" /> for backends that need no key, such as a local Ollama instance.</param>
/// <param name="Temperature"><see langword="null" /> to omit it from the request and use the model's default.</param>
/// <param name="TopP"><see langword="null" /> to omit it from the request and use the model's default.</param>
public sealed record GeneratorOptions(
    GeneratorBackend Backend,
    string Model,
    Uri? BaseUrl,
    string? ApiKey,
    float? Temperature,
    float? TopP
)
{
    /// <summary>Default endpoint for <see cref="GeneratorBackend.OpenAi" />.</summary>
    public static Uri OpenAiEndpoint { get; } = new("https://api.openai.com/v1");

    /// <summary>Default endpoint for a local <see cref="GeneratorBackend.Ollama" /> instance.</summary>
    public static Uri OllamaEndpoint { get; } = new("http://localhost:11434/v1");

    /// <summary>Gets <see cref="BaseUrl" /> if set, otherwise the default endpoint for <see cref="Backend" />.</summary>
    public Uri ResolvedEndpoint =>
        BaseUrl
        ?? Backend switch
        {
            GeneratorBackend.OpenAi => OpenAiEndpoint,
            GeneratorBackend.Ollama => OllamaEndpoint,
            _ => OpenAiEndpoint,
        };
}
