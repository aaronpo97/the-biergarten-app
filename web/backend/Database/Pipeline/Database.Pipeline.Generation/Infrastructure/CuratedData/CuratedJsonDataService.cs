using System.Text.Json;
using System.Text.Json.Serialization;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Cities;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>Loads curated reference data from the JSON files at <see cref="CuratedDataFilePaths" />, caching each file's result after first load.</summary>
public sealed class CuratedJsonDataService(CuratedDataFilePaths paths) : ICuratedDataService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };
    private IReadOnlyList<BeerStyle>? _beerStyles;
    private IReadOnlyList<City>? _cities;
    private IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>>? _forenames;
    private IReadOnlyList<UserPersona>? _personas;
    private IReadOnlyDictionary<string, IReadOnlyList<string>>? _surnames;

    /// <exception cref="FileNotFoundException">Thrown when the locations file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file's root is not a JSON object.</exception>
    public IReadOnlyList<City> LoadCities()
    {
        if (_cities is not null)
            return _cities;

        LocationsFile file =
            Read<LocationsFile>(paths.LocationsPath)
            ?? throw new InvalidDataException(
                $"Invalid locations JSON in '{paths.LocationsPath}': the root must be an object."
            );
        _cities =
        [
            .. file.Cities.Select(city => new City(
                city.City,
                city.StateProvince,
                city.Iso31662,
                city.Country,
                city.Iso31661,
                city.Longitude,
                city.Latitude,
                city.LocalLanguages ?? [],
                city.PostalCode is null
                    ? PostalCodeSpec.Empty
                    : new PostalCodeSpec(
                        city.PostalCode.CountryFormatRegex ?? string.Empty,
                        city.PostalCode.CityRegex ?? [],
                        city.PostalCode.Examples ?? []
                    )
            )),
        ];
        return _cities;
    }

    /// <exception cref="FileNotFoundException">Thrown when the personas file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file's root is not a JSON array.</exception>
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

    /// <returns>Forename entries keyed by ISO 3166-1 alpha-2 country code; entries with no usable name text are dropped.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the forenames file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file's root is not a JSON object keyed by country code.</exception>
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
        _forenames = loaded.ToDictionary(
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
        return _forenames;
    }

    /// <returns>Surnames keyed by ISO 3166-1 alpha-2 country code; entries with no usable name text are dropped.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the surnames file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file's root is not a JSON object keyed by country code.</exception>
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
        _surnames = loaded.ToDictionary(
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
        return _surnames;
    }

    /// <exception cref="FileNotFoundException">Thrown when the beer styles file does not exist.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file's root is not a JSON array.</exception>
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

    private static T? Read<T>(string path)
    {
        if (File.Exists(path) is false)
            throw new FileNotFoundException($"Curated data file not found: '{path}'", path);
        using FileStream stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<T>(stream, SerializerOptions);
    }

    private static string FirstOrEmpty(List<string>? romanized, List<string>? localized) =>
        romanized?.FirstOrDefault() ?? localized?.FirstOrDefault() ?? string.Empty;

    private sealed record LocationsFile(List<CityDto> Cities);

    private sealed record CityDto(
        string City,
        string StateProvince,
        [property: JsonPropertyName("iso3166_2")] string Iso31662,
        string Country,
        [property: JsonPropertyName("iso3166_1")] string Iso31661,
        double Longitude,
        double Latitude,
        List<string>? LocalLanguages,
        PostalCodeDto? PostalCode
    );

    private sealed record PostalCodeDto(
        string? CountryFormatRegex,
        [property: JsonPropertyName("city_regex")] List<string>? CityRegex,
        List<string>? Examples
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
