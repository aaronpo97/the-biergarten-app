using Biergarten.Pipeline.Domain.Models.Beers;
using Biergarten.Pipeline.Domain.Models.Breweries;
using Biergarten.Pipeline.Domain.Models.Users;

namespace Biergarten.Pipeline.Infrastructure.Export;

public interface IExportService : IAsyncDisposable
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task ExportBeerStylesAsync(
        IReadOnlyList<BeerStyle> styles,
        CancellationToken cancellationToken = default
    );
    Task<Guid> BeginGenerationBatchAsync(
        string entityType,
        string model,
        string promptVersion,
        int recordsRequested,
        CancellationToken cancellationToken = default
    );
    Task CompleteGenerationBatchAsync(
        Guid generationBatchId,
        int recordsGenerated,
        int recordsAccepted,
        int recordsRejected,
        CancellationToken cancellationToken = default
    );
    Task FailGenerationBatchAsync(
        Guid generationBatchId,
        string errorMessage,
        CancellationToken cancellationToken = default
    );
    Task<int> ProcessBreweryAsync(
        BreweryRecord record,
        CancellationToken cancellationToken = default
    );
    Task<int> ProcessUserAsync(UserRecord record, CancellationToken cancellationToken = default);
    Task FinalizeAsync(CancellationToken cancellationToken = default);
}
