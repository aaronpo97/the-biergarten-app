using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Users;
using static System.FormattableString;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>
///     Parses and validates the JSON that a model returns for brewery, user and beer content.
/// </summary>
public static class GenerationValidation
{
    /// <summary>
    ///     The default maximum number of characters in one text for
    ///     <see cref="PrepareRegionContext" />.
    /// </summary>
    public const int DefaultMaxContextChars = 2000;

    /// <summary>
    ///     The maximum number of characters for all source extracts in one brewery prompt.
    /// </summary>
    /// <remarks>
    ///     The limit keeps the full prompt in the context window of a small local model. If a
    ///     prompt is too long, such a model removes its start and gives no error.
    /// </remarks>
    public const int DefaultMaxTotalContextChars = 6000;

    /// <summary>Returns the maximum number of characters for each extract.</summary>
    /// <remarks>
    ///     Each extract gets an equal share, so that one long article cannot use all the space. The
    ///     maximum is <see cref="DefaultMaxContextChars" />.
    /// </remarks>
    public static int ContextShare(int sourceCount, int totalChars = DefaultMaxTotalContextChars)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sourceCount);
        return Math.Min(DefaultMaxContextChars, totalChars / sourceCount);
    }

    private const int TruncationGuardDivisor = 2;

    /// <summary>
    ///     Replaces each group of white-space characters with one space and cuts the text to
    ///     <paramref name="maxChars" />.
    /// </summary>
    /// <remarks>If possible, the cut is at the end of a word.</remarks>
    public static string PrepareRegionContext(
        string regionContext,
        int maxChars = DefaultMaxContextChars
    )
    {
        string normalized = CondenseWhitespace(regionContext);
        if (normalized.Length <= maxChars)
            return normalized;
        normalized = normalized[..maxChars];
        int lastSpace = normalized.LastIndexOf(' ');
        if (lastSpace > maxChars / TruncationGuardDivisor)
            normalized = normalized[..lastSpace];
        return normalized + "...";
    }

    /// <summary>Parses and validates brewery content.</summary>
    /// <remarks>
    ///     Text before the JSON object is permitted. Extra keys, absent keys, empty fields and
    ///     schema placeholders, for example the value <c>"string"</c>, are errors.
    /// </remarks>
    /// <returns>
    ///     <see langword="null" /> when the content is valid. If the content is invalid, the value
    ///     is a description of the error that the generator can send to the model.
    /// </returns>
    public static string? ValidateBrewery(
        string raw,
        [NotNullWhen(true)] out GeneratedBrewery? brewery
    )
    {
        brewery = null;
        if (TryReadRoot(raw, out JsonElement root, out string? parseError) is false)
            return parseError;
        int keyCount = root.EnumerateObject().Count();
        if (keyCount != 4)
            return $"JSON object must contain exactly four keys, found {keyCount}";
        if (ReadRequiredString(root, "name_en", out string nameEn, out string? error) is false)
            return error;
        if (
            ReadRequiredString(root, "description_en", out string descriptionEn, out error) is false
        )
            return error;
        if (ReadRequiredString(root, "name_local", out string nameLocal, out error) is false)
            return error;
        if (
            ReadRequiredString(root, "description_local", out string descriptionLocal, out error)
            is false
        )
            return error;
        if (HasSchemaPlaceholder(nameEn, descriptionEn, nameLocal, descriptionLocal))
            return "JSON appears to be a schema placeholder, not content";

        brewery = new GeneratedBrewery(nameEn, descriptionEn, nameLocal, descriptionLocal);
        return null;
    }

    /// <summary>Parses and validates user content.</summary>
    /// <remarks>The <c>activity_weight</c> must be a number from 0 to 1.</remarks>
    /// <returns>
    ///     <see langword="null" /> when the content is valid. If the content is invalid, the value
    ///     is a description of the error that the generator can send to the model.
    /// </returns>
    public static string? ValidateUser(string raw, [NotNullWhen(true)] out GeneratedUser? user)
    {
        user = null;
        if (TryReadRoot(raw, out JsonElement root, out string? parseError) is false)
            return parseError;
        int keyCount = root.EnumerateObject().Count();
        if (keyCount != 3)
            return $"JSON object must contain exactly three keys, found {keyCount}";
        if (ReadRequiredString(root, "username", out string username, out string? error) is false)
            return error;
        if (ReadRequiredString(root, "bio", out string bio, out error) is false)
            return error;
        if (
            root.TryGetProperty("activity_weight", out JsonElement weightElement) is false
            || weightElement.ValueKind != JsonValueKind.Number
        )
            return "Missing or invalid numeric field: activity_weight";
        double activityWeight = weightElement.GetDouble();
        if (activityWeight is < 0.0 or > 1.0)
            return "activity_weight must be between 0 and 1";
        if (HasSchemaPlaceholder(username, bio))
            return "JSON appears to be a schema placeholder, not content";

        user = new GeneratedUser(username, bio, activityWeight);
        return null;
    }

    /// <summary>The maximum length of a beer name, as in <c>Generated.Beer.Name</c>.</summary>
    public const int MaxBeerNameLength = 100;

    /// <summary>The maximum ABV percentage, as in <c>CK_GeneratedBeerAbv</c>.</summary>
    public const decimal MaxAbv = 67m;

    /// <summary>The maximum IBU, as in <c>CK_GeneratedBeerIbu</c>.</summary>
    public const int MaxIbu = 120;
    private const int AbvDecimalPlaces = 2;

    /// <summary>Parses and validates beer content.</summary>
    /// <remarks>
    ///     The <c>abv</c> and <c>ibu</c> must be numbers in the limits of the database and in the
    ///     ranges of <paramref name="style" />.
    /// </remarks>
    /// <returns>
    ///     <see langword="null" /> when the content is valid. If the content is invalid, the value
    ///     is a description of the error that the generator can send to the model.
    /// </returns>
    public static string? ValidateBeer(
        string raw,
        BeerStyle style,
        IReadOnlyCollection<string> usedNames,
        [NotNullWhen(true)] out GeneratedBeer? beer
    )
    {
        beer = null;
        if (TryReadRoot(raw, out JsonElement root, out string? parseError) is false)
            return parseError;
        int keyCount = root.EnumerateObject().Count();
        if (keyCount != 4)
            return $"JSON object must contain exactly four keys, found {keyCount}";
        if (ReadRequiredString(root, "name", out string name, out string? error) is false)
            return error;
        if (name.Length > MaxBeerNameLength)
            return $"name must be at most {MaxBeerNameLength} characters, found {name.Length}";
        // Load.LoadBeers loads one beer for each brewery and name. SQL Server ignores case and
        // trailing spaces in this comparison, so this check also ignores them.
        if (
            usedNames.Any(used =>
                string.Equals(used.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)
            )
        )
            return $"name '{name}' is already used by another beer from this brewery";
        if (ReadRequiredString(root, "description", out string description, out error) is false)
            return error;
        if (
            root.TryGetProperty("abv", out JsonElement abvElement) is false
            || abvElement.ValueKind != JsonValueKind.Number
            || abvElement.TryGetDecimal(out decimal abv) is false
        )
            return "Missing or invalid numeric field: abv";
        if (abv is < 0m or > MaxAbv)
            return Invariant($"abv must be between 0 and {MaxAbv}, found {abv}");
        if (decimal.Round(abv, AbvDecimalPlaces) != abv)
            return Invariant(
                $"abv must have at most {AbvDecimalPlaces} decimal places, found {abv}"
            );
        if (
            style.MinAbv is { } minAbv && abv < minAbv
            || style.MaxAbv is { } maxAbv && abv > maxAbv
        )
            return Invariant(
                $"abv {abv} is outside the {style.StyleName} range {Bound(style.MinAbv)} to {Bound(style.MaxAbv)}"
            );
        if (
            root.TryGetProperty("ibu", out JsonElement ibuElement) is false
            || ibuElement.ValueKind != JsonValueKind.Number
            || ibuElement.TryGetInt32(out int ibu) is false
        )
            return "Missing or invalid whole-number field: ibu";
        if (ibu is < 0 or > MaxIbu)
            return $"ibu must be between 0 and {MaxIbu}, found {ibu}";
        if (
            style.MinIbu is { } minIbu && ibu < minIbu
            || style.MaxIbu is { } maxIbu && ibu > maxIbu
        )
            return Invariant(
                $"ibu {ibu} is outside the {style.StyleName} range {Bound(style.MinIbu)} to {Bound(style.MaxIbu)}"
            );
        if (HasSchemaPlaceholder(name, description))
            return "JSON appears to be a schema placeholder, not content";

        beer = new GeneratedBeer(name, description, abv, ibu);
        return null;
    }

    private static string Bound<T>(T? value)
        where T : struct, IFormattable =>
        value?.ToString(null, CultureInfo.InvariantCulture) ?? "any";

    private static bool TryReadRoot(string raw, out JsonElement root, out string? error)
    {
        root = default;
        error = null;
        int openingBrace = raw.IndexOf('{');
        if (openingBrace < 0)
        {
            error = "JSON parse error: missing opening brace '{'";
            return false;
        }
        try
        {
            using JsonDocument document = JsonDocument.Parse(raw[openingBrace..]);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                error = "JSON root must be an object";
                return false;
            }
            root = document.RootElement.Clone();
            return true;
        }
        catch (JsonException exception)
        {
            error = $"JSON parse error: {exception.Message}";
            return false;
        }
    }

    private static bool ReadRequiredString(
        JsonElement root,
        string key,
        out string value,
        out string? error
    )
    {
        value = string.Empty;
        if (
            root.TryGetProperty(key, out JsonElement element) is false
            || element.ValueKind != JsonValueKind.String
        )
        {
            error = $"Missing or invalid string field: {key}";
            return false;
        }
        value = element.GetString()?.Trim() ?? string.Empty;
        if (value.Length == 0)
        {
            error = $"Field must not be empty: {key}";
            return false;
        }
        error = null;
        return true;
    }

    private static bool HasSchemaPlaceholder(params string[] values) =>
        values.Any(value => string.Equals(value, "string", StringComparison.OrdinalIgnoreCase));

    private static string CondenseWhitespace(string text)
    {
        StringBuilder builder = new(text.Length);
        bool pendingSpace = false;
        foreach (char character in text)
        {
            if (char.IsWhiteSpace(character))
            {
                if (builder.Length > 0)
                    pendingSpace = true;
                continue;
            }
            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }
            builder.Append(character);
        }
        return builder.ToString();
    }
}
