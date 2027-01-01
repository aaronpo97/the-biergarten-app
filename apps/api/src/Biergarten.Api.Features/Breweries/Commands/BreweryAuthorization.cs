using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Repository;

namespace Biergarten.Api.Features.Breweries.Commands;

/// <summary>
///     Holds the rules that decide who can change or delete a brewery post.
/// </summary>
/// <remarks>
///     The rules live here and not in the repository SQL. The repository guards each write with a
///     row version, so a write fails if the row changed after the decision.
/// </remarks>
public static class BreweryAuthorization
{
    /// <summary>
    ///     Verifies that the caller can change or delete the brewery post.
    /// </summary>
    /// <returns>The owner and the row version that the decision used.</returns>
    /// <exception cref="NotFoundException">Thrown when the brewery post does not exist.</exception>
    /// <exception cref="ForbiddenException">
    ///     Thrown when the caller did not create the brewery post.
    /// </exception>
    public static async Task<BreweryPostOwnership> AuthorizeChangeAsync(
        this IBreweryRepository repository,
        Guid breweryPostId,
        Guid requestingUserId,
        CancellationToken cancellationToken
    )
    {
        BreweryPostOwnership ownership =
            await repository.GetOwnershipAsync(breweryPostId, cancellationToken)
            ?? throw new NotFoundException($"Brewery with ID {breweryPostId} not found.");

        if (ownership.PostedById != requestingUserId)
            throw new ForbiddenException("You are not authorized to change this brewery.");

        return ownership;
    }
}
