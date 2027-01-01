using idunno.Password;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates passwords for seed user accounts.</summary>
/// <remarks>The pipeline keeps only the hash of each password.</remarks>
public static class SeedPasswordGenerator
{
    /// <returns>
    ///     A cryptographically random password of 64 characters, with a minimum of 12 digits and 12
    ///     symbols.
    /// </returns>
    public static string Generate() =>
        PasswordGenerator.Generate(64, 12, 12, allowRepeatedCharacters: true);
}
