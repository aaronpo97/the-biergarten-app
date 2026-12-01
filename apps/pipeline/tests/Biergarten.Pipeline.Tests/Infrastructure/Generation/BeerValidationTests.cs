using System.Globalization;
using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Infrastructure.Generation;

namespace Biergarten.Pipeline.Tests.Infrastructure.Generation;

public class BeerValidationTests
{
    private static readonly BeerStyle Gose = new(
        "Gose",
        "A sour, salty wheat beer.",
        null,
        4.2m,
        4.8m,
        5,
        15
    );

    private static readonly BeerStyle Unbounded = new(
        "Wild Ale",
        "Anything goes.",
        null,
        null,
        null,
        null,
        null
    );

    private static string Beer(
        string name = "Salt Spray Gose",
        string abv = "4.5",
        string ibu = "8"
    ) =>
        $$"""
            {"name":"{{name}}","description":"Tart and briny.","abv":{{abv}},"ibu":{{ibu}}}
            """;

    [Fact]
    public void ValidateBeer_WithWellFormedPayload_Succeeds()
    {
        string? error = GenerationValidation.ValidateBeer(Beer(), Gose, [], out var beer);

        error.Should().BeNull();
        beer.Should().Be(new GeneratedBeer("Salt Spray Gose", "Tart and briny.", 4.5m, 8));
    }

    [Fact]
    public void ValidateBeer_UnderACommaDecimalCulture_ReportsDotDecimals()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            string raw = """{"name":"Too Strong","description":"Boozy.","abv":9.5,"ibu":8}""";

            string? error = GenerationValidation.ValidateBeer(raw, Gose, [], out _);

            error.Should().Contain("9.5").And.Contain("4.2").And.NotContain(",");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void ValidateBeer_WithProsePreamble_StillSucceeds()
    {
        string? error = GenerationValidation.ValidateBeer(
            "Here is the JSON:\n" + Beer(),
            Gose,
            [],
            out var beer
        );

        error.Should().BeNull();
        beer!.Name.Should().Be("Salt Spray Gose");
    }

    [Theory]
    [InlineData("4.2", "5")]
    [InlineData("4.8", "15")]
    public void ValidateBeer_AtTheStyleBounds_Succeeds(string abv, string ibu)
    {
        string? error = GenerationValidation.ValidateBeer(
            Beer(abv: abv, ibu: ibu),
            Gose,
            [],
            out _
        );

        error.Should().BeNull();
    }

    [Fact]
    public void ValidateBeer_WithAnUnboundedStyle_AcceptsAnyValueWithinDatabaseLimits()
    {
        string? error = GenerationValidation.ValidateBeer(
            Beer(abv: "12.5", ibu: "90"),
            Unbounded,
            [],
            out _
        );

        error.Should().BeNull();
    }

    [Theory]
    [InlineData("""{"name":"n","description":"d","abv":4.5}""", "exactly four keys, found 3")]
    [InlineData("""{"name":"n","description":"d","abv":4.5,"ibu":8,"x":1}""", "found 5")]
    [InlineData(
        """{"name":"","description":"d","abv":4.5,"ibu":8}""",
        "Field must not be empty: name"
    )]
    [InlineData(
        """{"name":"n","description":" ","abv":4.5,"ibu":8}""",
        "Field must not be empty: description"
    )]
    [InlineData("""{"name":"n","description":"d","abv":"4.5","ibu":8}""", "numeric field: abv")]
    [InlineData(
        """{"name":"n","description":"d","abv":4.5,"ibu":"8"}""",
        "whole-number field: ibu"
    )]
    [InlineData(
        """{"name":"n","description":"d","abv":4.5,"ibu":8.5}""",
        "whole-number field: ibu"
    )]
    [InlineData(
        """{"name":"string","description":"string","abv":4.5,"ibu":8}""",
        "schema placeholder"
    )]
    [InlineData("not json", "missing opening brace")]
    public void ValidateBeer_WithMalformedPayload_ReturnsTheNamedFailure(
        string raw,
        string expected
    )
    {
        string? error = GenerationValidation.ValidateBeer(raw, Gose, [], out var beer);

        error.Should().Contain(expected);
        beer.Should().BeNull();
    }

    [Theory]
    [InlineData("4.1", "8", "abv 4.1 is outside the Gose range 4.2 to 4.8")]
    [InlineData("4.9", "8", "abv 4.9 is outside the Gose range")]
    [InlineData("4.5", "4", "ibu 4 is outside the Gose range 5 to 15")]
    [InlineData("4.5", "16", "ibu 16 is outside the Gose range")]
    public void ValidateBeer_OutsideTheStyleRange_ReturnsTheNamedFailure(
        string abv,
        string ibu,
        string expected
    )
    {
        string? error = GenerationValidation.ValidateBeer(
            Beer(abv: abv, ibu: ibu),
            Gose,
            [],
            out var beer
        );

        error.Should().Contain(expected);
        beer.Should().BeNull();
    }

    [Theory]
    [InlineData("-0.5", "8", "abv must be between 0 and 67")]
    [InlineData("67.5", "8", "abv must be between 0 and 67")]
    [InlineData("4.555", "8", "at most 2 decimal places")]
    [InlineData("4.5", "-1", "ibu must be between 0 and 120")]
    [InlineData("4.5", "121", "ibu must be between 0 and 120")]
    public void ValidateBeer_OutsideDatabaseLimits_ReturnsTheNamedFailure(
        string abv,
        string ibu,
        string expected
    )
    {
        string? error = GenerationValidation.ValidateBeer(
            Beer(abv: abv, ibu: ibu),
            Unbounded,
            [],
            out var beer
        );

        error.Should().Contain(expected);
        beer.Should().BeNull();
    }

    [Fact]
    public void ValidateBeer_WithANameLongerThanTheColumn_ReturnsTheNamedFailure()
    {
        string? error = GenerationValidation.ValidateBeer(
            Beer(name: new string('x', GenerationValidation.MaxBeerNameLength + 1)),
            Gose,
            [],
            out var beer
        );

        error.Should().Contain("name must be at most 100 characters, found 101");
        beer.Should().BeNull();
    }

    [Theory]
    [InlineData("Salt Spray Gose")]
    [InlineData("SALT SPRAY GOSE")]
    [InlineData("Salt Spray Gose ")]
    public void ValidateBeer_WithAUsedName_IsRejected(string usedName)
    {
        string? error = GenerationValidation.ValidateBeer(Beer(), Gose, [usedName], out var beer);

        error.Should().Contain("'Salt Spray Gose' is already used");
        beer.Should().BeNull();
    }

    [Fact]
    public void ValidateBeer_WithADifferentUsedName_Succeeds()
    {
        GenerationValidation.ValidateBeer(Beer(), Gose, ["Salt Spray"], out _).Should().BeNull();
    }
}
