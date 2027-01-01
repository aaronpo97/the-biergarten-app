using System.Reflection;
using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Common;
using NetArchTest.Rules;
using TestResult = NetArchTest.Rules.TestResult;

namespace Biergarten.Api.Features.Tests.Architecture;

/// <summary>Enforces the boundaries between the slices of <c>Biergarten.Api.Features</c>.</summary>
/// <remarks>
///     The slices share one assembly, so the compiler cannot enforce the boundaries. NetArchTest
///     reads compiled IL, so it does not find a reference that exists only in source, for example
///     in <c>nameof</c>.
/// </remarks>
public class SliceBoundaryTests
{
    private const string FeaturesNamespace = "Biergarten.Api.Features";

    private static readonly string[] Slices =
    [
        "Beers",
        "Breweries",
        "Emails",
        "Locations",
        "PhotoUpload",
        "Users",
    ];

    /// <summary>The permitted dependencies between slices.</summary>
    /// <remarks>
    ///     Users sends <c>UploadPhotoCommand</c> for avatars and cover photos. Emails handles the
    ///     notifications that Users publishes.
    /// </remarks>
    private static readonly Dictionary<string, string[]> AllowedDependencies = new()
    {
        ["Users"] = ["PhotoUpload"],
        ["Emails"] = ["Users"],
    };

    private static readonly Assembly FeaturesAssembly = typeof(ResponseBody).Assembly;

    public static TheoryData<string> SliceNames => new(Slices);

    [Theory]
    [MemberData(nameof(SliceNames))]
    public void Slice_DependsOnNoOtherSlice_ExceptTheAllowedOnes(string slice)
    {
        string[] forbidden = Slices
            .Where(other => other != slice)
            .Except(AllowedDependencies.GetValueOrDefault(slice, []))
            .Select(other => $"{FeaturesNamespace}.{other}")
            .ToArray();

        TestResult result = Types
            .InAssembly(FeaturesAssembly)
            .That()
            .ResideInNamespace($"{FeaturesNamespace}.{slice}")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        FailingTypeNames(result)
            .Should()
            .BeEmpty($"the {slice} slice may use only {string.Join(", ", AllowedOrNone(slice))}");
    }

    [Fact]
    public void Common_DependsOnNoSlice()
    {
        TestResult result = Types
            .InAssembly(FeaturesAssembly)
            .That()
            .ResideInNamespace($"{FeaturesNamespace}.Common")
            .ShouldNot()
            .HaveDependencyOnAny(Slices.Select(slice => $"{FeaturesNamespace}.{slice}").ToArray())
            .GetResult();

        FailingTypeNames(result)
            .Should()
            .BeEmpty("Common holds cross-slice code that every slice uses");
    }

    [Fact]
    public void Domain_DependsOnNoFeatureOrDataAccessCode()
    {
        TestResult result = Types
            .InAssembly(typeof(BreweryPost).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                FeaturesNamespace,
                "Biergarten.Data",
                "Dapper",
                "Microsoft.Data.SqlClient",
                "Microsoft.AspNetCore"
            )
            .GetResult();

        FailingTypeNames(result)
            .Should()
            .BeEmpty("the domain model knows nothing about how it is stored or served");
    }

    private static string[] AllowedOrNone(string slice) =>
        AllowedDependencies.TryGetValue(slice, out string[]? allowed)
            ? ["its own types", .. allowed.Select(other => $"the {other} slice")]
            : ["its own types"];

    private static IEnumerable<string> FailingTypeNames(TestResult result) =>
        result.IsSuccessful ? [] : result.FailingTypes.Select(type => type.FullName);
}
