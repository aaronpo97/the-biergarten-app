using Biergarten.Pipeline.Infrastructure.Addresses;
using Biergarten.Pipeline.Infrastructure.CuratedData;
using Biergarten.Pipeline.Infrastructure.Enrichment;
using Biergarten.Pipeline.Infrastructure.Export;
using Biergarten.Pipeline.Infrastructure.Generation;

namespace Biergarten.Pipeline.Orchestration;

/// <summary>The services that load, enrich, generate and export the data of a run.</summary>
public sealed record PipelineServices(
    ICuratedDataService CuratedData,
    IEnrichmentService Enrichment,
    IDataGenerator Generator,
    IAddressService Addresses,
    IExportService Exporter,
    IUserAccountProvisioner UserAccounts
);
