using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     Generates brewery and user content with an <see cref="IChatClient" />, constraining
///     responses to a JSON schema and retrying with the model's own invalid output fed back as
///     correction context.
/// </summary>
public sealed partial class ChatClientDataGenerator(
    IChatClient chatClient,
    IPromptDirectory prompts,
    GeneratorOptions options,
    ILogger<ChatClientDataGenerator> logger
) : IDataGenerator
{
    /// <summary>Number of generation attempts before <see cref="GenerateAsync{T}" /> gives up and throws.</summary>
    private const int MaxAttempts = 3;
    private static readonly JsonElement BrewerySchema = AIJsonUtilities.CreateJsonSchema(
        typeof(GeneratedBrewery)
    );
    private static readonly JsonElement UserSchema = AIJsonUtilities.CreateJsonSchema(
        typeof(GeneratedUser)
    );

    /// <inheritdoc />
    public string ModelName => options.Model;

    /// <inheritdoc />
    public string BreweryPromptVersion =>
        HashPrompt(prompts.Load(PromptDirectory.BreweryGeneration));

    /// <inheritdoc />
    public string UserPromptVersion => HashPrompt(prompts.Load(PromptDirectory.UserGeneration));

    /// <inheritdoc />
    public Task<GeneratedBrewery> GenerateBreweryAsync(
        EnrichedCity city,
        CancellationToken cancellationToken = default
    )
    {
        string systemPrompt = prompts.Load(PromptDirectory.BreweryGeneration);
        string userPrompt = BuildBreweryPrompt(city);
        return GenerateAsync<GeneratedBrewery>(
            systemPrompt,
            userPrompt,
            BrewerySchema,
            "brewery",
            GenerationValidation.ValidateBrewery,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<GeneratedUser> GenerateUserAsync(
        EnrichedCity city,
        UserPersona persona,
        SampledName name,
        CancellationToken cancellationToken = default
    )
    {
        string systemPrompt = prompts.Load(PromptDirectory.UserGeneration);
        string userPrompt = BuildUserPrompt(city, persona, name);
        return GenerateAsync<GeneratedUser>(
            systemPrompt,
            userPrompt,
            UserSchema,
            "user",
            GenerationValidation.ValidateUser,
            cancellationToken
        );
    }

    private static string BuildBreweryPrompt(EnrichedCity city)
    {
        string context = GenerationValidation.PrepareRegionContext(city.RegionContext);
        return $"""
            ## CITY:
            {city.City.CityName}
            ## COUNTRY:
            {city.City.Country}
            ## LOCAL LANGUAGE CODES:
            {string.Join(", ", city.City.LocalLanguages)}
            ## CONTEXT:
            {context}
            """;
    }

    private static string BuildUserPrompt(
        EnrichedCity city,
        UserPersona persona,
        SampledName name
    ) =>
        $"""
            ## NAME:
            {name.FirstName} {name.LastName}
            ## GENDER:
            {name.Gender}
            ## CITY:
            {city.City.CityName}
            ## COUNTRY:
            {city.City.Country}
            ## PERSONA:
            {persona.Name}
            ## PERSONA DESCRIPTION:
            {persona.Description}
            ## STYLE AFFINITIES:
            {string.Join(", ", persona.StyleAffinities)}
            """;

    private async Task<T> GenerateAsync<T>(
        string systemPrompt,
        string userPrompt,
        JsonElement schema,
        string schemaName,
        Validator<T> validate,
        CancellationToken cancellationToken
    )
        where T : class
    {
        ChatOptions chatOptions = new()
        {
            Temperature = options.Temperature,
            TopP = options.TopP,
            ResponseFormat = ChatResponseFormat.ForJsonSchema(
                schema,
                schemaName,
                $"A generated {schemaName} payload."
            ),
        };
        List<ChatMessage> messages =
        [
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userPrompt),
        ];
        StringBuilder failures = new();

        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ChatResponse response = await chatClient.GetResponseAsync(
                messages,
                chatOptions,
                cancellationToken
            );
            string raw = response.Text ?? string.Empty;
            string? error = validate(raw, out T? value);
            if (error is null && value is not null)
                return value;

            LogInvalidOutput(attempt, MaxAttempts, schemaName, error);
            failures.AppendLine($"attempt {attempt}: {error}");
            if (attempt == MaxAttempts)
                break;

            messages.Add(new ChatMessage(ChatRole.Assistant, raw));
            messages.Add(
                new ChatMessage(
                    ChatRole.User,
                    $"That response was rejected: {error}. Return only the corrected JSON object, "
                        + "with no surrounding prose or code fences."
                )
            );
        }

        throw new InvalidOperationException(
            $"Failed to generate a valid {schemaName} payload after {MaxAttempts} attempts. "
                + failures.ToString().TrimEnd()
        );
    }

    private static string HashPrompt(string prompt) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(prompt)))[..12];

    private delegate string? Validator<T>(string raw, out T? value);

    [LoggerMessage(
        LogLevel.Warning,
        "Attempt {Attempt} of {MaxAttempts} produced invalid {SchemaName} output: {Error}"
    )]
    private partial void LogInvalidOutput(
        int attempt,
        int maxAttempts,
        string schemaName,
        string? error
    );
}
