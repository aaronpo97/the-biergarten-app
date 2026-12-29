---
title: 'The Biergarten Data Pipeline — Activity Diagram (Planned)'
description: "Activity diagram of the pipeline's planned producer/consumer concurrency model."
---

In the planned design, each generation phase will run a producer/consumer chain
concurrently. An **Orchestrator** producer `Task` will feed a
`System.Threading.Channels.Channel<T>`. An **LLM worker** `Task` will consume it,
generate records, and complete its output channel when the input is complete and
empty. A **SQL worker** `Task` will consume that output channel and commit in
batches. The brewery phase will add a **Geocode worker** `Task` between the LLM
worker and the SQL worker. Reverse geocoding uses the network, and the Nominatim
policy limits it to 1 request each second. The separate worker lets each stage
continue while the other stage waits. It also gives geocoding its own rate limit.
Today, geocoding shares one throttle with the Wikipedia lookups. The Checkin and
Follow phases will run in parallel after the user and brewery pools are full.

```mermaid file=./activity.mmd

```
