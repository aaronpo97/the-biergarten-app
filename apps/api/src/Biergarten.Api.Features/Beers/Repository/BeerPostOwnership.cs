namespace Biergarten.Api.Features.Beers.Repository;

/// <summary>
///     Holds the owner of a beer post and the row version that an authorization decision reads.
/// </summary>
/// <param name="PostedById">The user who created the post.</param>
/// <param name="RowVersion">
///     The row version at the time of the read. A write that uses this version fails if the row
///     changed after the decision.
/// </param>
public sealed record BeerPostOwnership(Guid PostedById, byte[] RowVersion);
