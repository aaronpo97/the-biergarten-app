using System.Globalization;
using System.Text;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>Derives account-identifying fields for a generated user from their sampled name.</summary>
public static class UserIdentity
{
    private const string EmailDomain = "thebiergarten.app";
    private const int MinimumAge = 19;
    private const int MaximumAge = 48;
    private const int MaxDayOffset = 364;

    /// <summary>
    ///     Builds a <c>firstname.lastname@thebiergarten.app</c> address, appending a numeric suffix
    ///     to disambiguate from any local part already in <paramref name="usedLocalParts" />.
    /// </summary>
    /// <param name="usedLocalParts">
    ///     Local parts already assigned this run; mutated to add the one just built.
    /// </param>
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

    /// <summary>
    ///     Disambiguates <paramref name="candidate" /> by appending a numeric suffix if it has
    ///     already been used this run.
    /// </summary>
    /// <param name="usedUsernames">
    ///     Usernames already assigned this run; mutated to add the one just built.
    /// </param>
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

    /// <returns>A random date of birth making the user between 19 and 48 years old on <paramref name="today" />.</returns>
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
        foreach (
            char character in decomposed
                .Where(character =>
                    CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark
                )
                .Where(char.IsLetterOrDigit)
        )
        {
            builder.Append(char.ToLowerInvariant(character));
        }
        return builder.ToString();
    }
}
