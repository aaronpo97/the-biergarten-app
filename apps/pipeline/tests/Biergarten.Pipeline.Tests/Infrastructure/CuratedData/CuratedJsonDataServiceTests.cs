using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.CuratedData;

namespace Biergarten.Pipeline.Tests.Infrastructure.CuratedData;

public class CuratedJsonDataServiceTests
{
    private static readonly string JsonRoot = Path.Combine(
        AppContext.BaseDirectory,
        "Infrastructure",
        "CuratedData",
        "Json"
    );

    private static readonly string LocationsSchema = Path.Combine(
        JsonRoot,
        "schemas",
        "locations.schema.json"
    );

    private static readonly string CitationsSchema = Path.Combine(
        JsonRoot,
        "schemas",
        "citations.schema.json"
    );

    private static CuratedJsonDataService CreateService() =>
        new(
            new CuratedDataFilePaths(
                Path.Combine(JsonRoot, "locations.json"),
                Path.Combine(JsonRoot, "citations.json"),
                LocationsSchema,
                CitationsSchema,
                Path.Combine(JsonRoot, "personas.json"),
                Path.Combine(JsonRoot, "forenames-by-country.json"),
                Path.Combine(JsonRoot, "surnames-by-country.json"),
                Path.Combine(JsonRoot, "wikidata-names-by-country.json"),
                Path.Combine(JsonRoot, "beer-styles.json")
            )
        );

    [Fact]
    public void LoadCities_WithSchemaPathsRelativeToTheWorkingDirectory_Loads()
    {
        string cwd = Environment.CurrentDirectory;
        CuratedJsonDataService service = new(
            new CuratedDataFilePaths(
                Path.Combine(JsonRoot, "locations.json"),
                Path.Combine(JsonRoot, "citations.json"),
                Path.GetRelativePath(cwd, LocationsSchema),
                Path.GetRelativePath(cwd, CitationsSchema),
                Path.Combine(JsonRoot, "personas.json"),
                Path.Combine(JsonRoot, "forenames-by-country.json"),
                Path.Combine(JsonRoot, "surnames-by-country.json"),
                Path.Combine(JsonRoot, "wikidata-names-by-country.json"),
                Path.Combine(JsonRoot, "beer-styles.json")
            )
        );

        service.LoadCities().Should().NotBeEmpty();
    }

    [Fact]
    public void LoadCities_ReadsTheCuratedCities()
    {
        IReadOnlyList<City> cities = CreateService().LoadCities();

        cities.Should().NotBeEmpty();
        cities
            .Should()
            .AllSatisfy(city =>
            {
                city.CityName.Should().NotBeEmpty();
                city.Iso31661.Should().HaveLength(2);
                city.Latitude.Should().BeInRange(-90, 90);
                city.Longitude.Should().BeInRange(-180, 180);
            });
    }

    [Fact]
    public void LoadCities_MapsPostalCodeMetadata()
    {
        City city = CreateService().LoadCities().First(c => c.PostalCode.Examples.Count > 0);

        city.PostalCode.CountryFormatRegex.Should().NotBeEmpty();
        city.PostalCode.Examples.Should().NotBeEmpty();
    }

    [Fact]
    public void LoadCities_IsMemoised()
    {
        CuratedJsonDataService service = CreateService();

        service.LoadCities().Should().BeSameAs(service.LoadCities());
    }

    [Fact]
    public void LoadPersonas_ReadsEveryPersonaWithAffinities()
    {
        IReadOnlyList<UserPersona> personas = CreateService().LoadPersonas();

        personas.Should().NotBeEmpty();
        personas
            .Should()
            .AllSatisfy(persona =>
            {
                persona.Name.Should().NotBeEmpty();
                persona.Description.Should().NotBeEmpty();
                persona.StyleAffinities.Should().NotBeEmpty();
            });
    }

    [Fact]
    public void LoadForenamesByCountry_FlattensRegionGroupsAndKeepsGender()
    {
        var forenames = CreateService().LoadForenamesByCountry();

        forenames.Should().NotBeEmpty();
        forenames.Keys.Should().AllSatisfy(code => code.Should().HaveLength(2));

        IReadOnlyList<ForenameEntry> andorra = forenames["AD"];
        andorra.Should().NotBeEmpty();
        andorra.Should().Contain(entry => entry.Name == "Martina" && entry.Gender == "F");
        andorra.Should().Contain(entry => entry.Name == "Marc" && entry.Gender == "M");
    }

    [Fact]
    public void LoadSurnamesByCountry_PrefersTheRomanisedForm()
    {
        var surnames = CreateService().LoadSurnamesByCountry();

        surnames.Should().NotBeEmpty();

        surnames["AM"].Should().Contain("Grigoryan");
    }

    [Fact]
    public void LoadBeerStyles_ReadsEveryStyleWithARange()
    {
        IReadOnlyList<BeerStyle> styles = CreateService().LoadBeerStyles();

        styles.Should().NotBeEmpty();
        styles
            .Should()
            .AllSatisfy(style =>
            {
                style.StyleName.Should().NotBeEmpty();
                style.Description.Should().NotBeEmpty();
            });
        styles.Should().OnlyHaveUniqueItems(style => style.StyleName);
    }

    [Fact]
    public void LoadBeerStyles_IsMemoised()
    {
        CuratedJsonDataService service = CreateService();

        service.LoadBeerStyles().Should().BeSameAs(service.LoadBeerStyles());
    }

    [Fact]
    public void LoadForenamesByCountry_DropsEntriesWithNoUsableName()
    {
        var forenames = CreateService().LoadForenamesByCountry();

        forenames
            .Values.SelectMany(entries => entries)
            .Should()
            .AllSatisfy(entry => entry.Name.Should().NotBeEmpty());
    }

    [Fact]
    public void LoadCities_GivesEveryCuratedCityCitedSources()
    {
        CreateService()
            .LoadCities()
            .Should()
            .AllSatisfy(city =>
            {
                city.Sources.Should().NotBeEmpty();
                city.Sources.Should()
                    .AllSatisfy(source => source.Ieee.Should().Contain(source.Url));
                city.LocationSources.Should().NotBeEmpty();
                city.PostalCode.Sources.Should().NotBeEmpty();
            });
    }

    private const string CitationJson = """
        {"title":"GeoNames postal code dataset","publisher":"GeoNames",
         "url":"https://download.geonames.org/export/zip/","accessed":"2026-11-26",
         "ieee":"GeoNames, \"GeoNames postal code dataset,\" GeoNames. Accessed: Nov. 26, 2026. [Online]. Available: https://download.geonames.org/export/zip/"}
        """;

    private const string SourceJson = """
        {"title":"Montreal","language":"en","publisher":"Wikipedia, The Free Encyclopedia",
         "url":"https://en.wikipedia.org/w/index.php?title=Montreal&oldid=1001",
         "revision_id":1001,"accessed":"2026-11-26",
         "ieee":"Wikipedia contributors, \"Montreal,\" Wikipedia, The Free Encyclopedia. Accessed: Nov. 26, 2026. [Online]. Available: https://en.wikipedia.org/w/index.php?title=Montreal&oldid=1001"}
        """;

    private const string PostalJson = """
        {"country_format_regex":"^x$","city_regex":[],"examples":[],"method":"none",
         "sources":["geonames"],"codes_matched":null,"notes":""}
        """;

    private static string CitationsJson(
        string source = SourceJson,
        string citation = CitationJson,
        string sourceId = "wp:en:1001"
    ) => $"{{\"{sourceId}\":{source},\"geonames\":{citation}}}";

    private static string LocationsJson(
        string sources = """["wp:en:1001"]""",
        string locationSources = """["geonames"]""",
        string postal = PostalJson
    ) =>
        $$"""
            [{"city":"Montréal","state_province":"Quebec","iso3166_2":"CA-QC",
              "country":"Canada","iso3166_1":"CA","latitude":45.5,"longitude":-73.56,
              "local_languages":["fr"],"postal_code":{{postal}},
              "sources":{{sources}},"location_sources":{{locationSources}}}]
            """;

    private static CuratedJsonDataService ServiceFor(
        string locationsJson,
        string? citationsJson = null,
        string? locationsSchema = null
    )
    {
        string dir = Path.Combine(Path.GetTempPath(), $"curated-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string locations = Path.Combine(dir, "locations.json");
        string citations = Path.Combine(dir, "citations.json");
        File.WriteAllText(locations, locationsJson);
        File.WriteAllText(citations, citationsJson ?? CitationsJson());
        return new CuratedJsonDataService(
            new CuratedDataFilePaths(
                locations,
                citations,
                locationsSchema ?? LocationsSchema,
                CitationsSchema,
                "",
                "",
                "",
                "",
                ""
            )
        );
    }

    [Fact]
    public void LoadCities_ResolvesCitationIdsFromTheSharedTable()
    {
        City city = ServiceFor(LocationsJson()).LoadCities().Single();

        city.Sources.Should()
            .ContainSingle()
            .Which.Revision.Should()
            .Be(new WikipediaRevision("en", 1001));
        city.LocationSources.Should()
            .ContainSingle()
            .Which.Accessed.Should()
            .Be(new DateOnly(2026, 11, 26));
        city.LocationSources[0].Revision.Should().BeNull();
        city.PostalCode.Method.Should().Be("none");
        city.PostalCode.Sources.Should().ContainSingle().Which.Publisher.Should().Be("GeoNames");
    }

    [Theory]
    [InlineData("sources", "/0/sources")]
    [InlineData("location_sources", "/0/location_sources")]
    [InlineData("postal_sources", "/0/postal_code/sources")]
    public void LoadCities_WithoutCitations_ThrowsNamingTheCityAndField(string field, string named)
    {
        string json = field switch
        {
            "sources" => LocationsJson(sources: "[]"),
            "location_sources" => LocationsJson(locationSources: "[]"),
            _ => LocationsJson(postal: PostalJson.Replace("[\"geonames\"]", "[]")),
        };

        Action act = () => ServiceFor(json).LoadCities();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage($"*locations.json*JSON Schema*{named}*")
            .And.Message.Should()
            .Contain("Montréal");
    }

    [Theory]
    [InlineData("sources")]
    [InlineData("postal_sources")]
    public void LoadCities_WithARepeatedCitationId_Throws(string field)
    {
        string json =
            field == "sources"
                ? LocationsJson(sources: """["wp:en:1001","wp:en:1001"]""")
                : LocationsJson(
                    postal: PostalJson.Replace("[\"geonames\"]", "[\"geonames\",\"geonames\"]")
                );

        Action act = () => ServiceFor(json).LoadCities();

        act.Should().Throw<InvalidDataException>().WithMessage("*uniqueItems*");
    }

    [Theory]
    [InlineData("\"method\":\"none\",", "method")]
    [InlineData("\"country_format_regex\":\"^x$\",", "country_format_regex")]
    [InlineData("\"examples\":[],", "examples")]
    public void LoadCities_WithAMissingPostalField_Throws(string removed, string field)
    {
        string json = LocationsJson(postal: PostalJson.Replace(removed, ""));

        Action act = () => ServiceFor(json).LoadCities();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage($"*/0/postal_code*required*{field}*");
    }

    [Fact]
    public void LoadCities_WithAnUnknownCitationId_ThrowsNamingTheIdAndField()
    {
        string json = LocationsJson(locationSources: """["nowhere"]""");

        Action act = () => ServiceFor(json).LoadCities();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage("*'nowhere'*'location_sources'*Montréal*citations.json*");
    }

    [Fact]
    public void LoadCities_WithANullCitationsRoot_Throws()
    {
        Action act = () => ServiceFor(LocationsJson(), "null").LoadCities();

        act.Should().Throw<InvalidDataException>().WithMessage("*citations.json*JSON Schema*");
    }

    [Fact]
    public void LoadCities_WithoutTheCitationsFile_Throws()
    {
        string locations = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}-locations.json");
        string citations = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}-citations.json");
        File.WriteAllText(locations, LocationsJson());

        Action act = () =>
            new CuratedJsonDataService(
                new CuratedDataFilePaths(
                    locations,
                    citations,
                    LocationsSchema,
                    CitationsSchema,
                    "",
                    "",
                    "",
                    "",
                    ""
                )
            ).LoadCities();

        act.Should().Throw<FileNotFoundException>().WithMessage($"*{citations}*");
    }

    [Fact]
    public void LoadCities_WithoutASchemaFile_Throws()
    {
        string missing = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.schema.json");

        Action act = () => ServiceFor(LocationsJson(), locationsSchema: missing).LoadCities();

        act.Should().Throw<FileNotFoundException>().WithMessage($"*schema*{missing}*");
    }

    [Fact]
    public void LoadCities_WithASourceMissingItsRevision_Throws()
    {
        string table = CitationsJson(source: SourceJson.Replace("\"revision_id\":1001,", ""));

        Action act = () => ServiceFor(LocationsJson(), table).LoadCities();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage("*citations.json*JSON Schema*wp:en:1001*");
    }

    [Fact]
    public void LoadCities_WithACitationMissingItsAccessDate_Throws()
    {
        string table = CitationsJson(
            citation: CitationJson.Replace("\"accessed\":\"2026-11-26\",", "")
        );

        Action act = () => ServiceFor(LocationsJson(), table).LoadCities();

        act.Should().Throw<InvalidDataException>().WithMessage("*/geonames*accessed*");
    }

    [Fact]
    public void LoadCities_WithAWikipediaIdThatDisagreesWithItsRevision_Throws()
    {
        string table = CitationsJson(sourceId: "wp:en:1002");
        string json = LocationsJson(sources: """["wp:en:1002"]""");

        Action act = () => ServiceFor(json, table).LoadCities();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage("*'wp:en:1002'*expected ID 'wp:en:1001'*");
    }

    [Fact]
    public void LoadCities_WithAPermalinkThatDisagreesWithItsRevision_Throws()
    {
        string table = CitationsJson(source: SourceJson.Replace("oldid=1001\",", "oldid=9999\","));

        Action act = () => ServiceFor(LocationsJson(), table).LoadCities();

        act.Should().Throw<InvalidDataException>().WithMessage("*'wp:en:1001'*oldid=1001*");
    }

    [Fact]
    public void LoadCities_WithAPermalinkOnAnotherLanguageSite_Throws()
    {
        string table = CitationsJson(
            source: SourceJson.Replace(
                "\"url\":\"https://en.wikipedia.org",
                "\"url\":\"https://de.wikipedia.org"
            )
        );

        Action act = () => ServiceFor(LocationsJson(), table).LoadCities();

        act.Should().Throw<InvalidDataException>().WithMessage("*'wp:en:1001'*en.wikipedia.org*");
    }

    [Fact]
    public void LoadNames_WithTheCuratedFiles_AddsTheWikidataCountries()
    {
        CuratedJsonDataService service = CreateService();

        var forenames = service.LoadForenamesByCountry();
        var surnames = service.LoadSurnamesByCountry();

        forenames["KE"].Should().Contain(new ForenameEntry("David", "M"));
        surnames["KE"].Should().Contain("Mwangi");
        surnames["ZA"].Should().Contain("Botha");
        forenames
            .Values.SelectMany(entries => entries)
            .Should()
            .AllSatisfy(entry => entry.Gender.Should().BeOneOf("F", "M"));
    }

    private static CuratedJsonDataService ServiceForNames(string? wikidataJson)
    {
        string dir = Path.Combine(Path.GetTempPath(), $"curated-names-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string forenames = Path.Combine(dir, "forenames.json");
        string surnames = Path.Combine(dir, "surnames.json");
        string wikidata = Path.Combine(dir, "wikidata.json");
        File.WriteAllText(
            forenames,
            """{"CA":[{"names":[{"gender":"F","romanized":["Marie"]}]}]}"""
        );
        File.WriteAllText(surnames, """{"CA":[{"romanized":["Tremblay"]}]}""");
        if (wikidataJson is not null)
            File.WriteAllText(wikidata, wikidataJson);
        return new CuratedJsonDataService(
            new CuratedDataFilePaths("", "", "", "", "", forenames, surnames, wikidata, "")
        );
    }

    [Fact]
    public void LoadNames_AddsWikidataCountriesToTheVendoredCountries()
    {
        CuratedJsonDataService service = ServiceForNames(
            """
            {"KE":{"forenames":[{"name":"Grace","gender":"F"}],"surnames":[{"name":"Otieno"}]},
             "ZA":{"surnames":[{"name":"Botha"}]}}
            """
        );

        var forenames = service.LoadForenamesByCountry();
        var surnames = service.LoadSurnamesByCountry();

        forenames.Keys.Should().BeEquivalentTo("CA", "KE");
        forenames["KE"].Should().Equal(new ForenameEntry("Grace", "F"));
        surnames.Keys.Should().BeEquivalentTo("CA", "KE", "ZA");
        surnames["ZA"].Should().Equal("Botha");
    }

    [Fact]
    public void LoadForenamesByCountry_WithACountryInBothFiles_Throws()
    {
        CuratedJsonDataService service = ServiceForNames(
            """{"CA":{"forenames":[{"name":"Grace","gender":"F"}]}}"""
        );

        Action act = () => service.LoadForenamesByCountry();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage("*'CA'*forenames.json*wikidata.json*");
    }

    [Fact]
    public void LoadSurnamesByCountry_WithACountryInBothFiles_Throws()
    {
        CuratedJsonDataService service = ServiceForNames(
            """{"CA":{"surnames":[{"name":"Otieno"}]}}"""
        );

        Action act = () => service.LoadSurnamesByCountry();

        act.Should()
            .Throw<InvalidDataException>()
            .WithMessage("*'CA'*surnames.json*wikidata.json*");
    }

    [Theory]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("""{"KE":{"forenames":[{"name":"Grace"}]}}""")]
    [InlineData("""{"KE":{"forenames":[{"name":null,"gender":"F"}]}}""")]
    [InlineData("""{"KE":{"surnames":[{}]}}""")]
    public void LoadNames_WithAnInvalidWikidataFile_Throws(string json)
    {
        CuratedJsonDataService service = ServiceForNames(json);

        Action loadForenames = () => service.LoadForenamesByCountry();
        Action loadSurnames = () => service.LoadSurnamesByCountry();

        loadForenames.Should().Throw<InvalidDataException>().WithMessage("*wikidata.json*");
        loadSurnames.Should().Throw<InvalidDataException>().WithMessage("*wikidata.json*");
    }

    [Fact]
    public void LoadNames_WithoutTheWikidataFile_Throws()
    {
        CuratedJsonDataService service = ServiceForNames(null);

        Action loadForenames = () => service.LoadForenamesByCountry();
        Action loadSurnames = () => service.LoadSurnamesByCountry();

        loadForenames.Should().Throw<FileNotFoundException>().WithMessage("*wikidata.json*");
        loadSurnames.Should().Throw<FileNotFoundException>().WithMessage("*wikidata.json*");
    }
}
