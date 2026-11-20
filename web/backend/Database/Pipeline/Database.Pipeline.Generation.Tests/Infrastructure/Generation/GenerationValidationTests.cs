using AwesomeAssertions;
using Biergarten.Pipeline.Infrastructure.Generation;

namespace Biergarten.Pipeline.Tests.Infrastructure.Generation;

public class GenerationValidationTests
{
    private const string ValidBrewery = """
        {
          "name_en": "Harbourwall Brewing",
          "description_en": "The fog comes in off the water most mornings.",
          "name_local": "Brasserie du Mur du Port",
          "description_local": "La brume arrive de l'eau presque tous les matins."
        }
        """;

    private const string ValidUser = """
        {
          "username": "marie_saison",
          "bio": "I drink saisons on my balcony and argue about carbonation.",
          "activity_weight": 0.62
        }
        """;

    [Fact]
    public void ValidateBrewery_WithWellFormedPayload_Succeeds()
    {
        string? error = GenerationValidation.ValidateBrewery(ValidBrewery, out var brewery);

        error.Should().BeNull();
        brewery!.NameEn.Should().Be("Harbourwall Brewing");
        brewery.NameLocal.Should().Be("Brasserie du Mur du Port");
    }

    [Fact]
    public void ValidateBrewery_WithProsePreamble_StillSucceeds()
    {
        string raw = "Here is the JSON you asked for:\n" + ValidBrewery;

        string? error = GenerationValidation.ValidateBrewery(raw, out var brewery);

        error.Should().BeNull();
        brewery!.NameEn.Should().Be("Harbourwall Brewing");
    }

    [Fact]
    public void ValidateBrewery_TrimsEveryStringField()
    {
        const string padded = """
            {
              "name_en": "  Padded Name  ",
              "description_en": "\tdescription\n",
              "name_local": " local ",
              "description_local": "  local description  "
            }
            """;

        GenerationValidation.ValidateBrewery(padded, out var brewery).Should().BeNull();

        brewery!.NameEn.Should().Be("Padded Name");
        brewery.DescriptionEn.Should().Be("description");
    }

    [Theory]
    [InlineData("name_en")]
    [InlineData("description_en")]
    [InlineData("name_local")]
    [InlineData("description_local")]
    public void ValidateBrewery_WithEmptyField_Fails(string field)
    {
        string raw = ValidBrewery.Replace(
            $"\"{field}\": \"",
            $"\"{field}\": \"\" , \"ignored\": \""
        );

        string? error = GenerationValidation.ValidateBrewery(raw, out _);

        error.Should().NotBeNull();
    }

    [Fact]
    public void ValidateBrewery_WithWrongKeyCount_Fails()
    {
        const string fiveKeys = """
            {
              "name_en": "a", "description_en": "b",
              "name_local": "c", "description_local": "d",
              "extra": "e"
            }
            """;

        GenerationValidation
            .ValidateBrewery(fiveKeys, out _)
            .Should()
            .Be("JSON object must contain exactly four keys, found 5");
    }

    [Fact]
    public void ValidateBrewery_WhenModelEchoesSchemaPlaceholder_Fails()
    {
        const string placeholder = """
            {
              "name_en": "string", "description_en": "string",
              "name_local": "string", "description_local": "string"
            }
            """;

        GenerationValidation
            .ValidateBrewery(placeholder, out _)
            .Should()
            .Be("JSON appears to be a schema placeholder, not content");
    }

    [Fact]
    public void ValidateBrewery_WithNoBrace_Fails()
    {
        GenerationValidation
            .ValidateBrewery("I'm afraid I can't help with that.", out _)
            .Should()
            .Be("JSON parse error: missing opening brace '{'");
    }

    [Fact]
    public void ValidateUser_WithWellFormedPayload_Succeeds()
    {
        string? error = GenerationValidation.ValidateUser(ValidUser, out var user);

        error.Should().BeNull();
        user!.Username.Should().Be("marie_saison");
        user.ActivityWeight.Should().Be(0.62);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    public void ValidateUser_WithActivityWeightOutOfRange_Fails(double weight)
    {
        string raw = $$"""
            {"username": "u", "bio": "b", "activity_weight": {{weight}}}
            """;

        GenerationValidation
            .ValidateUser(raw, out _)
            .Should()
            .Be("activity_weight must be between 0 and 1");
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    public void ValidateUser_WithActivityWeightAtBounds_Succeeds(double weight)
    {
        string raw = $$"""
            {"username": "u", "bio": "b", "activity_weight": {{weight}}}
            """;

        GenerationValidation.ValidateUser(raw, out _).Should().BeNull();
    }

    [Fact]
    public void ValidateUser_WithNonNumericActivityWeight_Fails()
    {
        const string raw = """
            {"username": "u", "bio": "b", "activity_weight": "0.5"}
            """;

        GenerationValidation
            .ValidateUser(raw, out _)
            .Should()
            .Be("Missing or invalid numeric field: activity_weight");
    }

    [Fact]
    public void PrepareRegionContext_CondensesWhitespace()
    {
        GenerationValidation
            .PrepareRegionContext("one   two\n\nthree\tfour")
            .Should()
            .Be("one two three four");
    }

    [Fact]
    public void PrepareRegionContext_TruncatesOnWordBoundaryAndAppendsEllipsis()
    {
        string context = string.Join(' ', Enumerable.Repeat("brewing", 50));

        string result = GenerationValidation.PrepareRegionContext(context, maxChars: 40);

        result.Should().EndWith("...");
        result.Should().NotContain("brewin...");
        result.TrimEnd('.').Should().NotEndWith(" ");
    }

    [Fact]
    public void PrepareRegionContext_LeavesShortContextUntouched()
    {
        GenerationValidation.PrepareRegionContext("short context").Should().Be("short context");
    }
}
