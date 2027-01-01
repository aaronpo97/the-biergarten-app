namespace Biergarten.Api.Features.Breweries.Repository;

/// <summary>
///     Holds the owner of a brewery post and the row version that an authorization decision reads.
/// </summary>
/// <param name="PostedById">The user who created the post.</param>
/// <param name="RowVersion">
///     The row version at the time of the read. A write that uses this version fails if the row
///     changed after the decision.
/// </param>
public sealed record BreweryPostOwnership(Guid PostedById, byte[] RowVersion);
