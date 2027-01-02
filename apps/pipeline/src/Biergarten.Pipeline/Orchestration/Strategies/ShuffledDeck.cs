namespace Biergarten.Pipeline.Orchestration.Strategies;

/// <summary>
///     Draws each entry one time in a random order, and shuffles again after the last entry.
/// </summary>
/// <param name="entries">The entries to draw. Must not be empty.</param>
/// <param name="random">The source of the shuffles. If it has a seed, the result is repeatable.</param>
internal sealed class ShuffledDeck(IReadOnlyList<string> entries, Random random)
{
    private readonly string[] _order =
        entries.Count > 0
            ? [.. entries]
            : throw new ArgumentException("A deck needs at least one entry.", nameof(entries));
    private int _next = entries.Count;

    /// <summary>Returns the next entry.</summary>
    public string Draw()
    {
        if (_next == _order.Length)
        {
            random.Shuffle(_order);
            _next = 0;
        }

        return _order[_next++];
    }
}
