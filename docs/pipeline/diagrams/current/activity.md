---
title: 'The Biergarten Data Pipeline (Current — Synchronous Data Path)'
description: "Activity diagram of the pipeline's current, synchronous data path."
---

There is no concurrency in the current pipeline at all.
`PipelineOrchestrator.RunAsync()` is `async`/`await` throughout, but every
stage — sampling, enrichment, generation, and export — runs sequentially:
each `foreach` loop awaits one city's work at a time before moving to the
next, and user generation fully completes (including every export) before
brewery generation starts.

```mermaid file=./activity.mmd

```
