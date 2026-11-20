using idunno.Password;

namespace Biergarten.Pipeline.Infrastructure.Generation;

/// <summary>Generates throwaway passwords for seeded user accounts; the plaintext is never retained after hashing.</summary>
public static class SeedPasswordGenerator
{
    /// <returns>A cryptographically random 64-character password containing at least 12 digits and 12 symbols.</returns>
    public static string Generate() =>
        PasswordGenerator.Generate(64, 12, 12, allowRepeatedCharacters: true);
}
