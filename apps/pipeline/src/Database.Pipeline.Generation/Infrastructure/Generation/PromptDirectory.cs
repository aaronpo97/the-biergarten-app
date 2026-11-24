namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Loads prompt Markdown files from a directory on disk, caching each file's contents after first load.</summary>
public sealed class PromptDirectory : IPromptDirectory
{
    /// <summary>Name of the brewery generation prompt, to pass to <see cref="Load" />.</summary>
    public const string BreweryGeneration = "BREWERY_GENERATION";

    /// <summary>Name of the beer generation prompt, to pass to <see cref="Load" />.</summary>
    public const string BeerGeneration = "BEER_GENERATION";

    /// <summary>Name of the user generation prompt, to pass to <see cref="Load" />.</summary>
    public const string UserGeneration = "USER_GENERATION";
    private readonly Dictionary<string, string> _cache = [];
    private readonly string _directory;

    /// <exception cref="DirectoryNotFoundException">Thrown when <paramref name="directory" /> does not exist.</exception>
    public PromptDirectory(string directory)
    {
        if (Directory.Exists(directory) is false)
            throw new DirectoryNotFoundException($"Prompt directory not found: '{directory}'");
        _directory = directory;
    }

    /// <summary>Loads the file <c>{name}.md</c> from the configured directory.</summary>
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
