---
title: 'Docker Deployment Architecture'
description: 'Container topology diagrams for the development, testing, and production Docker Compose environments.'
---

Five diagrams cover the dev, test, prod and database-only Compose files (prod has
a service diagram and a topology diagram). Mixing the three networks in one graph made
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
reachable from where. Only `web` publishes a host port, bound to
`127.0.0.1` so a reverse proxy is the only way in. The live nginx config is in the
`aaronpo97/ansible-project` repository, and `deploy/ansible/roles/biergarten_nginx`
holds a reference copy of the vhost.
`api`, `sqlserver`, and `seaweedfs` sit on `prodnet` with no published
port at all.

```mermaid file=./deployment/prod-topology.mmd

```

## Database-only (`docker-compose.db.yaml`)

```mermaid file=./deployment/db-only.mmd

```

## Notes

| Environment                                                      | Details                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ---------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Dev network** (`devnet`, bridge)                               | Internal DNS resolves service names such as `sqlserver` and `api`. Volumes: `sqlserverdata-dev`, `nuget-cache-dev`, `seaweedfsdata-dev`. Startup order: SQL Server (health check) → app schema + Load schema publish, and (in parallel) pipeline schema publish (all run-once) → pipeline generator (run-once, depends on pipeline schema + `seaweedfs`) → loader (run-once, depends on Load schema + generator) → API (long-running, depends on the loader).              |
| **Test network** (`testnet`, bridge)                             | All test components are isolated; fresh DB instance each run (`CLEAR_DATABASE=true`, ephemeral `sqlserverdata-test` / `seaweedfsdata-test` volumes). `api-specs`, `unit-tests`, and `web-tests` all run as separate containers, in parallel; `api-specs` and `unit-tests` start after the loader completes and `web-tests` starts at once; results are aggregated.                                                                                                         |
| **Prod network** (`prodnet`, bridge, named `biergarten-prodnet`) | Isolated from dev/test networks. Volumes: `biergartendata-prod`, `seaweedfsdata-prod` and `dataprotection-prod` (the `api` key ring at `/keys`), all external, so `down -v` keeps them. Startup order: SeaweedFS (health check) → API (health check) → web, with `web` the only service publishing a host port, bound to `127.0.0.1`. Migrating and seeding run on demand as their own run-once jobs joining `biergarten-prodnet`, so an `up` or a reboot replays neither. |
| **Database-only environment**                                    | Same devnet volumes/images as `docker-compose.dev.yaml`, minus `api` and `web`, with `mailpit` behind the `mail` profile and the SQL Server host port set by `SQLSERVER_HOST_PORT` (default 1434) — for working against the database (and object storage, since `seaweedfs` is still included) without running the API or website in Docker.                                                                                                                               |
| `unit-tests`                                                     | Builds `apps/api/tests/Dockerfile`, which restores/builds against `Biergarten.slnx` and then runs `dotnet test` for every `apps/api/tests/*.Tests` and `libs/tests/*.Tests` project in turn (`Biergarten.Api.Features.Tests`, `Biergarten.Storage.Tests`), mocking each handler's repository/service dependencies with Moq — no real database needed.                                                                                                                      |
| `.trx` results                                                   | Readable by Visual Studio and Azure DevOps.                                                                                                                                                                                                                                                                                                                                                                                                                                |
