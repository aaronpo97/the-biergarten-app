namespace Biergarten.Pipeline.Infrastructure.Options;

/// <summary>The backend that generates the content.</summary>
public enum GeneratorBackend
{
    /// <summary>Content from a hash of the inputs, with no model and no network.</summary>
    Mock,

    /// <summary>
    ///     The OpenAI API, or a compatible endpoint from <see cref="GeneratorOptions.BaseUrl" />.
    /// </summary>
    OpenAi,

    /// <summary>A local Ollama instance.</summary>
    Ollama,
}
