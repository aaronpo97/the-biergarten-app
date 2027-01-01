namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>The settings of the content generator.</summary>
/// <param name="BaseUrl">
///     The endpoint of the backend. The value <see langword="null" /> means the default endpoint in
///     <see cref="ResolvedEndpoint" />.
/// </param>
/// <param name="ApiKey">
///     The API key. The value is <see langword="null" /> for a backend that needs no key, such as a
///     local Ollama instance.
/// </param>
/// <param name="Temperature">
///     The value <see langword="null" /> leaves the setting out of the request, so that the model
///     uses its default.
/// </param>
/// <param name="TopP">
///     The value <see langword="null" /> leaves the setting out of the request, so that the model
///     uses its default.
/// </param>
public sealed record GeneratorOptions(
    GeneratorBackend Backend,
    string Model,
    Uri? BaseUrl,
    string? ApiKey,
    float? Temperature,
    float? TopP
)
{
    /// <summary>Gets the default endpoint of <see cref="GeneratorBackend.OpenAi" />.</summary>
    public static Uri OpenAiEndpoint { get; } = new("https://api.openai.com/v1");

    /// <summary>
    ///     Gets the default endpoint of a local <see cref="GeneratorBackend.Ollama" /> instance.
    /// </summary>
    public static Uri OllamaEndpoint { get; } = new("http://localhost:11434/v1");

    /// <summary>
    ///     Gets <see cref="BaseUrl" />, or the default endpoint of <see cref="Backend" /> if that
    ///     value is <see langword="null" />.
    /// </summary>
    public Uri ResolvedEndpoint =>
        BaseUrl
        ?? Backend switch
        {
            GeneratorBackend.OpenAi => OpenAiEndpoint,
            GeneratorBackend.Ollama => OllamaEndpoint,
            _ => OpenAiEndpoint,
        };
}
