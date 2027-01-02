using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Export;

/// <summary>Saves the generated records in the staging database.</summary>
public interface IExportService : IAsyncDisposable
{
    /// <summary>Opens the connection and prepares the database for a run.</summary>
    /// <remarks>Call this method before all other methods.</remarks>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the beer styles.</summary>
    /// <remarks>The key is the style name.</remarks>
    Task ExportBeerStylesAsync(
        IReadOnlyList<BeerStyle> styles,
        CancellationToken cancellationToken = default
    );

    /// <summary>Records the start of a batch of records of one entity type.</summary>
    /// <remarks>Batches with the same system prompt share one stored copy.</remarks>
    /// <param name="systemPrompt">
    ///     The system prompt of every request in the batch, or <see langword="null" /> when the
    ///     generator uses no prompt.
    /// </param>
    /// <returns>
    ///     The ID of the new batch, for <see cref="BeginGenerationRequestAsync" /> and the
    ///     completion methods.
    /// </returns>
    Task<Guid> BeginGenerationBatchAsync(
        string entityType,
        string model,
        string? systemPrompt,
        int recordsRequested,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///     Saves one request before its generation starts, so that a failed request keeps its
    ///     prompt.
    /// </summary>
    /// <param name="userPrompt">
    ///     The first user message of the request, or <see langword="null" /> when the generator
    ///     uses no prompt.
    /// </param>
    /// <returns>The ID of the new request, for the generated record.</returns>
    Task<Guid> BeginGenerationRequestAsync(
        Guid generationBatchId,
        string? userPrompt,
        CancellationToken cancellationToken = default
    );

    /// <summary>Records the reason why a request gave no exported record.</summary>
    Task FailGenerationRequestAsync(
        Guid generationRequestId,
        string errorMessage,
        CancellationToken cancellationToken = default
    );

    /// <summary>Marks a batch as completed and records its final counts.</summary>
    Task CompleteGenerationBatchAsync(
        Guid generationBatchId,
        int recordsGenerated,
        int recordsAccepted,
        int recordsRejected,
        CancellationToken cancellationToken = default
    );

    /// <summary>Marks a batch as failed and records the error message.</summary>
    Task FailGenerationBatchAsync(
        Guid generationBatchId,
        string errorMessage,
        CancellationToken cancellationToken = default
    );

    /// <summary>Saves a generated brewery and its address.</summary>
    /// <returns>The ID of the new brewery.</returns>
    /// <remarks>
    ///     If the city is new in this run, the method also creates its reference row. Export the
    ///     owner first. If there is no user row for
    ///     <see cref="BreweryRecord.PostedByUserAccountId" />, the foreign key fails and the method
    ///     throws the database error.
    /// </remarks>
    Task<int> ProcessBreweryAsync(
        BreweryRecord record,
        CancellationToken cancellationToken = default
    );

    /// <summary>Saves a generated beer for an exported brewery.</summary>
    /// <returns>The ID of the new beer.</returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when <c>Reference.BeerStyle</c> has no row with the style name.
    /// </exception>
    /// <remarks>
    ///     The method finds the style row by name. If there is no brewery row for
    ///     <see cref="BeerRecord.BreweryId" />, the foreign key fails and the method throws the
    ///     database error.
    /// </remarks>
    Task<int> ProcessBeerAsync(BeerRecord record, CancellationToken cancellationToken = default);

    /// <summary>Gets the username and email of each user in the staging database.</summary>
    /// <remarks>
    ///     A run that does not clear the database must not use these values again.
    /// </remarks>
    /// <returns>The identities, or an empty list when there are no users.</returns>
    Task<IReadOnlyList<ExportedUserIdentity>> GetUserIdentitiesAsync(
        CancellationToken cancellationToken = default
    );

    /// <summary>Saves a generated user.</summary>
    /// <remarks>
    ///     If the city is new in this run, the method also creates its reference row.
    /// </remarks>
    /// <returns>The ID of the new user.</returns>
    Task<int> ProcessUserAsync(UserRecord record, CancellationToken cancellationToken = default);

    /// <summary>Tells the service that the run is complete, so that it can log a summary.</summary>
    Task FinalizeAsync(CancellationToken cancellationToken = default);
}
