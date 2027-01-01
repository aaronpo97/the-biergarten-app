using System.CommandLine;
using Biergarten.Pipeline.Infrastructure.Options;

namespace Biergarten.Pipeline.Infrastructure.Cli;

/// <summary>
///     Defines the command-line options of the pipeline and converts a parsed command line to
///     <see cref="ApplicationOptions" />.
/// </summary>
public static class PipelineCommand
{
    private const string ApiKeyVariable = "OPENAI_API_KEY";
    public static Option<bool> Mocked { get; } =
        new("--mocked")
        {
            Description = "Generate from fixed phrase catalogs. No model, no network.",
        };
    public static Option<bool> OpenAi { get; } =
        new("--openai")
        {
            Description =
                $"Generate via the OpenAI API. Requires the {ApiKeyVariable} environment variable.",
        };
    public static Option<bool> Ollama { get; } =
        new("--ollama")
        {
            Description =
                "Generate via a local OpenAI-compatible endpoint (Ollama, llama-server, "
                + "LM Studio, vLLM). No API key needed.",
        };
    public static Option<string> Model { get; } =
        new("--model", "-m")
        {
            Description = "Model id, for example gpt-4o-mini or llama3.1.",
            DefaultValueFactory = _ => "gpt-4o-mini",
        };
    public static Option<Uri?> BaseUrl { get; } =
        new("--base-url")
        {
            Description =
                "Overrides the backend's default endpoint. Use this to reach llama-server, "
                + "LM Studio, or vLLM.",
            // System.CommandLine 2.0.14 has no converter for Uri?.
            CustomParser = result =>
                result.Tokens.Count == 0 ? null : new Uri(result.Tokens[0].Value, UriKind.Absolute),
        };
    public static Option<string> PromptDirectory { get; } =
        new("--prompt-dir")
        {
            Description =
                "Directory holding the named prompt files. Required unless --mocked is set.",
            DefaultValueFactory = _ => Path.Combine("Infrastructure", "Generation", "prompts"),
        };
    public static Option<int> LocationCount { get; } =
        new("--location-count")
        {
            Description =
                "How many cities to sample. One brewery and one user are generated per city.",
            DefaultValueFactory = _ => 10,
        };
    public static Option<int> BeersPerBrewery { get; } =
        new("--beers-per-brewery")
        {
            Description = "How many beers to generate for each brewery, each in a different style.",
            DefaultValueFactory = _ => PipelineOptions.DefaultBeersPerBrewery,
        };
    public static Option<int?> Seed { get; } =
        new("--seed")
        {
            Description =
                "Seeds every random choice, making the run reproducible. Omit for a different "
                + "sample each time.",
        };

    /// <summary>Gets the option for the sampling temperature.</summary>
    /// <remarks>
    ///     The request contains the value only if the user sets it. Reasoning models (gpt-5,
    ///     o-series) reject a temperature that is not the default with HTTP 400.
    /// </remarks>
    public static Option<float?> Temperature { get; } =
        new("--temperature")
        {
            Description =
                "Sampling temperature, 0 or more. Higher is more random. Omit to use the model's "
                + "default.",
        };

    /// <summary>Gets the option for the nucleus sampling limit.</summary>
    /// <remarks>
    ///     The request contains the value only if the user sets it. Reasoning models (gpt-5,
    ///     o-series) reject this setting with HTTP 400.
    /// </remarks>
    public static Option<float?> TopP { get; } =
        new("--top-p")
        {
            Description = "Nucleus sampling cutoff in (0, 1]. Omit to use the model's default.",
        };
    public static Option<bool> Truncate { get; } =
        new("--truncate")
        {
            Description =
                "Clear the Pipeline tables before writing. Off by default so an accidental run "
                + "cannot discard an expensive generation.",
        };
    public static Option<string?> ConnectionString { get; } =
        new("--connection-string")
        {
            Description =
                "Pipeline database connection string. Falls back to DB_CONNECTION_STRING, then to "
                + "DB_SERVER/DB_NAME/DB_USER/DB_PASSWORD.",
        };
    public static Option<bool> SkipAvatarUpload { get; } =
        new("--skip-avatar-upload")
        {
            Description =
                "Skip uploading generated avatar images to object storage. For environments with "
                + "no SeaweedFS instance, such as CI.",
        };

    /// <summary>Builds the root command with all its options.</summary>
    public static RootCommand Create() =>
        new("Generates Biergarten seed data into the pipeline database.")
        {
            Mocked,
            OpenAi,
            Ollama,
            Model,
            BaseUrl,
            PromptDirectory,
            LocationCount,
            BeersPerBrewery,
            Seed,
            Temperature,
            TopP,
            Truncate,
            ConnectionString,
            SkipAvatarUpload,
        };

    /// <summary>
    ///     Validates a parsed command line and converts it to <see cref="ApplicationOptions" />.
    /// </summary>
    /// <remarks>
    ///     The user must set only one of <see cref="Mocked" />, <see cref="OpenAi" /> and
    ///     <see cref="Ollama" />. <see cref="OpenAi" /> also requires the <c>OPENAI_API_KEY</c>
    ///     environment variable.
    /// </remarks>
    /// <returns>
    ///     The options, or <see langword="null" /> with an error message for the first invalid
    ///     value.
    /// </returns>
    public static (ApplicationOptions? Options, string? Error) Bind(ParseResult parseResult)
    {
        bool mocked = parseResult.GetValue(Mocked);
        bool openAi = parseResult.GetValue(OpenAi);
        bool ollama = parseResult.GetValue(Ollama);
        int selected = (mocked ? 1 : 0) + (openAi ? 1 : 0) + (ollama ? 1 : 0);
        if (selected > 1)
            return (null, "--mocked, --openai, and --ollama are mutually exclusive");
        if (selected == 0)
            return (null, "exactly one of --mocked, --openai, or --ollama must be specified");

        GeneratorBackend backend =
            mocked ? GeneratorBackend.Mock
            : openAi ? GeneratorBackend.OpenAi
            : GeneratorBackend.Ollama;

        string? apiKey = null;
        if (backend == GeneratorBackend.OpenAi)
        {
            apiKey = Environment.GetEnvironmentVariable(ApiKeyVariable);
            if (string.IsNullOrWhiteSpace(apiKey))
                return (
                    null,
                    $"the {ApiKeyVariable} environment variable must be set when using --openai"
                );
        }

        string promptDirectory =
            parseResult.GetValue(PromptDirectory)
            ?? Path.Combine("Infrastructure", "Generation", "prompts");
        if (backend != GeneratorBackend.Mock && Directory.Exists(promptDirectory) is false)
            return (null, $"--prompt-dir '{promptDirectory}' does not exist");

        int locationCount = parseResult.GetValue(LocationCount);
        if (locationCount < 1)
            return (null, "--location-count must be at least 1");

        int beersPerBrewery = parseResult.GetValue(BeersPerBrewery);
        if (beersPerBrewery < 1)
            return (null, "--beers-per-brewery must be at least 1");

        float? temperature = parseResult.GetValue(Temperature);
        if (temperature is < 0)
            return (null, "--temperature must be 0 or more");

        float? topP = parseResult.GetValue(TopP);
        if (topP is <= 0 or > 1)
            return (null, "--top-p must be in (0, 1]");

        return (
            new ApplicationOptions(
                new GeneratorOptions(
                    backend,
                    parseResult.GetValue(Model) ?? "gpt-4o-mini",
                    parseResult.GetValue(BaseUrl),
                    apiKey,
                    temperature,
                    topP
                ),
                new PipelineOptions(
                    promptDirectory,
                    locationCount,
                    parseResult.GetValue(Seed),
                    parseResult.GetValue(Truncate),
                    parseResult.GetValue(SkipAvatarUpload),
                    beersPerBrewery
                )
            ),
            null
        );
    }
}
