using System.Globalization;
using System.Text;

namespace Biergarten.Pipeline.Orchestration.Derivation;

/// <summary>Builds the website of a generated brewery.</summary>
/// <remarks>
///     The host is under <c>example.com</c>, which is reserved (RFC 2606), so no link reaches a
///     real business. The model never supplies a URL.
/// </remarks>
public static class BreweryWebsite
{
    private const int MaximumLabelLength = 63;

    /// <summary>Returns the website for a brewery named <paramref name="nameEn" />.</summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown if the name has no ASCII letter or digit, so no host name can come from it.
    /// </exception>
    public static string For(string nameEn)
    {
        StringBuilder label = new();
        foreach (char character in nameEn.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(character))
                label.Append(char.ToLowerInvariant(character));
            else if (label.Length > 0 && label[^1] != '-')
                label.Append('-');
        }

        if (label.Length > MaximumLabelLength)
            label.Length = MaximumLabelLength;

        string host = label.ToString().TrimEnd('-');
        return host.Length > 0
            ? $"https://{host}.example.com"
            : throw new InvalidOperationException(
                $"Cannot build a website for the brewery '{nameEn}': the name has no ASCII letter or digit."
            );
    }
}
