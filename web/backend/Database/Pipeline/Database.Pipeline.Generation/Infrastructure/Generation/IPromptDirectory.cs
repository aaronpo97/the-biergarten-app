namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Loads prompt text by name, for use as LLM system prompts.</summary>
public interface IPromptDirectory
{
    /// <returns>The prompt's full text.</returns>
    /// <exception cref="FileNotFoundException">Thrown when no prompt file exists for <paramref name="name" />.</exception>
    string Load(string name);
}
