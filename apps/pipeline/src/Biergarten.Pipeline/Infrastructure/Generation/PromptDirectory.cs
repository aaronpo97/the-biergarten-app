namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Loads prompt Markdown files from a folder and caches the text of each file.</summary>
public sealed class PromptDirectory : IPromptDirectory
{
    /// <summary>The name of the prompt for brewery content.</summary>
    public const string BreweryGeneration = "BREWERY_GENERATION";

    /// <summary>The name of the prompt for beer content.</summary>
    public const string BeerGeneration = "BEER_GENERATION";

    /// <summary>The name of the prompt for user content.</summary>
    public const string UserGeneration = "USER_GENERATION";
    private readonly Dictionary<string, string> _cache = [];
    private readonly string _directory;

    /// <exception cref="DirectoryNotFoundException">
    ///     Thrown when <paramref name="directory" /> does not exist.
    /// </exception>
    public PromptDirectory(string directory)
    {
        if (Directory.Exists(directory) is false)
            throw new DirectoryNotFoundException($"Prompt directory not found: '{directory}'");
        _directory = directory;
    }

    /// <summary>Loads the file <c>{name}.md</c> from the folder.</summary>
    /// <inheritdoc />
    public string Load(string name)
    {
        if (_cache.TryGetValue(name, out string? cached))
            return cached;
        string path = Path.Combine(_directory, $"{name}.md");
        if (File.Exists(path) is false)
            throw new FileNotFoundException($"Prompt file not found: '{path}'", path);
        string text = File.ReadAllText(path);
        _cache[name] = text;
        return text;
    }
}
