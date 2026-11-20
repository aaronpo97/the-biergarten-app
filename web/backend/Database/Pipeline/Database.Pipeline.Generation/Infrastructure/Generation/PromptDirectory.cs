namespace Biergarten.Pipeline.Infrastructure.Generation;

public sealed class PromptDirectory : IPromptDirectory
{
    public const string BreweryGeneration = "BREWERY_GENERATION";
    public const string UserGeneration = "USER_GENERATION";
    private readonly Dictionary<string, string> _cache = [];
    private readonly string _directory;

    public PromptDirectory(string directory)
    {
        if (Directory.Exists(directory) is false)
            throw new DirectoryNotFoundException($"Prompt directory not found: '{directory}'");
        this._directory = directory;
    }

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
