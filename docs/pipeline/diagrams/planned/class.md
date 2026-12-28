---
title: 'Biergarten Data Pipeline — Class Diagram (Planned)'
description: "Class diagram of the pipeline's planned, concurrent architecture."
---

```mermaid file=./class.mmd

```

## Notes

- There's no bespoke logging namespace here, unlike the equivalent C++
  design. `Microsoft.Extensions.Logging`'s `ILogger<T>` is already
  thread-safe and injectable, so none of the custom log-channel/dispatcher
  infrastructure a hand-rolled logger would need has any reason to exist in
  this codebase.
- Likewise there's no bespoke channel namespace: the planned worker-per-phase
  design uses `System.Threading.Channels.Channel<T>` directly, a BCL type,
  not something this codebase would author itself.
- Grouping is preserved as Mermaid `namespace` blocks: `DomainModels`,
  `DomainApplicationConfiguration`, `DomainPolicy`,
  `InfrastructureDataPreloading`, `InfrastructureEnrichment`,
  `InfrastructureGeocoding`, `InfrastructurePrompting`,
  `InfrastructureDataGeneration`, `InfrastructureDataExport`.
