---
title: 'The Biergarten Data Pipeline — Activity Diagram (Planned)'
description: "Activity diagram of the pipeline's planned producer/consumer concurrency model."
---

Each generation phase runs a producer/consumer chain concurrently: an
**Orchestrator** producer `Task` feeds a `System.Threading.Channels.Channel<T>`,
an **LLM worker** `Task` consumes it and generates records (completing its
output channel when the input is drained and completed), and a **SQL worker**
`Task` consumes that output channel and commits in batches. The brewery phase
inserts a fourth stage, a **Geocode worker** `Task`, between the LLM worker and
the SQL worker: reverse-geocoding is network-bound and rate-limited
independently of LLM inference (Nominatim's 1-request-per-second policy), so
keeping it off the LLM worker means neither stage stalls waiting on the
other's bottleneck — and gives it an independent rate budget instead of
sharing one `HttpClient`'s throttle with Wikipedia lookups, as it does today.
The Checkin and Follow phases run in parallel with each other once the user
and brewery pools are populated.

```mermaid file=./activity.mmd

```
