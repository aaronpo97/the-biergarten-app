using Microsoft.Extensions.Configuration;

namespace Biergarten.Configuration;

/// <summary>Reads required settings.</summary>
/// <remarks>Each error message contains the key.</remarks>
public static class ConfigurationHelpers
{
    /// <exception cref="InvalidOperationException">Thrown when the setting is absent.</exception>
    public static string GetKeyOrThrow(IConfiguration configuration, string key) =>
        configuration[key]
        ?? throw new InvalidOperationException($"The {key} environment variable is not set.");

    /// <exception cref="InvalidOperationException">
    ///     Thrown when the setting is absent or is not a boolean.
    /// </exception>
    public static bool GetBooleanKeyOrThrow(IConfiguration configuration, string key)
    {
        string value = GetKeyOrThrow(configuration, key);

        return bool.TryParse(value, out bool result)
            ? result
            : throw new InvalidOperationException(
                $"The {key} environment variable is set to '{value}', which is not a valid boolean."
            );
    }

    /// <exception cref="InvalidOperationException">
    ///     Thrown when the setting is absent or is not a whole number.
    /// </exception>
    public static int GetIntKeyOrThrow(IConfiguration configuration, string key)
    {
        string value = GetKeyOrThrow(configuration, key);

        return int.TryParse(value, out int result)
            ? result
            : throw new InvalidOperationException(
                $"The {key} environment variable is set to '{value}', which is not a valid integer."
            );
    }
}
