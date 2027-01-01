using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>
///     Loads curated reference data from JSON files and caches the result of each file.
/// </summary>
public sealed class CuratedJsonDataService(CuratedDataFilePaths paths) : ICuratedDataService
{
    private const string WikipediaIdPrefix = "wp:";
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };
    private static readonly JsonSerializerOptions StrictSerializerOptions = new(SerializerOptions)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };
    private IReadOnlyList<BeerStyle>? _beerStyles;
    private IReadOnlyList<City>? _cities;
    private IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>>? _forenames;
    private IReadOnlyList<UserPersona>? _personas;
    private IReadOnlyDictionary<string, IReadOnlyList<string>>? _surnames;
    private Dictionary<string, WikidataCountryDto>? _wikidataNames;

    /// <summary>
    ///     Validates the locations and citations files against their JSON Schemas and returns the
    ///     cities.
    /// </summary>
    /// <remarks>The method joins each citation ID to its entry in the citations file.</remarks>
    /// <exception cref="FileNotFoundException">
    ///     Thrown when a data file or a schema file does not exist.
    /// </exception>
    /// <exception cref="InvalidDataException">
    ///     Thrown when a file does not match its schema, or when a city refers to an unknown
    ///     citation ID. This exception also occurs when the ID of a Wikipedia citation does not
    ///     agree with its language, revision ID and permalink.
    /// </exception>
    public IReadOnlyList<City> LoadCities()
    {
        if (_cities is not null)
            return _cities;

        CuratedJsonSchemas schemas = CuratedJsonSchemas.Load(
            paths.LocationsSchemaPath,
            paths.CitationsSchemaPath
        );

        using JsonDocument citationsDocument = ReadDocument(paths.CitationsPath);
        CuratedJsonSchemas.Validate(
            citationsDocument.RootElement,
            schemas.Citations,
            paths.CitationsPath
        );
        Dictionary<string, Citation> citations = (
            citationsDocument.RootElement.Deserialize<Dictionary<string, CitationDto>>(
                SerializerOptions
            ) ?? throw SchemaPassedButEmpty(paths.CitationsPath)
        ).ToDictionary(entry => entry.Key, entry => ToCitation(entry.Key, entry.Value));

        using JsonDocument locationsDocument = ReadDocument(paths.LocationsPath);
        JsonElement locationsRoot = locationsDocument.RootElement;
        CuratedJsonSchemas.Validate(
            locationsRoot,
            schemas.Locations,
            paths.LocationsPath,
            location => DescribeCity(locationsRoot, location)
        );
        List<CityDto> cities =
            locationsRoot.Deserialize<List<CityDto>>(SerializerOptions)
            ?? throw SchemaPassedButEmpty(paths.LocationsPath);

        _cities = [.. cities.Select(city => ToCity(city, citations))];
        return _cities;
    }

    private City ToCity(CityDto city, Dictionary<string, Citation> citations)
    {
        string where = $"city '{city.City}' ({city.Iso31662}) in '{paths.LocationsPath}'";
        PostalCodeDto postal = city.PostalCode;
        return new City(
            city.City,
            city.StateProvince,
            city.Iso31662,
            city.Country,
            city.Iso31661,
            city.Longitude,
            city.Latitude,
            city.LocalLanguages,
            new PostalCodeSpec(
                postal.CountryFormatRegex,
                postal.CityRegex,
                postal.Examples,
                postal.Method,
                [
                    .. postal.Sources.Select(id =>
                        Lookup(citations, id, where, "postal_code.sources")
                    ),
                ]
            ),
            [
                .. city.Sources.Select(id =>
                {
                    Citation source = Lookup(citations, id, where, "sources");

                    return source.Revision is not null
                        ? source
                        : throw new InvalidDataException(
                            $"Source '{id}' in 'sources' for {where} is not a Wikipedia revision."
                        );
                }),
            ],
            [.. city.LocationSources.Select(id => Lookup(citations, id, where, "location_sources"))]
        );
    }

    private Citation Lookup(
        Dictionary<string, Citation> citations,
        string id,
        string where,
        string field
    ) =>
        citations.TryGetValue(id, out Citation? citation)
            ? citation
            : throw new InvalidDataException(
                $"Unknown citation id '{id}' in '{field}' for {where}: "
                    + $"'{paths.CitationsPath}' has no such entry."
            );

    private Citation ToCitation(string id, CitationDto dto)
    {
        bool isWikipediaId = id.StartsWith(WikipediaIdPrefix, StringComparison.Ordinal);
        bool hasRevision = dto.Language is not null || dto.RevisionId is not null;
        if (isWikipediaId != hasRevision)
            throw new InvalidDataException(
                $"Citation '{id}' in '{paths.CitationsPath}': a wp: ID must hold a Wikipedia "
                    + "revision, and only a wp: ID can hold one."
            );
        if (hasRevision is false)
            return new Citation(dto.Title, dto.Publisher, dto.Url, dto.Accessed, dto.Ieee);

        WikipediaRevision revision = new(dto.Language!, dto.RevisionId!.Value);
        string revisionText = revision.RevisionId.ToString(CultureInfo.InvariantCulture);
        string expectedId = $"{WikipediaIdPrefix}{revision.Language}:{revisionText}";
        if (
            id != expectedId
            || dto.Url.StartsWith(
                $"https://{revision.Language}.wikipedia.org/",
                StringComparison.Ordinal
            )
                is false
            || dto.Url.EndsWith($"&oldid={revisionText}", StringComparison.Ordinal) is false
        )
            throw new InvalidDataException(
                $"Citation '{id}' in '{paths.CitationsPath}' does not agree with its fields: "
                    + $"expected ID '{expectedId}' and a {revision.Language}.wikipedia.org "
                    + $"permalink ending in '&oldid={revisionText}', got url '{dto.Url}'."
            );
        return new Citation(dto.Title, dto.Publisher, dto.Url, dto.Accessed, dto.Ieee, revision);
    }

    private static string? DescribeCity(JsonElement locations, string location)
    {
        string[] parts = location.Split('/', 3);
        if (
            parts.Length < 2
            || int.TryParse(parts[1], CultureInfo.InvariantCulture, out int index) is false
            || index >= locations.GetArrayLength()
            || locations[index].ValueKind != JsonValueKind.Object
            || locations[index].TryGetProperty("city", out JsonElement name) is false
            || name.ValueKind != JsonValueKind.String
        )
            return null;
        return $"city '{name.GetString()}'";
    }

    private static InvalidDataException SchemaPassedButEmpty(string path) =>
        new($"'{path}' matched its schema but deserialized to null.");

    private static JsonDocument ReadDocument(string path)
    {
        if (File.Exists(path) is false)
            throw new FileNotFoundException($"Curated data file not found: '{path}'", path);
        using FileStream stream = File.OpenRead(path);
        return JsonDocument.Parse(stream);
    }

    /// <exception cref="FileNotFoundException">
    ///     Thrown when the personas file does not exist.
    /// </exception>
    /// <exception cref="InvalidDataException">
    ///     Thrown when the root of the file is not a JSON array.
    /// </exception>
    public IReadOnlyList<UserPersona> LoadPersonas()
    {
        if (_personas is not null)
            return _personas;

        List<PersonaDto> loaded =
            Read<List<PersonaDto>>(paths.PersonasPath)
            ?? throw new InvalidDataException(
                $"Invalid personas JSON in '{paths.PersonasPath}': the root must be an array."
            );
        _personas =
        [
            .. loaded.Select(persona => new UserPersona(
                persona.Name,
                persona.Description,
                persona.StyleAffinities ?? []
            )),
        ];
        return _personas;
    }

    /// <returns>
    ///     The forenames for each ISO 3166-1 alpha-2 country code. The result does not contain
    ///     entries with an empty name.
    /// </returns>
    /// <exception cref="FileNotFoundException">
    ///     Thrown when the forenames file or the Wikidata names file does not exist.
    /// </exception>
    /// <exception cref="InvalidDataException">
    ///     Thrown when a file is invalid, or when the two files contain forenames for the same
    ///     country.
    /// </exception>
    public IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> LoadForenamesByCountry()
    {
        if (_forenames is not null)
            return _forenames;

        Dictionary<string, List<ForenameRegionDto>> loaded =
            Read<Dictionary<string, List<ForenameRegionDto>>>(paths.ForenamesPath)
            ?? throw new InvalidDataException(
                $"Invalid forenames JSON in '{paths.ForenamesPath}': the root must be an object "
                    + "keyed by country code."
            );
        Dictionary<string, IReadOnlyList<ForenameEntry>> forenames = loaded.ToDictionary(
            entry => entry.Key,
            entry =>
                (IReadOnlyList<ForenameEntry>)
                    [
                        .. entry
                            .Value.SelectMany(region => region.Names ?? [])
                            .Select(name => new ForenameEntry(
                                FirstOrEmpty(name.Romanized, name.Localized),
                                name.Gender ?? string.Empty
                            ))
                            .Where(name => name.Name.Length > 0),
                    ]
        );
        AddWikidataNames(
            forenames,
            paths.ForenamesPath,
            country => country.Forenames?.Select(name => new ForenameEntry(name.Name, name.Gender))
        );
        _forenames = forenames;
        return _forenames;
    }

    /// <returns>
    ///     The surnames for each ISO 3166-1 alpha-2 country code. The result does not contain
    ///     entries with an empty name.
    /// </returns>
    /// <exception cref="FileNotFoundException">
    ///     Thrown when the surnames file or the Wikidata names file does not exist.
    /// </exception>
    /// <exception cref="InvalidDataException">
    ///     Thrown when a file is invalid, or when the two files contain surnames for the same
    ///     country.
    /// </exception>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> LoadSurnamesByCountry()
    {
        if (_surnames is not null)
            return _surnames;

        Dictionary<string, List<SurnameDto>> loaded =
            Read<Dictionary<string, List<SurnameDto>>>(paths.SurnamesPath)
            ?? throw new InvalidDataException(
                $"Invalid surnames JSON in '{paths.SurnamesPath}': the root must be an object "
                    + "keyed by country code."
            );
        Dictionary<string, IReadOnlyList<string>> surnames = loaded.ToDictionary(
            entry => entry.Key,
            entry =>
                (IReadOnlyList<string>)
                    [
                        .. entry
                            .Value.Select(surname =>
                                FirstOrEmpty(surname.Romanized, surname.Localized)
                            )
                            .Where(surname => surname.Length > 0),
                    ]
        );
        AddWikidataNames(
            surnames,
            paths.SurnamesPath,
            country => country.Surnames?.Select(name => name.Name)
        );
        _surnames = surnames;
        return _surnames;
    }

    private void AddWikidataNames<T>(
        Dictionary<string, IReadOnlyList<T>> names,
        string namesPath,
        Func<WikidataCountryDto, IEnumerable<T>?> select
    )
    {
        foreach ((string code, WikidataCountryDto country) in LoadWikidataNames())
        {
            if (select(country) is not { } additions)
                continue;

            if (names.TryAdd(code, [.. additions]) is false)
                throw new InvalidDataException(
                    $"Country '{code}' has names in both '{namesPath}' and "
                        + $"'{paths.WikidataNamesPath}'."
                );
        }
    }

    private Dictionary<string, WikidataCountryDto> LoadWikidataNames()
    {
        if (_wikidataNames is not null)
            return _wikidataNames;

        try
        {
            _wikidataNames =
                Read<Dictionary<string, WikidataCountryDto>>(
                    paths.WikidataNamesPath,
                    StrictSerializerOptions
                )
                ?? throw new InvalidDataException(
                    $"Invalid Wikidata names JSON in '{paths.WikidataNamesPath}': the root must be "
                        + "an object keyed by country code."
                );
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                $"Invalid Wikidata names JSON in '{paths.WikidataNamesPath}': {exception.Message}",
                exception
            );
        }
        return _wikidataNames;
    }

    /// <exception cref="FileNotFoundException">
    ///     Thrown when the beer styles file does not exist.
    /// </exception>
    /// <exception cref="InvalidDataException">
    ///     Thrown when the root of the file is not a JSON array.
    /// </exception>
    public IReadOnlyList<BeerStyle> LoadBeerStyles()
    {
        if (_beerStyles is not null)
            return _beerStyles;

        List<BeerStyleDto> loaded =
            Read<List<BeerStyleDto>>(paths.BeerStylesPath)
            ?? throw new InvalidDataException(
                $"Invalid beer styles JSON in '{paths.BeerStylesPath}': the root must be an array."
            );
        _beerStyles =
        [
            .. loaded.Select(style => new BeerStyle(
                style.Name,
                style.Description,
                style.WikipediaLink,
                style.MinAbv,
                style.MaxAbv,
                style.MinIbu,
                style.MaxIbu
            )),
        ];
        return _beerStyles;
    }

    private static T? Read<T>(string path, JsonSerializerOptions? options = null)
    {
        if (File.Exists(path) is false)
            throw new FileNotFoundException($"Curated data file not found: '{path}'", path);
        using FileStream stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<T>(stream, options ?? SerializerOptions);
    }

    private static string FirstOrEmpty(List<string>? romanized, List<string>? localized) =>
        romanized?.FirstOrDefault() ?? localized?.FirstOrDefault() ?? string.Empty;

    /// <summary>One city in the locations file.</summary>
    /// <remarks>
    ///     Required fields are not nullable here and in <see cref="CitationDto" />, because
    ///     <see cref="LoadCities" /> validates each file before it deserializes the file.
    /// </remarks>
    private sealed record CityDto(
        string City,
        string StateProvince,
        [property: JsonPropertyName("iso3166_2")] string Iso31662,
        string Country,
        [property: JsonPropertyName("iso3166_1")] string Iso31661,
        double Longitude,
        double Latitude,
        List<string> LocalLanguages,
        PostalCodeDto PostalCode,
        List<string> Sources,
        List<string> LocationSources
    );

    private sealed record PostalCodeDto(
        string CountryFormatRegex,
        [property: JsonPropertyName("city_regex")] List<string> CityRegex,
        List<string> Examples,
        string Method,
        List<string> Sources
    );

    /// <param name="Language">
    ///     The value is <see langword="null" /> for sources that are not Wikipedia revisions.
    /// </param>
    /// <param name="RevisionId">
    ///     The value is <see langword="null" /> for sources that are not Wikipedia revisions.
    /// </param>
    private sealed record CitationDto(
        string Title,
        string? Language,
        string Publisher,
        string Url,
        long? RevisionId,
        DateOnly Accessed,
        string Ieee
    );

    private sealed record PersonaDto(
        string Name,
        string Description,
        List<string>? StyleAffinities
    );

    private sealed record ForenameRegionDto(List<ForenameDto>? Names);

    private sealed record ForenameDto(
        string? Gender,
        List<string>? Romanized,
        List<string>? Localized
    );

    private sealed record SurnameDto(List<string>? Romanized, List<string>? Localized);

    /// <summary>The names for one country.</summary>
    /// <remarks>
    ///     If the other curated file contains a list for the country, that list is absent here.
    /// </remarks>
    private sealed record WikidataCountryDto(
        List<WikidataForenameDto>? Forenames = null,
        List<WikidataSurnameDto>? Surnames = null
    );

    private sealed record WikidataForenameDto(string Name, string Gender);

    private sealed record WikidataSurnameDto(string Name);

    private sealed record BeerStyleDto(
        string Name,
        string Description,
        string? WikipediaLink,
        decimal? MinAbv,
        decimal? MaxAbv,
        int? MinIbu,
        int? MaxIbu
    );
}
