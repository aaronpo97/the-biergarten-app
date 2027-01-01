using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

/// <summary>Selects a random forename and surname for a country.</summary>
public static class NameSampler
{
    /// <returns>
    ///     A random name, or <see langword="null" /> if the curated data has no forenames or no
    ///     surnames for the country.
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
