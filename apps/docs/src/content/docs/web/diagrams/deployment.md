---
title: "Docker Deployment Architecture"
description: "Container topology diagrams for the development, testing, and production Docker Compose environments."
---

Five diagrams, one per Compose file — mixing all five networks in one graph made
it impossible to tell which containers actually talk to each other. Solid arrows
are real container traffic; dashed arrows are `depends_on` startup gating with
no data flowing over them.

## Development (`docker-compose.dev.yaml`)

```mermaid file=./deployment/dev.mmd
```

## Test (`docker-compose.test.yaml`)

```mermaid file=./deployment/test.mmd
```

## Production (`docker-compose.prod.yaml`)

```mermaid file=./deployment/prod.mmd
```

### Production network topology

The sequence diagram above shows call order; this shows which services are
reachable from where. Only `frontend` publishes a host port, bound to
`127.0.0.1` so a reverse proxy (outside this repo) is the only way in.
`api.core`, `sqlserver`, and `seaweedfs` sit on `prodnet` with no published
port at all.

```mermaid file=./deployment/prod-topology.mmd
```

## Database-only (`docker-compose.db.yaml`)

```mermaid file=./deployment/db-only.mmd
```

## Minimal (`docker-compose.min.yaml`)

```mermaid file=./deployment/minimal.mmd
```

## Notes

| Environment                          | Details                                                                                                                                                                                                                                                                                                                                                         |
| ------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Dev network** (`devnet`, bridge)   | Internal DNS resolves service names such as `sqlserver` and `api.core`. Volumes: `sqlserverdata-dev`, `nuget-cache-dev`, `seaweedfsdata-dev`. Startup order: SQL Server (health check) → app schema + Load schema publish, and (in parallel) pipeline schema publish (all run-once) → pipeline generator (run-once, depends on pipeline schema + `seaweedfs`) → loader (run-once, depends on Load schema + generator) → API (long-running, depends on the loader).                                                                 |
| **Test network** (`testnet`, bridge) | All test components are isolated; fresh DB instance each run (`CLEAR_DATABASE=true`, ephemeral `sqlserverdata-test` / `seaweedfsdata-test` volumes). `api.specs`, `unit.tests`, and `frontend.tests` all run as separate containers, in parallel once the loader completes; results are aggregated.                                                                |
| **Prod network** (`prodnet`, bridge, named `biergarten-prodnet`) | Isolated from dev/test networks. Volumes: `biergartendata-prod`, `seaweedfsdata-prod` and `dataprotection-prod` (the `api.core` key ring at `/keys`), all external, so `down -v` keeps them. Startup order: SeaweedFS (health check) → API (health check) → frontend, with `frontend` the only service publishing a host port, bound to `127.0.0.1`. Migrating and seeding run on demand as their own run-once jobs joining `biergarten-prodnet`, so an `up` or a reboot replays neither.                                                                                                                                                                                                                                                 |
| **Database-only environment**        | Same devnet volumes/images as `docker-compose.dev.yaml`, minus `api.core`, `frontend`, and `mailpit` — for working against the database (and object storage, since `seaweedfs` is still included) without running the API or website.                                                                                                                           |
| **Minimal environment**              | Database + app/Load/pipeline schema publish + pipeline generator + loader + `seaweedfs` + mailpit, no API or frontend container — for frontend development against an `API.Core` process run outside Docker.                                                                                                                                                                                                 |
| `unit.tests`                         | Builds `apps/api/tests/Dockerfile`, which restores/builds against `Biergarten.slnx` and then runs `dotnet test` for every `apps/api/tests/*.Tests` and `libs/tests/*.Tests` project in turn (`Features.Users.Tests`, `Features.Breweries.Tests`, `Features.Emails.Tests`, `Features.Locations.Tests`, `Features.PhotoUpload.Tests`, `Shared.Application.Tests`, `Shared.Storage.Tests`), mocking each handler's repository/service dependencies with Moq — no real database needed. |
| `.trx` results                       | Readable by Visual Studio, Azure DevOps, and GitHub Actions.                                                                                                                                                                                                                                                                                                    |
