using System.Globalization;
using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.Generation;
using Biergarten.Pipeline.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;

namespace Biergarten.Pipeline.Tests.Infrastructure.Generation;

public class ChatClientDataGeneratorTests
{
    private const string ValidBrewery = """
        {"name_en":"Harbourwall Brewing","description_en":"The fog comes in.",
         "name_local":"Brasserie du Port","description_local":"La brume arrive."}
        """;

    private const string ValidUser = """
        {"username":"marie_saison","bio":"I drink saisons.","activity_weight":0.62}
        """;

    private static readonly EnrichedCity Montreal = new(
        new City(
            "Montréal",
            "Quebec",
            "CA-QC",
            "Canada",
            "CA",
            -73.5673,
            45.5017,
            ["fr", "en"],
            PostalCodeSpec.Empty,
            [TestSources.Article(), TestSources.Article("Beer in Canada", revisionId: 1002)],
            [TestSources.GeoNames]
        ),
        [
            new SourceExtract(TestSources.Article(), "Brewing   is old."),
            new SourceExtract(
                TestSources.Article("Beer in Canada", revisionId: 1002),
                "Quebec brews a lot."
            ),
        ]
    );

    private static readonly BreweryBrief Brief = new(
        "a sound from the street",
        "a staircase",
        "the side door",
        "open fermentation",
        1998,
        "Brewpub"
    );

    private static readonly UserPersona Persona = new(
        "Hophead Explorer",
        "Chases the newest hops.",
        ["American IPA", "Double IPA"]
    );

    private static readonly SampledName SampledName = new("Marie", "Tremblay", "F");

    private static ChatClientDataGenerator Create(
        IChatClient client,
        float? temperature = 0.8f,
        float? topP = 0.9f
    ) =>
        new(
            client,
            new StubPromptDirectory(),
            new GeneratorOptions(
                GeneratorBackend.Ollama,
                "llama3.1",
                null,
                null,
                temperature,
                topP
            ),
            NullLogger<ChatClientDataGenerator>.Instance
        );

    [Fact]
    public async Task PrepareBrewery_ReturnsTheParsedPayload()
    {
        GeneratedBrewery brewery = await Create(new StubChatClient(ValidBrewery))
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        brewery.NameLocal.Should().Be("Brasserie du Port");
    }

    [Fact]
    public async Task PrepareBrewery_ComposesThePromptAgainstTheDocumentedHeadings()
    {
        StubChatClient client = new(ValidBrewery);

        await Create(client)
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        IList<ChatMessage> conversation = client.Conversations[0];
        conversation[0].Role.Should().Be(ChatRole.System);
        conversation[0].Text.Should().Be("SYSTEM PROMPT FOR BREWERY_GENERATION");

        string userPrompt = conversation[1].Text!;
        userPrompt.Should().Contain("## CITY:").And.Contain("Montréal");
        userPrompt.Should().Contain("## COUNTRY:").And.Contain("Canada");
        userPrompt.Should().Contain("## LOCAL LANGUAGE CODES:").And.Contain("fr, en");
        userPrompt.Should().Contain("## OPENING:\na sound from the street");
        userPrompt.Should().Contain("## BUILDING DETAIL:\na staircase");
        userPrompt.Should().Contain("## ENDING PLACE:\nthe side door");
        userPrompt.Should().Contain("## BREWING METHOD:\nopen fermentation");
        userPrompt.Should().Contain("## FOUNDED:\n1998");
        userPrompt.Should().Contain("## BREWERY TYPE:\nBrewpub");
        userPrompt.Should().Contain("## CONTEXT:");

        userPrompt
            .Should()
            .Contain($"[1] {TestSources.Article().Ieee}\nBrewing is old.")
            .And.Contain(
                $"[2] {TestSources.Article("Beer in Canada", revisionId: 1002).Ieee}\nQuebec brews a lot."
            );
    }

    [Fact]
    public async Task PrepareBrewery_CapsEachSourceOnItsOwn()
    {
        string longText = string.Join(' ', Enumerable.Repeat("word", 1000));
        EnrichedCity city = Montreal with
        {
            Context =
            [
                new SourceExtract(TestSources.Article(), longText),
                new SourceExtract(
                    TestSources.Article("Beer in Canada", revisionId: 1002),
                    "Quebec brews a lot."
                ),
            ],
        };
        StubChatClient client = new(ValidBrewery);

        await Create(client)
            .PrepareBrewery(city, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        string userPrompt = client.Conversations[0][1].Text!;
        userPrompt.Should().Contain("...").And.Contain("Quebec brews a lot.");
    }

    [Fact]
    public async Task PrepareBrewery_KeepsAllSourcesInsideTheTotalContextBudget()
    {
        Citation[] sources =
        [
            .. Enumerable
                .Range(0, 5)
                .Select(index => TestSources.Article($"Article {index}", revisionId: 1001 + index)),
        ];
        EnrichedCity city = Montreal with
        {
            Context =
            [
                .. sources.Select(
                    (source, index) =>
                        new SourceExtract(
                            source,
                            $"marker{index} " + string.Join(' ', Enumerable.Repeat("word", 1000))
                        )
                ),
            ],
        };
        StubChatClient client = new(ValidBrewery);

        await Create(client)
            .PrepareBrewery(city, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        string userPrompt = client.Conversations[0][1].Text!;
        string context = userPrompt[
            (userPrompt.IndexOf("## CONTEXT:", StringComparison.Ordinal))..
        ];
        string extracts = string.Concat(
            context.Split('\n').Where(line => line.StartsWith("marker", StringComparison.Ordinal))
        );
        int ellipsisPerSource = "...".Length;
        extracts
            .Length.Should()
            .BeLessThanOrEqualTo(
                GenerationValidation.DefaultMaxTotalContextChars
                    + sources.Length * ellipsisPerSource
            );
        for (int index = 0; index < sources.Length; index++)
            context.Should().Contain($"marker{index} ");
    }

    [Fact]
    public async Task PrepareUser_ComposesThePromptAgainstTheDocumentedHeadings()
    {
        StubChatClient client = new(ValidUser);

        await Create(client)
            .PrepareUser(Montreal.City, Persona, SampledName)
            .RunAsync(TestContext.Current.CancellationToken);

        string userPrompt = client.Conversations[0][1].Text!;
        userPrompt.Should().Contain("## NAME:").And.Contain("Marie Tremblay");
        userPrompt.Should().Contain("## GENDER:").And.Contain("F");
        userPrompt.Should().Contain("## PERSONA:").And.Contain("Hophead Explorer");
        userPrompt.Should().Contain("## PERSONA DESCRIPTION:");
        userPrompt.Should().Contain("## STYLE AFFINITIES:").And.Contain("American IPA, Double IPA");
    }

    [Fact]
    public async Task PrepareBrewery_RequestsSchemaConstrainedOutput()
    {
        StubChatClient client = new(ValidBrewery);

        await Create(client)
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        ChatOptions options = client.OptionsSeen[0]!;
        options.Temperature.Should().Be(0.8f);
        options.TopP.Should().Be(0.9f);
        options.ResponseFormat.Should().BeOfType<ChatResponseFormatJson>();
    }

    [Fact]
    public async Task PrepareBrewery_WithoutSamplingOptions_OmitsThemFromTheRequest()
    {
        StubChatClient client = new(ValidBrewery);

        await Create(client, temperature: null, topP: null)
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        ChatOptions options = client.OptionsSeen[0]!;
        options.Temperature.Should().BeNull();
        options.TopP.Should().BeNull();
    }

    [Fact]
    public async Task PrepareBrewery_WhenTheEndpointThrows_ThrowsAGenerationEndpointException()
    {
        HttpRequestException cause = new("HTTP 400 unsupported_parameter top_p");

        GenerationEndpointException exception =
            await Assert.ThrowsAsync<GenerationEndpointException>(() =>
                Create(new ThrowingChatClient(cause))
                    .PrepareBrewery(Montreal, Brief)
                    .RunAsync(TestContext.Current.CancellationToken)
            );

        exception.InnerException.Should().BeSameAs(cause);
        exception.SchemaName.Should().Be("brewery");
        exception.Model.Should().Be("llama3.1");
        exception.Message.Should().Contain("top_p");
    }

    [Fact]
    public async Task PrepareBrewery_WhenCancelled_DoesNotWrapTheCancellation()
    {
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            Create(new ThrowingChatClient(new OperationCanceledException()))
                .PrepareBrewery(Montreal, Brief)
                .RunAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task PrepareBrewery_WithInvalidFirstResponse_RetriesWithTheFailureAsFeedback()
    {
        StubChatClient client = new("""{"name_en":"only one key"}""", ValidBrewery);

        GeneratedBrewery brewery = await Create(client)
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        client.Conversations.Should().HaveCount(2);

        IList<ChatMessage> retry = client.Conversations[1];
        retry.Should().HaveCount(4);
        retry[2].Role.Should().Be(ChatRole.Assistant);
        retry[3].Text.Should().Contain("exactly four keys");
    }

    [Fact]
    public async Task PrepareBrewery_AfterThreeFailures_Throws()
    {
        StubChatClient client = new("not json at all");

        Exception exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Create(client)
                .PrepareBrewery(Montreal, Brief)
                .RunAsync(TestContext.Current.CancellationToken)
        );

        client.Conversations.Should().HaveCount(3);
        exception.Message.Should().Contain("after 3 attempts");
        exception.Message.Should().Contain("missing opening brace");
    }

    [Fact]
    public async Task PrepareUser_WhenActivityWeightIsOutOfRange_Retries()
    {
        StubChatClient client = new(
            """{"username":"u","bio":"b","activity_weight":4.2}""",
            ValidUser
        );

        GeneratedUser user = await Create(client)
            .PrepareUser(Montreal.City, Persona, SampledName)
            .RunAsync(TestContext.Current.CancellationToken);

        user.ActivityWeight.Should().Be(0.62);
        client.Conversations[1][3].Text.Should().Contain("activity_weight must be between 0 and 1");
    }

    [Fact]
    public async Task PrepareBrewery_ToleratesAProsePreamble()
    {
        StubChatClient client = new("Sure! Here is the JSON:\n```json\n" + ValidBrewery);

        GeneratedBrewery brewery = await Create(client)
            .PrepareBrewery(Montreal, Brief)
            .RunAsync(TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        client.Conversations.Should().HaveCount(1);
    }

    private const string ValidBeer = """
        {"name":"Salt Spray Gose","description":"Tart and briny.","abv":4.5,"ibu":8}
        """;

    private static readonly BeerStyle Gose = new(
        "Gose",
        "A sour, salty wheat beer.",
        null,
        4.2m,
        4.8m,
        5,
        15
    );

    private static readonly ExportedBrewery Harbourwall = new(
        1,
        Montreal.City,
        new GeneratedBrewery("Harbourwall Brewing", "The fog comes in.", "Brasserie", "La brume.")
    );

    [Fact]
    public async Task PrepareBeer_ReturnsTheParsedPayload()
    {
        GeneratedBeer beer = await Create(new StubChatClient(ValidBeer))
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        beer.Name.Should().Be("Salt Spray Gose");
        beer.Abv.Should().Be(4.5m);
        beer.Ibu.Should().Be(8);
    }

    [Fact]
    public async Task PrepareBeer_ComposesThePromptAgainstTheDocumentedHeadings()
    {
        StubChatClient client = new(ValidBeer);

        await Create(client)
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        IList<ChatMessage> conversation = client.Conversations[0];
        conversation[0].Text.Should().Be("SYSTEM PROMPT FOR BEER_GENERATION");

        string userPrompt = conversation[1].Text!;
        userPrompt.Should().Contain("## BREWERY:").And.Contain("Harbourwall Brewing");
        userPrompt.Should().Contain("## BREWERY DESCRIPTION:").And.Contain("The fog comes in.");
        userPrompt.Should().Contain("## CITY:").And.Contain("Montréal");
        userPrompt.Should().Contain("## COUNTRY:").And.Contain("Canada");
        userPrompt.Should().Contain("## STYLE:").And.Contain("Gose");
        userPrompt
            .Should()
            .Contain("## STYLE DESCRIPTION:")
            .And.Contain("A sour, salty wheat beer.");
        userPrompt.Should().Contain("## STYLE ABV RANGE:").And.Contain("4.2 to 4.8");
        userPrompt.Should().Contain("## STYLE IBU RANGE:").And.Contain("5 to 15");
        userPrompt.Should().Contain("## NAMES ALREADY USED:\nnone");
    }

    [Fact]
    public async Task PrepareBeer_UnderACommaDecimalCulture_StillWritesDotDecimals()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            StubChatClient client = new(ValidBeer);

            await Create(client)
                .PrepareBeer(Harbourwall, Gose, [])
                .RunAsync(TestContext.Current.CancellationToken);

            client.Conversations[0][1].Text.Should().Contain("4.2 to 4.8").And.NotContain("4,2");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public async Task PrepareBeer_RequestsSchemaConstrainedOutput()
    {
        StubChatClient client = new(ValidBeer);

        await Create(client)
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        client.OptionsSeen[0]!.ResponseFormat.Should().BeOfType<ChatResponseFormatJson>();
    }

    [Fact]
    public async Task PrepareBeer_WhenAbvIsOutsideTheStyleRange_RetriesWithTheFailureAsFeedback()
    {
        StubChatClient client = new(
            """{"name":"Too Strong","description":"d","abv":9.0,"ibu":8}""",
            ValidBeer
        );

        GeneratedBeer beer = await Create(client)
            .PrepareBeer(Harbourwall, Gose, [])
            .RunAsync(TestContext.Current.CancellationToken);

        beer.Name.Should().Be("Salt Spray Gose");
        client.Conversations.Should().HaveCount(2);
        client.Conversations[1][3].Text.Should().Contain("abv 9.0 is outside the Gose range");
    }

    [Fact]
    public async Task PrepareBeer_AfterThreeInvalidResponses_Throws()
    {
        StubChatClient client = new(
            """{"name":"Too Bitter","description":"d","abv":4.5,"ibu":90}"""
        );

        Exception exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Create(client)
                .PrepareBeer(Harbourwall, Gose, [])
                .RunAsync(TestContext.Current.CancellationToken)
        );

        client.Conversations.Should().HaveCount(3);
        exception.Message.Should().Contain("beer").And.Contain("after 3 attempts");
        exception.Message.Should().Contain("ibu 90 is outside the Gose range");
    }

    [Fact]
    public async Task PrepareBrewery_ExposesTheExactPromptsThatItSends()
    {
        StubChatClient client = new(ValidBrewery);
        ChatClientDataGenerator generator = Create(client);

        GenerationCall<GeneratedBrewery> call = generator.PrepareBrewery(Montreal, Brief);
        client.Conversations.Should().BeEmpty();
        await call.RunAsync(TestContext.Current.CancellationToken);

        client.Conversations[0][0].Text.Should().Be(generator.BrewerySystemPrompt);
        client.Conversations[0][1].Text.Should().Be(call.UserPrompt);
    }

    [Fact]
    public async Task PrepareUser_ExposesTheExactPromptsThatItSends()
    {
        StubChatClient client = new(ValidUser);
        ChatClientDataGenerator generator = Create(client);

        GenerationCall<GeneratedUser> call = generator.PrepareUser(
            Montreal.City,
            Persona,
            SampledName
        );
        await call.RunAsync(TestContext.Current.CancellationToken);

        client.Conversations[0][0].Text.Should().Be(generator.UserSystemPrompt);
        client.Conversations[0][1].Text.Should().Be(call.UserPrompt);
    }

    [Fact]
    public async Task PrepareBeer_ExposesTheExactPromptsThatItSends()
    {
        StubChatClient client = new(ValidBeer);
        ChatClientDataGenerator generator = Create(client);

        GenerationCall<GeneratedBeer> call = generator.PrepareBeer(Harbourwall, Gose, []);
        await call.RunAsync(TestContext.Current.CancellationToken);

        client.Conversations[0][0].Text.Should().Be(generator.BeerSystemPrompt);
        client.Conversations[0][1].Text.Should().Be(call.UserPrompt);
    }

    [Fact]
    public async Task PrepareBeer_WhenTheNameIsAlreadyUsed_RetriesWithTheFailureAsFeedback()
    {
        StubChatClient client = new(
            """{"name":"Harbour Light","description":"d","abv":4.5,"ibu":8}""",
            ValidBeer
        );

        GeneratedBeer beer = await Create(client)
            .PrepareBeer(Harbourwall, Gose, ["Harbour Light", "Fog Bell"])
            .RunAsync(TestContext.Current.CancellationToken);

        beer.Name.Should().Be("Salt Spray Gose");
        client
            .Conversations[0][1]
            .Text.Should()
            .Contain("## NAMES ALREADY USED:\nHarbour Light\nFog Bell");
        client.Conversations[1][3].Text.Should().Contain("'Harbour Light' is already used");
    }

    [Fact]
    public async Task PrepareBeer_WhenEveryReplyRepeatsAUsedName_Throws()
    {
        StubChatClient client = new(ValidBeer);

        Exception exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Create(client)
                .PrepareBeer(Harbourwall, Gose, ["Salt Spray Gose"])
                .RunAsync(TestContext.Current.CancellationToken)
        );

        client.Conversations.Should().HaveCount(3);
        exception.Message.Should().Contain("'Salt Spray Gose' is already used");
    }

    private sealed class StubChatClient(params string[] responses) : IChatClient
    {
        private int index;

        public List<IList<ChatMessage>> Conversations { get; } = [];

        public List<ChatOptions?> OptionsSeen { get; } = [];

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default
        )
        {
            Conversations.Add([.. messages]);
            OptionsSeen.Add(options);

            string body = responses[Math.Min(index, responses.Length - 1)];
            index++;

            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, body)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }

    private sealed class ThrowingChatClient(Exception exception) : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default
        ) => Task.FromException<ChatResponse>(exception);

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default
        ) => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }

    private sealed class StubPromptDirectory : IPromptDirectory
    {
        public string Load(string name) => $"SYSTEM PROMPT FOR {name}";
    }
}
