namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>Which backend <see cref="GeneratorOptions" /> and dependency injection wire up for content generation.</summary>
public enum GeneratorBackend
{
    /// <summary>Deterministic, offline content generation with no model or network access.</summary>
    Mock,

    /// <summary>OpenAI's hosted API, or any OpenAI-compatible endpoint set via <see cref="GeneratorOptions.BaseUrl" />.</summary>
    OpenAi,

    /// <summary>A local Ollama instance.</summary>
    Ollama,
}
