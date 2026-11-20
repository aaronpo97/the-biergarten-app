using AwesomeAssertions;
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
            CityName: "Montréal",
            StateProvince: "Quebec",
            Iso31662: "CA-QC",
            Country: "Canada",
            Iso31661: "CA",
            Longitude: -73.5673,
            Latitude: 45.5017,
            LocalLanguages: ["fr", "en"],
            PostalCode: PostalCodeSpec.Empty
        ),
        RegionContext: "Brewing   is old.\n\nQuebec brews a lot."
    );

    private static readonly UserPersona Persona = new(
        "Hophead Explorer",
        "Chases the newest hops.",
        ["American IPA", "Double IPA"]
    );

    private static readonly SampledName SampledName = new("Marie", "Tremblay", "F");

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

    private sealed class StubPromptDirectory : IPromptDirectory
    {
        public string Load(string name) => $"SYSTEM PROMPT FOR {name}";
    }

    private static ChatClientDataGenerator Create(StubChatClient client) =>
        new(
            client,
            new StubPromptDirectory(),
            new GeneratorOptions(GeneratorBackend.Ollama, "llama3.1", null, null, 0.8f, 0.9f),
            NullLogger<ChatClientDataGenerator>.Instance
        );

    [Fact]
    public async Task GenerateBreweryAsync_ReturnsTheParsedPayload()
    {
        GeneratedBrewery brewery = await Create(new StubChatClient(ValidBrewery))
            .GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        brewery.NameLocal.Should().Be("Brasserie du Port");
    }

    [Fact]
    public async Task GenerateBreweryAsync_ComposesThePromptAgainstTheDocumentedHeadings()
    {
        StubChatClient client = new(ValidBrewery);

        await Create(client).GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken);

        IList<ChatMessage> conversation = client.Conversations[0];
        conversation[0].Role.Should().Be(ChatRole.System);
        conversation[0].Text.Should().Be("SYSTEM PROMPT FOR BREWERY_GENERATION");

        string userPrompt = conversation[1].Text!;
        userPrompt.Should().Contain("## CITY:").And.Contain("Montréal");
        userPrompt.Should().Contain("## COUNTRY:").And.Contain("Canada");
        userPrompt.Should().Contain("## LOCAL LANGUAGE CODES:").And.Contain("fr, en");
        userPrompt.Should().Contain("## CONTEXT:");

        userPrompt.Should().Contain("Brewing is old. Quebec brews a lot.");
    }

    [Fact]
    public async Task GenerateUserAsync_ComposesThePromptAgainstTheDocumentedHeadings()
    {
        StubChatClient client = new(ValidUser);

        await Create(client)
            .GenerateUserAsync(
                Montreal,
                Persona,
                SampledName,
                TestContext.Current.CancellationToken
            );

        string userPrompt = client.Conversations[0][1].Text!;
        userPrompt.Should().Contain("## NAME:").And.Contain("Marie Tremblay");
        userPrompt.Should().Contain("## GENDER:").And.Contain("F");
        userPrompt.Should().Contain("## PERSONA:").And.Contain("Hophead Explorer");
        userPrompt.Should().Contain("## PERSONA DESCRIPTION:");
        userPrompt.Should().Contain("## STYLE AFFINITIES:").And.Contain("American IPA, Double IPA");
    }

    [Fact]
    public async Task GenerateBreweryAsync_RequestsSchemaConstrainedOutput()
    {
        StubChatClient client = new(ValidBrewery);

        await Create(client).GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken);

        ChatOptions options = client.OptionsSeen[0]!;
        options.Temperature.Should().Be(0.8f);
        options.TopP.Should().Be(0.9f);
        options.ResponseFormat.Should().BeOfType<ChatResponseFormatJson>();
    }

    [Fact]
    public async Task GenerateBreweryAsync_WithInvalidFirstResponse_RetriesWithTheFailureAsFeedback()
    {
        StubChatClient client = new("""{"name_en":"only one key"}""", ValidBrewery);

        GeneratedBrewery brewery = await Create(client)
            .GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        client.Conversations.Should().HaveCount(2);

        IList<ChatMessage> retry = client.Conversations[1];
        retry.Should().HaveCount(4);
        retry[2].Role.Should().Be(ChatRole.Assistant);
        retry[3].Text.Should().Contain("exactly four keys");
    }

    [Fact]
    public async Task GenerateBreweryAsync_AfterThreeFailures_Throws()
    {
        StubChatClient client = new("not json at all");

        Exception exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Create(client).GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken)
        );

        client.Conversations.Should().HaveCount(3);
        exception.Message.Should().Contain("after 3 attempts");
        exception.Message.Should().Contain("missing opening brace");
    }

    [Fact]
    public async Task GenerateUserAsync_WhenActivityWeightIsOutOfRange_Retries()
    {
        StubChatClient client = new(
            """{"username":"u","bio":"b","activity_weight":4.2}""",
            ValidUser
        );

        GeneratedUser user = await Create(client)
            .GenerateUserAsync(
                Montreal,
                Persona,
                SampledName,
                TestContext.Current.CancellationToken
            );

        user.ActivityWeight.Should().Be(0.62);
        client.Conversations[1][3].Text.Should().Contain("activity_weight must be between 0 and 1");
    }

    [Fact]
    public async Task GenerateBreweryAsync_ToleratesAProsePreamble()
    {
        StubChatClient client = new("Sure! Here is the JSON:\n```json\n" + ValidBrewery);

        GeneratedBrewery brewery = await Create(client)
            .GenerateBreweryAsync(Montreal, TestContext.Current.CancellationToken);

        brewery.NameEn.Should().Be("Harbourwall Brewing");
        client.Conversations.Should().HaveCount(1);
    }
}
