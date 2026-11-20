using idunno.Password;

namespace Biergarten.Pipeline.Infrastructure.Generation;

public static class SeedPasswordGenerator
{
    public static string Generate() =>
        PasswordGenerator.Generate(
            length: 64,
            numberOfDigits: 12,
            numberOfSymbols: 12,
            allowRepeatedCharacters: true
        );
}
