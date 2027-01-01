using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Beers.Repository;

namespace Biergarten.Api.Features.Beers.Commands;

/// <summary>
///     Holds the rules that decide who can change or delete a beer post.
/// </summary>
/// <remarks>
///     The rules live here and not in the repository SQL. The repository guards each write with the
///     row version that this check read, so a write fails if the row changed after the decision.
/// </remarks>
public static class BeerAuthorization
{
    /// <summary>
    ///     Verifies that the caller can change or delete the beer post.
    /// </summary>
    /// <returns>The owner and the row version that the decision used.</returns>
    /// <exception cref="NotFoundException">Thrown when the beer post does not exist.</exception>
    /// <exception cref="ForbiddenException">
    ///     Thrown when the caller did not create the beer post.
    /// </exception>
    public static async Task<BeerPostOwnership> AuthorizeChangeAsync(
        this IBeerRepository repository,
        Guid beerPostId,
        Guid requestingUserId,
        CancellationToken cancellationToken
    )
    {
        BeerPostOwnership ownership =
            await repository.GetOwnershipAsync(beerPostId, cancellationToken)
            ?? throw new NotFoundException($"Beer with ID {beerPostId} not found.");

        if (ownership.PostedById != requestingUserId)
            throw new ForbiddenException("You are not authorized to change this beer.");

        return ownership;
    }
}
