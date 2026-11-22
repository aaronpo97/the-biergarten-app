using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>Draws a random forename/surname pair for a country from curated name data.</summary>
public static class NameSampler
{
    /// <returns>
    ///     A randomly sampled name, or <see langword="null" /> if <paramref name="iso31661" /> has no forenames or
    ///     no surnames in the curated data.
    /// </returns>
    public static SampledName? Sample(
        IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> forenamesByCountry,
        IReadOnlyDictionary<string, IReadOnlyList<string>> surnamesByCountry,
        string iso31661,
        Random random
    )
    {
        if (
            !forenamesByCountry.TryGetValue(iso31661, out IReadOnlyList<ForenameEntry>? forenames)
            || !surnamesByCountry.TryGetValue(iso31661, out IReadOnlyList<string>? surnames)
            || forenames.Count == 0
            || surnames.Count == 0
        )
            return null;

        ForenameEntry forename = forenames[random.Next(forenames.Count)];
        string surname = surnames[random.Next(surnames.Count)];
        return new SampledName(forename.Name, surname, forename.Gender);
    }
}
