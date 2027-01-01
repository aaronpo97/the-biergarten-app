using System.Globalization;
using System.Text;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>Makes the email address, username and date of birth of a generated user.</summary>
public static class UserIdentity
{
    private const string EmailDomain = "thebiergarten.app";
    private const int MinimumAge = 19;
    private const int MaximumAge = 48;
    private const int MaxDayOffset = 364;

    /// <summary>
    ///     Builds an address of the form <c>firstname.lastname@thebiergarten.app</c>.
    /// </summary>
    /// <remarks>If the local part is not unique in this run, the method adds a number.</remarks>
    /// <param name="usedLocalParts">
    ///     The local parts that this run already uses. The method adds the new one.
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

    /// <summary>Returns a username that is unique in this run.</summary>
    /// <remarks>If <paramref name="candidate" /> is not unique, the method adds a number.</remarks>
    /// <param name="usedUsernames">
    ///     The usernames that this run already uses. The method adds the new one.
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

    /// <returns>
    ///     A random date of birth. The user is from 19 to 48 years old on
    ///     <paramref name="today" />.
    /// </returns>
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
