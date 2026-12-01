using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Export;

/// <summary>Persists generated pipeline output to the staging database.</summary>
public interface IExportService : IAsyncDisposable
{
    /// <summary>Opens the underlying connection and prepares the database for a run. Must be called before any other member.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Upserts reference beer style data, keyed by style name.</summary>
    Task ExportBeerStylesAsync(
        IReadOnlyList<BeerStyle> styles,
        CancellationToken cancellationToken = default
    );

    /// <summary>Records the start of a batch of generated records of one entity type. Batches with the same system prompt share one saved copy.</summary>
    /// <param name="systemPrompt">System prompt of every request in the batch, or <see langword="null" /> when the generator uses no prompt.</param>
    /// <returns>The new batch's identifier, to pass to <see cref="BeginGenerationRequestAsync" /> and the completion methods.</returns>
    Task<Guid> BeginGenerationBatchAsync(
        string entityType,
        string model,
        string? systemPrompt,
        int recordsRequested,
        CancellationToken cancellationToken = default
    );

    /// <summary>Saves one request before its generation starts, so that a failed request keeps its prompt.</summary>
    /// <param name="userPrompt">First user message of the request, or <see langword="null" /> when the generator uses no prompt.</param>
    /// <returns>The new request's identifier, to set on the generated record.</returns>
    Task<Guid> BeginGenerationRequestAsync(
        Guid generationBatchId,
        string? userPrompt,
        CancellationToken cancellationToken = default
    );

    /// <summary>Records why a request produced no exported record.</summary>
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

    /// <summary>Marks a batch as failed, recording <paramref name="errorMessage" /> against it.</summary>
    Task FailGenerationBatchAsync(
        Guid generationBatchId,
        string errorMessage,
        CancellationToken cancellationToken = default
    );

    /// <summary>Persists a generated brewery and its address, creating the city reference row if it has not been seen yet in this run.</summary>
    /// <returns>The new brewery's identifier.</returns>
    /// <remarks>Export the owner first. A <see cref="BreweryRecord.PostedByUserAccountId" /> with no matching user row fails the foreign key and surfaces as the database's own error.</remarks>
    Task<int> ProcessBreweryAsync(
        BreweryRecord record,
        CancellationToken cancellationToken = default
    );

    /// <summary>Persists a generated beer against an already exported brewery, resolving its style row by name.</summary>
    /// <returns>The new beer's identifier.</returns>
    /// <exception cref="InvalidOperationException">The record's style name has no <c>Reference.BeerStyle</c> row.</exception>
    /// <remarks>A <see cref="BeerRecord.BreweryId" /> with no matching brewery row fails the foreign key and surfaces as the database's own error.</remarks>
    Task<int> ProcessBeerAsync(BeerRecord record, CancellationToken cancellationToken = default);

    /// <summary>Persists a generated and provisioned user, creating the city reference row if it has not been seen yet in this run.</summary>
    /// <returns>The new user's identifier.</returns>
    Task<int> ProcessUserAsync(UserRecord record, CancellationToken cancellationToken = default);

    /// <summary>Signals that the run has finished successfully, for any end-of-run summary logging.</summary>
    Task FinalizeAsync(CancellationToken cancellationToken = default);
}
