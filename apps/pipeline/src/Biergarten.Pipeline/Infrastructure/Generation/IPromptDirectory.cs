namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Loads the text of system prompts by name.</summary>
public interface IPromptDirectory
{
    /// <returns>The full text of the prompt.</returns>
    /// <exception cref="FileNotFoundException">
    ///     Thrown when there is no prompt file with this name.
    /// </exception>
    string Load(string name);
}
