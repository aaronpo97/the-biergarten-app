using System.Globalization;
using System.Text;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration;

public static class UserIdentity
{
    private const string EmailDomain = "thebiergarten.app";
    private const int MinimumAge = 19;
    private const int MaximumAge = 48;
    private const int MaxDayOffset = 364;

    public static string BuildEmail(SampledName name, HashSet<string> usedLocalParts)
    {
        string baseLocalPart = $"{Sanitize(name.FirstName)}.{Sanitize(name.LastName)}";
        string localPart = baseLocalPart;
        uint suffix = 1;
        while (usedLocalParts.Contains(localPart))
        {
            localPart = $"{baseLocalPart}{suffix}";
            suffix++;
        }
        usedLocalParts.Add(localPart);
        return $"{localPart}@{EmailDomain}";
    }

    public static string BuildUsername(string candidate, HashSet<string> usedUsernames)
    {
        string username = candidate;
        uint suffix = 1;
        while (usedUsernames.Contains(username))
        {
            username = $"{candidate}{suffix}";
            suffix++;
        }
        usedUsernames.Add(username);
        return username;
    }

    public static DateOnly GenerateDateOfBirth(Random random, DateOnly today)
    {
        int age = random.Next(MinimumAge, MaximumAge + 1);
        int dayOffset = random.Next(0, MaxDayOffset + 1);
        return today.AddYears(-age).AddDays(-dayOffset);
    }

    private static string Sanitize(string value)
    {
        string decomposed = value.Normalize(NormalizationForm.FormD);
        StringBuilder builder = new(decomposed.Length);
        foreach (char character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                continue;
            if (char.IsLetterOrDigit(character))
                builder.Append(char.ToLowerInvariant(character));
        }
        return builder.ToString();
    }
}
