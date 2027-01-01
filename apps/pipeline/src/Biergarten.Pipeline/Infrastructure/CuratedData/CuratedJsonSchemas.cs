using System.Text.Json;
using Json.Schema;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>The JSON Schemas of the curated locations and citations files.</summary>
/// <remarks>The two schemas share one private registry.</remarks>
internal sealed class CuratedJsonSchemas
{
    private const int MaxReportedErrors = 10;

    private static readonly EvaluationOptions Evaluation = new()
    {
        OutputFormat = OutputFormat.List,
        RequireFormatValidation = true,
    };

    private CuratedJsonSchemas(JsonSchema locations, JsonSchema citations)
    {
        Locations = locations;
        Citations = citations;
    }

    public JsonSchema Locations { get; }

    public JsonSchema Citations { get; }

    /// <exception cref="FileNotFoundException">
    ///     Thrown when a schema file does not exist.
    /// </exception>
    public static CuratedJsonSchemas Load(string locationsSchemaPath, string citationsSchemaPath)
    {
        BuildOptions options = new() { SchemaRegistry = new SchemaRegistry() };

        JsonSchema citations = Build(citationsSchemaPath, options);
        JsonSchema locations = Build(locationsSchemaPath, options);
        return new CuratedJsonSchemas(locations, citations);
    }

    /// <param name="describe">
    ///     Converts a location in the instance into a readable name, for example the name of a
    ///     city.
    /// </param>
    /// <exception cref="InvalidDataException">
    ///     Thrown when <paramref name="instance" /> does not match <paramref name="schema" />.
    /// </exception>
    public static void Validate(
        JsonElement instance,
        JsonSchema schema,
        string path,
        Func<string, string?>? describe = null
    )
    {
        EvaluationResults results = schema.Evaluate(instance, Evaluation);
        if (results.IsValid)
            return;

        string[] errors =
        [
            .. (results.Details ?? [])
                .Where(detail => detail.Errors is { Count: > 0 })
                .SelectMany(detail =>
                {
                    string location = detail.InstanceLocation.ToString();
                    string? name = describe?.Invoke(location);
                    string where = name is null ? location : $"{location} ({name})";
                    return detail.Errors!.Select(error => $"{where}: {error.Key}: {error.Value}");
                })
                .Distinct()
                .Take(MaxReportedErrors),
        ];
        throw new InvalidDataException(
            $"'{path}' does not match its JSON Schema:"
                + Environment.NewLine
                + "  "
                + string.Join(Environment.NewLine + "  ", errors)
        );
    }

    private static JsonSchema Build(string path, BuildOptions options)
    {
        if (File.Exists(path) is false)
            throw new FileNotFoundException($"Curated data schema not found: '{path}'", path);

        return JsonSchema.FromFile(Path.GetFullPath(path), options);
    }
}
