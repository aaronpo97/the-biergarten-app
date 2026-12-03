namespace Biergarten.Api.Features.Beers.Queries;

/// <summary>
///     Holds the page size limits that every beer list query shares.
/// </summary>
public static class BeerListLimits
{
    /// <summary>The page size when the request gives no limit.</summary>
    public const int DefaultLimit = 50;

    /// <summary>The largest page size that a request can ask for.</summary>
    public const int MaxLimit = 100;
}
