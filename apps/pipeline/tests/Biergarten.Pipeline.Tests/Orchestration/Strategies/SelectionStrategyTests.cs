using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Orchestration.Strategies;

namespace Biergarten.Pipeline.Tests.Orchestration.Strategies;

public class SelectionStrategyTests
{
    [Fact]
    public void RandomUserPersonaStrategy_WithNoPersonas_Throws()
    {
        Action select = () => new RandomUserPersonaStrategy(new Random(1)).Select([]);

        select.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void RandomUserPersonaStrategy_WithTheSameSeed_SelectsTheSamePersonas()
    {
        IReadOnlyList<UserPersona> personas = Personas(5);
        RandomUserPersonaStrategy first = new(new Random(42));
        RandomUserPersonaStrategy second = new(new Random(42));

        Enumerable
            .Range(0, 20)
            .Select(_ => first.Select(personas))
            .Should()
            .Equal(Enumerable.Range(0, 20).Select(_ => second.Select(personas)));
    }

    [Fact]
    public void RandomUserPersonaStrategy_SelectsFromThePersonas()
    {
        IReadOnlyList<UserPersona> personas = Personas(3);
        RandomUserPersonaStrategy strategy = new(new Random(1));

        Enumerable
            .Range(0, 50)
            .Select(_ => strategy.Select(personas))
            .Should()
            .OnlyContain(persona => personas.Contains(persona));
    }

    [Fact]
    public void RandomCitySamplingStrategy_SelectsTheRequestedNumberOfDifferentCities()
    {
        IReadOnlyList<City> cities = Cities(10);

        IReadOnlyList<City> sampled = new RandomCitySamplingStrategy(new Random(1)).Sample(
            cities,
            4
        );

        sampled.Should().HaveCount(4).And.OnlyHaveUniqueItems();
        sampled.Should().OnlyContain(city => cities.Contains(city));
    }

    [Fact]
    public void RandomCitySamplingStrategy_WhenCountExceedsTheCities_SelectsAllOfThem()
    {
        IReadOnlyList<City> cities = Cities(3);

        new RandomCitySamplingStrategy(new Random(1))
            .Sample(cities, 50)
            .Should()
            .BeEquivalentTo(cities);
    }

    [Fact]
    public void RandomCitySamplingStrategy_WithTheSameSeed_SelectsTheSameCities()
    {
        IReadOnlyList<City> cities = Cities(10);

        new RandomCitySamplingStrategy(new Random(42))
            .Sample(cities, 5)
            .Should()
            .Equal(new RandomCitySamplingStrategy(new Random(42)).Sample(cities, 5));
    }

    [Fact]
    public void RandomCitySamplingStrategy_WithNegativeCount_Throws()
    {
        Action sample = () => new RandomCitySamplingStrategy(new Random(1)).Sample(Cities(3), -1);

        sample.Should().Throw<ArgumentOutOfRangeException>();
    }

    private static IReadOnlyList<UserPersona> Personas(int count) =>
        [
            .. Enumerable
                .Range(0, count)
                .Select(index => new UserPersona($"Persona {index}", "Drinks beer.", ["IPA"])),
        ];

    private static IReadOnlyList<City> Cities(int count) =>
        [
            .. Enumerable
                .Range(0, count)
                .Select(index => new City(
                    $"City {index}",
                    "Quebec",
                    "CA-QC",
                    "Canada",
                    "CA",
                    -73.5673,
                    45.5017,
                    ["fr"],
                    PostalCodeSpec.Empty,
                    [TestSources.Article($"City {index}")],
                    [TestSources.GeoNames]
                )),
        ];
}
