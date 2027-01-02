using System.Data.Common;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;

namespace Biergarten.Pipeline.Orchestration.Stages;

/// <summary>
///     Tracks generation batches and requests in the export service, so that a failed run keeps
///     its prompts and error messages.
/// </summary>
public sealed class BatchRunner(IExportService exporter, IDataGenerator generator)
{
    /// <summary>
    ///     Records a generation batch, runs <paramref name="generate" /> and marks the batch
    ///     completed or failed.
    /// </summary>
    /// <param name="recordsRequested">The number of records that the batch is meant to create.</param>
    /// <param name="generate">Creates the records of the batch, given the id of the batch.</param>
    /// <returns>The counts that <paramref name="generate" /> returns.</returns>
    /// <remarks>An exception from <paramref name="generate" /> marks the batch failed and is rethrown.</remarks>
    public async Task<BatchCounts> RunAsync(
        string entityType,
        string? systemPrompt,
        int recordsRequested,
        Func<Guid, Task<BatchCounts>> generate,
        CancellationToken cancellationToken
    )
    {
        Guid batchId = await exporter.BeginGenerationBatchAsync(
            entityType,
            generator.ModelName,
            systemPrompt,
            recordsRequested,
            cancellationToken
        );

        try
        {
            BatchCounts counts = await generate(batchId);
            await exporter.CompleteGenerationBatchAsync(
                batchId,
                counts.Generated + counts.Skipped,
                counts.Generated,
                counts.Skipped,
                cancellationToken
            );
            return counts;
        }
        catch (Exception exception)
        {
            await exporter.FailGenerationBatchAsync(batchId, exception.Message, cancellationToken);
            throw;
        }
    }

    /// <summary>
    ///     Saves the request before the model call, so that a failed request keeps its prompt.
    /// </summary>
    /// <param name="export">Exports the generated value, given the id of the request.</param>
    /// <returns>The result of <paramref name="export" />.</returns>
    /// <remarks>
    ///     The method does not record a database failure on the request, because that write would
    ///     use the same connection.
    /// </remarks>
    public async Task<TResult> RunRequestAsync<T, TResult>(
        Guid batchId,
        GenerationCall<T> call,
        Func<T, Guid, Task<TResult>> export,
        CancellationToken cancellationToken
    )
    {
        Guid requestId = await exporter.BeginGenerationRequestAsync(
            batchId,
            call.UserPrompt,
            cancellationToken
        );
        try
        {
            T generated = await call.RunAsync(cancellationToken);
            return await export(generated, requestId);
        }
        catch (Exception exception)
            when (exception is not (OperationCanceledException or DbException))
        {
            await exporter.FailGenerationRequestAsync(
                requestId,
                exception.Message,
                cancellationToken
            );
            throw;
        }
    }

    /// <summary>
    ///     Returns <see langword="true" /> if the run can skip one record and continue.
    /// </summary>
    /// <remarks>
    ///     All records use the chat endpoint and the database, so a failure of one of them ends the
    ///     run.
    /// </remarks>
    public static bool IsSkippable(Exception exception) =>
        exception is not (OperationCanceledException or GenerationEndpointException or DbException);
}
