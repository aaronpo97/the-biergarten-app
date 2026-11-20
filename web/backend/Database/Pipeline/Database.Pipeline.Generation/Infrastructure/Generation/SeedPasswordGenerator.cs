using idunno.Password;

namespace Biergarten.Pipeline.Infrastructure.Generation;

public static class SeedPasswordGenerator
{
    public static string Generate() =>
        PasswordGenerator.Generate(64, 12, 12, allowRepeatedCharacters: true);
}
