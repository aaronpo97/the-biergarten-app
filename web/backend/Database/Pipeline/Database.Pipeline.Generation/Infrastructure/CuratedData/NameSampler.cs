using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.CuratedData;

public static class NameSampler
{
    public static SampledName? Sample(
        IReadOnlyDictionary<string, IReadOnlyList<ForenameEntry>> forenamesByCountry,
        IReadOnlyDictionary<string, IReadOnlyList<string>> surnamesByCountry,
        string iso31661,
        Random random
    )
    {
        if (
            forenamesByCountry.TryGetValue(iso31661, out var forenames) is false
            || surnamesByCountry.TryGetValue(iso31661, out var surnames) is false
            || forenames.Count == 0
            || surnames.Count == 0
        )
            return null;
        ForenameEntry forename = forenames[random.Next(forenames.Count)];
        string surname = surnames[random.Next(surnames.Count)];
        return new SampledName(forename.Name, surname, forename.Gender);
    }
}
