using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.CuratedData;

namespace Biergarten.Pipeline.Tests.Infrastructure.CuratedData;

public class CuratedJsonDataServiceTests
{
    private static CuratedJsonDataService CreateService()
    {
        string root = AppContext.BaseDirectory;

        return new CuratedJsonDataService(
            new CuratedDataFilePaths(
                Path.Combine(root, "Infrastructure", "CuratedData", "Json", "locations.json"),
                Path.Combine(root, "Infrastructure", "CuratedData", "Json", "personas.json"),
                Path.Combine(
                    root,
                    "Infrastructure",
                    "CuratedData",
                    "Json",
                    "forenames-by-country.json"
                ),
                Path.Combine(
                    root,
                    "Infrastructure",
                    "CuratedData",
                    "Json",
                    "surnames-by-country.json"
                ),
                Path.Combine(root, "Infrastructure", "CuratedData", "Json", "beer-styles.json")
            )
        );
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
}
