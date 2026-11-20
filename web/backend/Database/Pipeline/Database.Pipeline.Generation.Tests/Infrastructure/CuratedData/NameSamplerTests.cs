using AwesomeAssertions;
using Biergarten.Pipeline.Domain.Models.Users;
using Biergarten.Pipeline.Infrastructure.CuratedData;

namespace Biergarten.Pipeline.Tests.Infrastructure.CuratedData;

public class NameSamplerTests
{
    private static readonly Dictionary<string, IReadOnlyList<ForenameEntry>> Forenames = new()
    {
        ["CA"] = [new ForenameEntry("Marie", "F"), new ForenameEntry("Liam", "M")],
        ["XX"] = [],
    };

    private static readonly Dictionary<string, IReadOnlyList<string>> Surnames = new()
    {
        ["CA"] = ["Tremblay", "Gagnon"],
        ["XX"] = [],
    };

    [Fact]
    public void Sample_ReturnsAForenameAndSurnameFromTheCountryPool()
    {
        SampledName? name = NameSampler.Sample(Forenames, Surnames, "CA", new Random(1));

        name.Should().NotBeNull();
        new[] { "Marie", "Liam" }.Should().Contain(name!.FirstName);
        new[] { "Tremblay", "Gagnon" }.Should().Contain(name.LastName);
    }

    [Fact]
    public void Sample_CarriesTheGenderRecordedForTheForename()
    {
        for (int seed = 0; seed < 25; seed++)
        {
            SampledName name = NameSampler.Sample(Forenames, Surnames, "CA", new Random(seed))!;

            string expected = name.FirstName == "Marie" ? "F" : "M";
            name.Gender.Should().Be(expected);
        }
    }

    [Fact]
    public void Sample_IsDeterministicForAGivenSeed()
    {
        SampledName first = NameSampler.Sample(Forenames, Surnames, "CA", new Random(42))!;
        SampledName second = NameSampler.Sample(Forenames, Surnames, "CA", new Random(42))!;

        second.Should().Be(first);
    }

    [Theory]
    [InlineData("DE")]
    [InlineData("XX")]
    public void Sample_WithNoPoolForTheCountry_ReturnsNull(string iso3166_1)
    {
        NameSampler.Sample(Forenames, Surnames, iso3166_1, new Random(1)).Should().BeNull();
    }
}
