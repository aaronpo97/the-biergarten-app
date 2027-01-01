using System.Globalization;
using System.Text;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     Generates content from an FNV-1a hash of the inputs, and does not use a model or the
///     network.
/// </summary>
/// <remarks>The same inputs always give the same output.</remarks>
public sealed class MockDataGenerator : IDataGenerator
{
    private const ulong FnvOffsetBasis = 14695981039346656037;
    private const ulong FnvPrime = 1099511628211;
    private const ulong NounHashStride = 7;
    private const ulong DescriptionHashStride = 13;
    private const ulong BioHashStride = 11;
    private const ulong ActivityWeightHashStride = 17;
    private const ulong ActivityWeightHashRange = 1000;
    private const ulong AbvHashStride = 19;
    private const ulong IbuHashStride = 23;
    private const ulong StrengthHashRange = 1000;
    private static readonly string[] BreweryAdjectives =
    [
        "Craft",
        "Heritage",
        "Local",
        "Artisan",
        "Pioneer",
        "Golden",
        "Modern",
        "Classic",
        "Summit",
        "Northern",
        "Riverstone",
        "Barrel",
        "Hinterland",
        "Harbor",
        "Wild",
        "Granite",
        "Copper",
        "Maple",
    ];
    private static readonly string[] BreweryNouns =
    [
        "Brewing Co.",
        "Brewery",
        "Bier Haus",
        "Taproom",
        "Works",
        "House",
        "Fermentery",
        "Ale Co.",
        "Cellars",
        "Collective",
        "Project",
        "Foundry",
        "Malthouse",
        "Public House",
        "Co-op",
        "Lab",
        "Beer Hall",
        "Guild",
    ];
    private static readonly string[] BreweryDescriptions =
    [
        "Handcrafted pale ales and seasonal IPAs with local ingredients.",
        "Traditional lagers and experimental sours in small batches.",
        "Award-winning stouts and wildly hoppy blonde ales.",
        "Craft brewery specializing in Belgian-style triples and dark porters.",
        "Modern brewery blending tradition with bold experimental flavors.",
        "Neighborhood-focused taproom pouring crisp pilsners and citrusy pale ales.",
        "Small-batch brewery known for barrel-aged releases and smoky lagers.",
        "Independent brewhouse pairing farmhouse ales with rotating food pop-ups.",
        "Community brewpub making balanced bitters, saisons, and hazy IPAs.",
        "Experimental nanobrewery exploring local yeast and regional grains.",
        "Family-run brewery producing smooth amber ales and robust porters.",
        "Urban brewery crafting clean lagers and bright, fruit-forward sours.",
        "Riverfront brewhouse featuring oak-matured ales and seasonal blends.",
        "Modern taproom focused on sessionable lagers and classic pub styles.",
        "Brewery rooted in tradition with a lineup of malty reds and crisp lagers.",
        "Creative brewery offering rotating collaborations and limited draft-only pours.",
        "Locally inspired brewery serving approachable ales with bold hop character.",
        "Destination taproom known for balanced IPAs and cocoa-rich stouts.",
    ];
    private static readonly string[] BeerPrefixes =
    [
        "Harbour",
        "Lantern",
        "Ironbark",
        "Foghorn",
        "Millrace",
        "Stonecutter",
        "Winterfell",
        "Tidewater",
        "Cobbler's",
        "Quarry",
        "Beacon",
        "Hearth",
    ];
    private static readonly string[] BeerDescriptions =
    [
        "Clean and bright, with a dry finish.",
        "Soft on the palate, finishing with a gentle bitterness.",
        "Full-bodied, with a slow, warming finish.",
        "Light and crisp, built for a long afternoon.",
        "Deep in colour, with a roasted edge.",
        "Fragrant and lively, with a quick, snappy finish.",
    ];
    private static readonly string[] Usernames =
    [
        "hopseeker",
        "malttrail",
        "yeastwhisper",
        "lagerlane",
        "barrelbound",
        "foamfinder",
        "taphunter",
        "graingeist",
        "brewscout",
        "aleatlas",
        "caskcompass",
        "hopsandmaps",
        "mashpilot",
        "pintnomad",
        "fermentfriend",
        "stoutsignal",
        "sessionwander",
        "kettlekeeper",
    ];
    private static readonly string[] Bios =
    [
        "Always chasing balanced IPAs and crisp lagers across local taprooms.",
        "Weekend brewery explorer with a soft spot for dark, roasty stouts.",
        "Documenting tiny brewpubs, fresh pours, and unforgettable beer gardens.",
        "Fan of farmhouse ales, food pairings, and long tasting flights.",
        "Collecting favorite pilsners one city at a time.",
        "Hops-first drinker who still saves room for classic malt-forward styles.",
        "Finding hidden tap lists and sharing the best seasonal releases.",
        "Brewery road-tripper focused on local ingredients and clean fermentation.",
        "Always comparing house lagers and ranking patio pint vibes.",
        "Curious about yeast strains, barrel programs, and cellar experiments.",
        "Believes every neighborhood deserves a great community taproom.",
        "Looking for session beers that taste great from first sip to last.",
        "Belgian ale enthusiast who never skips a new saison.",
        "Hazy IPA critic with deep respect for a perfectly clear pilsner.",
        "Visits breweries for the stories, stays for the flagship pours.",
        "Craft beer fan mapping tasting notes and favorite brew routes.",
        "Always ready to trade recommendations for underrated local breweries.",
        "Keeping a running list of must-try collab releases and tap takeovers.",
    ];

    /// <inheritdoc />
    public string ModelName => "mock";

    /// <inheritdoc />
    public string? BrewerySystemPrompt => null;

    /// <inheritdoc />
    public string? UserSystemPrompt => null;

    /// <inheritdoc />
    public string? BeerSystemPrompt => null;

    /// <inheritdoc />
    /// <remarks>
    ///     Each name contains the style name, so two beers of one brewery have different names if
    ///     their styles are different. The call throws <see cref="InvalidOperationException" />
    ///     when the style has no ABV or IBU range.
    /// </remarks>
    public GenerationCall<GeneratedBeer> PrepareBeer(
        ExportedBrewery brewery,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames
    ) => new(null, _ => Task.FromResult(GenerateBeer(brewery, style)));

    /// <inheritdoc />
    public GenerationCall<GeneratedBrewery> PrepareBrewery(EnrichedCity city, BreweryBrief brief) =>
        new(null, _ => Task.FromResult(GenerateBrewery(city)));

    /// <inheritdoc />
    public GenerationCall<GeneratedUser> PrepareUser(
        City city,
        UserPersona persona,
        SampledName name
    ) => new(null, _ => Task.FromResult(GenerateUser(city, persona, name)));

    private static GeneratedBeer GenerateBeer(ExportedBrewery brewery, BeerStyle style)
    {
        if (
            style
            is not {
                MinAbv: { } minAbv,
                MaxAbv: { } maxAbv,
                MinIbu: { } minIbu,
                MaxIbu: { } maxIbu
            }
        )
            throw new InvalidOperationException(
                $"Cannot generate a mock beer for style '{style.StyleName}': "
                    + "it needs both ABV and IBU ranges."
            );

        ulong hash = DeterministicHash(
            brewery.BreweryId.ToString(CultureInfo.InvariantCulture),
            brewery.Brewery.NameEn,
            style.StyleName
        );
        string prefix = Pick(BeerPrefixes, hash);
        string description = Pick(BeerDescriptions, hash / DescriptionHashStride);
        decimal abvFraction =
            (decimal)(hash / AbvHashStride % StrengthHashRange) / StrengthHashRange;
        decimal ibuFraction =
            (decimal)(hash / IbuHashStride % StrengthHashRange) / StrengthHashRange;
        decimal abv = decimal.Round(minAbv + (maxAbv - minAbv) * abvFraction, 2);
        int ibu = (int)decimal.Round(minIbu + (maxIbu - minIbu) * ibuFraction);
        return new GeneratedBeer(
            $"{prefix} {style.StyleName}",
            $"{description} A {style.StyleName} from {brewery.Brewery.NameEn}.",
            abv,
            ibu
        );
    }

    private static GeneratedBrewery GenerateBrewery(EnrichedCity city)
    {
        City location = city.City;
        ulong hash = DeterministicHash(location.CityName, location.Country);
        string adjective = Pick(BreweryAdjectives, hash);
        string noun = Pick(BreweryNouns, hash / NounHashStride);
        string baseDescription = Pick(BreweryDescriptions, hash / DescriptionHashStride);
        string name = $"{location.CityName} {adjective} {noun}";
        string stateSuffix =
            location.StateProvince.Length == 0 ? string.Empty : $", {location.StateProvince}";
        string countrySuffix =
            location.Country.Length == 0 ? string.Empty : $", {location.Country}";
        string description =
            $"{baseDescription} Located in {location.CityName}{stateSuffix}{countrySuffix}.";
        return new GeneratedBrewery(name, description, name, description);
    }

    private static GeneratedUser GenerateUser(City city, UserPersona persona, SampledName name)
    {
        ulong hash = DeterministicHash(
            city.CityName,
            city.Country,
            persona.Name,
            name.FirstName,
            name.LastName
        );
        string username = Pick(Usernames, hash);
        string bio = Pick(Bios, hash / BioHashStride);
        double activityWeight =
            (double)(hash / ActivityWeightHashStride % ActivityWeightHashRange)
            / ActivityWeightHashRange;
        return new GeneratedUser(username, bio, activityWeight);
    }

    private static string Pick(string[] catalog, ulong hash) =>
        catalog[(int)(hash % (ulong)catalog.Length)];

    private static ulong DeterministicHash(params string[] parts)
    {
        ulong hash = FnvOffsetBasis;
        foreach (string part in parts)
        {
            foreach (byte value in Encoding.UTF8.GetBytes(part))
            {
                hash ^= value;
                hash *= FnvPrime;
            }
            hash ^= 0xFF;
            hash *= FnvPrime;
        }
        return hash;
    }
}
