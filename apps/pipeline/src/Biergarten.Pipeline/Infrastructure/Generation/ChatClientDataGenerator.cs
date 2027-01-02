using System.Globalization;
using System.Text;
using System.Text.Json;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates brewery, user and beer content with an <see cref="IChatClient" />.</summary>
/// <remarks>
///     A JSON schema sets the shape of each response. If a response is invalid, the next attempt
///     sends it back to the model with the error.
/// </remarks>
public sealed partial class ChatClientDataGenerator(
    IChatClient chatClient,
    IPromptDirectory prompts,
    GeneratorOptions options,
    ILogger<ChatClientDataGenerator> logger
) : IDataGenerator
{
    /// <summary>The number of attempts before <see cref="GenerateAsync{T}" /> throws.</summary>
    private const int MaxAttempts = 3;
    private static readonly JsonElement BrewerySchema = AIJsonUtilities.CreateJsonSchema(
        typeof(GeneratedBrewery)
    );
    private static readonly JsonElement BeerSchema = AIJsonUtilities.CreateJsonSchema(
        typeof(GeneratedBeer)
    );
    private static readonly JsonElement UserSchema = AIJsonUtilities.CreateJsonSchema(
        typeof(GeneratedUser)
    );

    /// <inheritdoc />
    public string ModelName => options.Model;

    /// <inheritdoc />
    public string BrewerySystemPrompt => prompts.Load(PromptDirectory.BreweryGeneration);

    /// <inheritdoc />
    public string UserSystemPrompt => prompts.Load(PromptDirectory.UserGeneration);

    /// <inheritdoc />
    public string BeerSystemPrompt => prompts.Load(PromptDirectory.BeerGeneration);

    /// <inheritdoc />
    public GenerationCall<GeneratedBeer> PrepareBeer(
        ExportedBrewery brewery,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames
    ) =>
        Prepare<GeneratedBeer>(
            BeerSystemPrompt,
            BuildBeerPrompt(brewery, style, usedNames),
            BeerSchema,
            "beer",
            (string raw, out GeneratedBeer? value) =>
                GenerationValidation.ValidateBeer(raw, style, usedNames, out value)
        );

    /// <inheritdoc />
    public GenerationCall<GeneratedBrewery> PrepareBrewery(EnrichedCity city, BreweryBrief brief) =>
        Prepare<GeneratedBrewery>(
            BrewerySystemPrompt,
            BuildBreweryPrompt(city, brief),
            BrewerySchema,
            "brewery",
            GenerationValidation.ValidateBrewery
        );

    /// <inheritdoc />
    public GenerationCall<GeneratedUser> PrepareUser(
        City city,
        UserPersona persona,
        SampledName name
    ) =>
        Prepare<GeneratedUser>(
            UserSystemPrompt,
            BuildUserPrompt(city, persona, name),
            UserSchema,
            "user",
            GenerationValidation.ValidateUser
        );

    private GenerationCall<T> Prepare<T>(
        string systemPrompt,
        string userPrompt,
        JsonElement schema,
        string schemaName,
        Validator<T> validate
    )
        where T : class =>
        new(
            userPrompt,
            cancellationToken =>
                GenerateAsync(
                    systemPrompt,
                    userPrompt,
                    schema,
                    schemaName,
                    validate,
                    cancellationToken
                )
        );

    private static string BuildBeerPrompt(
        ExportedBrewery brewery,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames
    ) =>
        $"""
            ## BREWERY:
            {brewery.Brewery.NameEn}
            ## BREWERY DESCRIPTION:
            {GenerationValidation.PrepareRegionContext(brewery.Brewery.DescriptionEn)}
            ## CITY:
            {brewery.City.CityName}
            ## COUNTRY:
            {brewery.City.Country}
            ## STYLE:
            {style.StyleName}
            ## STYLE DESCRIPTION:
            {style.Description}
            ## STYLE ABV RANGE:
            {FormatRange(style.MinAbv, style.MaxAbv)}
            ## STYLE IBU RANGE:
            {FormatRange(style.MinIbu, style.MaxIbu)}
            ## NAMES ALREADY USED:
            {(usedNames.Count == 0 ? "none" : string.Join("\n", usedNames))}
            """;

    /// <summary>
    ///     Formats a range with the invariant culture, because a decimal comma makes the prompt and
    ///     the JSON reply incorrect.
    /// </summary>
    private static string FormatRange<T>(T? min, T? max)
        where T : struct, IFormattable =>
        $"{(min is { } low ? low.ToString(null, CultureInfo.InvariantCulture) : "no minimum")} to "
        + $"{(max is { } high ? high.ToString(null, CultureInfo.InvariantCulture) : "no maximum")}";

    private static string BuildBreweryPrompt(EnrichedCity city, BreweryBrief brief)
    {
        int share = GenerationValidation.ContextShare(city.Context.Count);
        string context = string.Join(
            "\n\n",
            city.Context.Select(
                (extract, index) =>
                    $"[{index + 1}] {extract.Source.Ieee}\n"
                    + GenerationValidation.PrepareRegionContext(extract.Text, share)
            )
        );
        return $"""
            ## CITY:
            {city.City.CityName}
            ## COUNTRY:
            {city.City.Country}
            ## LOCAL LANGUAGE CODES:
            {string.Join(", ", city.City.LocalLanguages)}
            ## OPENING:
            {brief.Opening}
            ## BUILDING DETAIL:
            {brief.BuildingDetail}
            ## ENDING PLACE:
            {brief.EndingPlace}
            ## BREWING METHOD:
            {brief.BrewingMethod}
            ## FOUNDED:
            {brief.FoundedYear}
            ## BREWERY TYPE:
            {brief.BreweryType}
            ## CONTEXT:
            {context}
            """;
    }

    private static string BuildUserPrompt(City city, UserPersona persona, SampledName name) =>
        $"""
            ## NAME:
            {name.FirstName} {name.LastName}
            ## GENDER:
            {name.Gender}
            ## CITY:
            {city.CityName}
            ## COUNTRY:
            {city.Country}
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
            ChatResponse response;
            try
            {
                response = await chatClient.GetResponseAsync(
                    messages,
                    chatOptions,
                    cancellationToken
                );
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                throw new GenerationEndpointException(schemaName, options.Model, exception);
            }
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
