using Biergarten.Pipeline.Domain.Models.Cities;

namespace Biergarten.Pipeline.Tests;

/// <summary>Sample citations for test cities.</summary>
public static class TestSources
{
    public static Citation Article(
        string title = "Montreal",
        string language = "en",
        long revisionId = 1001
    ) =>
        new(
            title,
            "Wikipedia, The Free Encyclopedia",
            $"https://{language}.wikipedia.org/w/index.php?title={title}&oldid={revisionId}",
            new DateOnly(2026, 11, 26),
            $"Wikipedia contributors, \"{title},\" Wikipedia, The Free Encyclopedia. "
                + $"Accessed: Nov. 26, 2026. [Online]. Available: "
                + $"https://{language}.wikipedia.org/w/index.php?title={title}&oldid={revisionId}",
            new WikipediaRevision(language, revisionId)
        );

    public static Citation GeoNames { get; } =
        new(
            "Cities with a population of 5000 or more (cities5000.zip)",
            "GeoNames",
            "https://download.geonames.org/export/dump/",
            new DateOnly(2026, 11, 26),
            "GeoNames, \"Cities with a population of 5000 or more (cities5000.zip),\" GeoNames. "
                + "Accessed: Nov. 26, 2026. [Online]. Available: https://download.geonames.org/export/dump/"
        );
}
