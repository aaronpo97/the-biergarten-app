namespace Biergarten.Pipeline.Infrastructure.Options;

public sealed record GeneratorOptions(
    GeneratorBackend Backend,
    string Model,
    Uri? BaseUrl,
    string? ApiKey,
    float Temperature,
    float TopP
)
{
    public static Uri OpenAiEndpoint { get; } = new("https://api.openai.com/v1");
    public static Uri OllamaEndpoint { get; } = new("http://localhost:11434/v1");
    public Uri ResolvedEndpoint =>
        BaseUrl
        ?? Backend switch
        {
            GeneratorBackend.OpenAi => OpenAiEndpoint,
            GeneratorBackend.Ollama => OllamaEndpoint,
            _ => OpenAiEndpoint,
        };
}
