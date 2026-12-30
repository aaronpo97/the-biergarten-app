---
title: Docker deployment, configuration, and troubleshooting
description: 'Docker Compose environments, deployment topology, and troubleshooting for The
  Biergarten App.'
lastUpdated: 2026-12-28
tags:
  - docker
  - docker-compose
  - deployment
---

This document covers Docker deployment, configuration, and troubleshooting for
The Biergarten App.

## Overview

The project uses Docker Compose to orchestrate multiple services:

- SQL Server 2025 database
- App schema publisher (SQL Database Project via `sqlpackage`)
- `Load` schema publisher (cross-database synonyms + load stored procedures)
- Pipeline's own schema publisher and generator (mocked locally; a baked-in
  backup restore in production)
- Loader (runs the `Load` schema's stored procedures against the app schema)
- .NET API
- React Router website (SSR frontend)
- Test runners

See the [deployment diagram](../../web/diagrams/deployment/) for visual
representation.

## Docker Compose environments

### 1. Development (`docker-compose.dev.yaml`)

**Purpose**: Local development. The SQL Server volume persists, and each run of the
schema jobs resets the databases (`CLEAR_DATABASE=true`).

**Features**:

- Persistent SQL Server volume
- NuGet package volume, mounted in the running `api` container
- Swagger UI enabled (not served in Production; the OpenAPI document is)
- Seed data included
- Local Mailpit SMTP server for dev email testing
- Local SeaweedFS S3-compatible object storage for photo uploads
- `CLEAR_DATABASE=true` (drops and recreates schema)

**Services**:

```yaml
sqlserver                             # SQL Server 2025 (port 1434)
schema-application                       # App schema publish (sqlpackage)
schema-application-staging   # Load schema publish (sqlpackage)
schema-pipeline            # Pipeline's own schema publish (sqlpackage)
pipeline                     # Pipeline generation (--mocked --truncate)
pipeline-transform-load      # Loads the pipeline's output into the app schema
api           # Web API (ports 8080, 8081)
web                # React Router website (port 3000)
mailpit            # Local dev SMTP server + UI (port 8025)
seaweedfs           # S3-compatible object storage (ports 8333, 8888, 9333, 23646)
```

**Start Development Environment**:

```bash
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up -d
```

**Access**:

- Website: http://localhost:3000
- API Swagger: http://localhost:8080/swagger
- Health Check: http://localhost:8080/health
- Mailpit UI: http://localhost:8025
- SQL Server: localhost:1434 (sa credentials from .env.dev)
- SeaweedFS S3 API: http://localhost:8333 (credentials from
  `SEAWEEDFS_ACCESS_KEY_ID`/`SEAWEEDFS_SECRET_ACCESS_KEY` in .env.dev)
- SeaweedFS Filer UI: http://localhost:8888
- SeaweedFS Master UI: http://localhost:9333

**Stop Environment**:

```bash
# Stop services (keep volumes)
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down

# Stop and remove volumes (fresh start)
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down -v
```

### 2. Testing (`docker-compose.test.yaml`)

**Purpose**: Automated CI/CD testing in an isolated environment

**Features**:

- Fresh database each run
- All test suites execute in parallel
- Test results exported to `./test-results/`
- Test containers and one-shot jobs exit when they finish; `sqlserver` and
  `seaweedfs` run until `down`
- Fully isolated testnet network

**Services**:

```yaml
sqlserver                             # Test database
schema-application                       # Fresh app schema
schema-application-staging   # Fresh Load schema
schema-pipeline            # Fresh pipeline schema
pipeline                     # Pipeline generation (--mocked --truncate)
pipeline-transform-load      # Loads the pipeline's output into the app schema
seaweedfs          # S3-compatible object storage
api-specs          # Reqnroll BDD tests
unit-tests         # Biergarten.Api.Features.Tests and Biergarten.Storage.Tests unit test projects
web-tests     # Unit, Storybook Vitest + Playwright suites (own Playwright image)
```

**Run Tests**:

```bash
# Run all tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests web-tests

# View results (deploy/compose/test-results/, not a repo-root test-results/ — the
# compose file's volume mount is relative to deploy/compose/docker-compose.test.yaml)
ls -la deploy/compose/test-results/
cat deploy/compose/test-results/api-specs/results.trx
cat deploy/compose/test-results/Biergarten.Api.Features.Tests.trx

# Clean up
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

`wait` blocks until `api-specs`, `unit-tests`, and `web-tests` have all
stopped, regardless of which one finishes first; `up --abort-on-container-exit`
isn't used here because the one-shot `schema-application*`/`pipeline`/
`pipeline-transform-load` jobs and `web-tests` (no database
dependency) can exit before the other test containers, which would end the
run prematurely. See
[Testing](../../web/testing/#running-tests-with-docker-recommended) for details.

### 3. Production (`docker-compose.prod.yaml`)

**Purpose**: Production-ready deployment

**Features**:

- Production logging levels
- Swagger UI is not served (`/swagger` returns 404); the OpenAPI document
  (`MapOpenApi`) and `/health` remain available
- No database clearing
- Optimized build configurations
- Health checks on every long-running service
- Restart policies that survive a reboot (see
  [Restart tolerance](#restart-tolerance))
- Security hardening
- Only `web` publishes a port to the host, bound to `127.0.0.1` so a
  reverse proxy can sit in front of it; `sqlserver`, `api` and `seaweedfs`
  are reachable only from other containers on `prodnet` (named
  `biergarten-prodnet` so the seed job can join it from its own Compose project)
- Seeding is a separate, explicitly run compose file
  (`docker-compose.prod.seed.yaml`), so an `up` or a restart leaves the existing
  catalogue as it is. See [Production data](#production-data) below.

**Services**:

```yaml
sqlserver         # Production SQL Server (internal only)
api          # Production API (internal only, no published ports)
seaweedfs         # S3-compatible object storage (internal only)
web               # Production website (127.0.0.1:5656, the only host binding)
```

Migrating and seeding are run-once jobs kept outside this file. Run them
explicitly at deploy time: see
[Migrating production](#migrating-production-docker-composeprodmigrateyaml) and
[Seeding production](#seeding-production-docker-composeprodseedyaml).

**Deploy Production**:

```bash
# One time, before the first `up`: the data volumes are external, so Compose
# expects them to exist already.
docker volume create biergartendata-prod
docker volume create seaweedfsdata-prod
docker volume create dataprotection-prod

docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml pull
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml up -d
```

Docker seeds each volume with the ownership the image expects and labels it for
SELinux, so the host needs no `chown` and no `:z`/`:Z` mount options on
enforcing distributions such as RHEL, AlmaLinux and Fedora.

#### Publishing images (`.gitlab/ci/publish.yml`)

The prod compose files pull the published images: `api` and `web` in `docker-compose.prod.yaml`,
`schema-application` and `schema-application-staging` in `docker-compose.prod.migrate.yaml`, and
`pipeline-transform-load` in `docker-compose.prod.seed.yaml`.
The dev, test and database-only files use bare local image names such as `schema-pipeline`.
`schema-pipeline` and `pipeline` are published but no prod compose file pulls them. The `publish` job
builds and pushes six of these to the GitLab container registry from one matrix job;
`pipeline-transform-load` is published separately by the
`publish-pipeline-transform-load` job, which also bakes the Git LFS seed
`apps/pipeline/seed/Biergarten.Database.Pipeline.bak` into its image as `pipeline.bak` (see [Production data](#production-data)):

| Trigger              | Tags applied                                                                          |
| -------------------- | ------------------------------------------------------------------------------------- |
| Push to `production` | the commit SHA (`registry.gitlab.com/aaronpo97/the-biergarten-app/<image>:sha-<sha>`) |
| Push of a `v*` tag   | the SHA, the version from the tag (leading `v` stripped), and `latest`                |

`IMAGE_TAG` selects which tag the prod compose files pull; it defaults to
`latest` when unset. The semver tag drops the git tag's leading `v`, so pulling
the image published from git tag `v1.4.0` means setting `IMAGE_TAG=1.4.0`, not
`v1.4.0`:

```bash
IMAGE_TAG=1.4.0 docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml pull
```

Building locally still works with `docker compose build` or `up --build`; it
just tags the result with the same `registry.gitlab.com/...` name as the published image.

`latest` only exists once a `v*` tag has been pushed, so deploying the newest
`production` build before the first release means naming its commit tag explicitly:
`sha-<40-hex commit>`.

The registry is private, so Docker needs a login before a pull. Use a GitLab
project deploy token with only the `read_registry` scope (separate from any
`glab` CLI auth):

```bash
echo "$DEPLOY_TOKEN" | docker login registry.gitlab.com -u <deploy-token-username> --password-stdin
```

#### Deploying with Ansible

The `deploy/ansible/` directory automates this on the VPS: it
logs in to the GitLab container registry from a Vault-stored deploy token, pulls the images for a required
`-e image_tag=...`, templates `.env.prod`, runs both schema migrations
(`schema-application`, then `schema-application-staging`) on every
deploy (`skip_migrate=true` skips them for a rollback), and brings the stack up.
The first deploy additionally creates the
volumes and runs `pipeline-transform-load`, only when
`biergarten_init=true` and `confirm_seed=true` are both passed. See [Ansible
deployment](../ansible/) for usage, rollback and risks. The commands in the
sections below are the equivalent manual steps.

#### Migrating production (`docker-compose.prod.migrate.yaml`)

`schema-application` and `schema-application-staging` run as their own
standalone, run-once compose file, so an operator publishes the schemas
explicitly, on their own schedule. Both attach to the external
`biergarten-prodnet` network, which the main prod stack creates, and set
`CLEAR_DATABASE=false` so a run never drops the database.
`schema-application-staging` must run after `schema-application`, since
its `Load` schema depends on the app schema already existing:

```bash
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.migrate.yaml \
  run --rm schema-application
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.migrate.yaml \
  run --rm schema-application-staging
```

`run` builds the image only when `--build` is passed; omit it to run the
already-pulled `image:` instead.

`sqlpackage` diffs the project's declared schema against the target database, so
a re-run applies only what differs. Run this with `sqlserver` already up and
healthy, and before `pipeline-transform-load`.

#### Restart tolerance

`sqlserver`, `api`, `seaweedfs` and `web` run under
`restart: unless-stopped`, so the stack returns on its own after a container
crash, a Docker daemon restart or a host reboot, provided the Docker daemon starts
at boot. The Ansible deploy uses a rootless daemon, which needs
`loginctl enable-linger biergarten-deploy` and `systemctl --user enable docker`.
A system daemon needs `systemctl enable docker`. The migrate and seed jobs stay
out of the stack, so a reboot leaves them alone.

The daemon replays restart policies without replaying the `depends_on` graph, so
after a reboot the containers come back in arbitrary order and each one
tolerates a dependency that arrives late. `api` opens the database and S3
connections for requests lazily. Its featured-brewery background service also
queries the database at startup, and retries a failed run after a delay that
doubles each time. `web` answers with its own error
states while `api` is still coming up.

Health checks report when the stack has converged:

| Service     | Probe                                                                                                              |
| ----------- | ------------------------------------------------------------------------------------------------------------------ |
| `sqlserver` | `sqlcmd -Q 'SELECT 1'`, with a 30s start period and 12 retries                                                     |
| `api`       | `GET /health` spoken over bash's `/dev/tcp` — the .NET runtime image carries bash and no HTTP client               |
| `seaweedfs` | `curl http://localhost:8333/status`, the S3 gateway, which serves once the master, volume and filer servers are up |
| `web`       | `wget --spider http://127.0.0.1:5656/healthz`, answered by Express alone and so independent of the API             |

`sqlserver` also carries `stop_grace_period: 60s`, giving a checkpoint time to
finish on shutdown instead of being recovered on the next start.

Deploy and wait for the stack to report healthy, or check convergence after a
reboot:

```bash
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml up -d --wait
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml ps
```

#### Seeding production (`docker-compose.prod.seed.yaml`)

Production never runs the pipeline's generator live. Instead,
`pipeline-transform-load` restores a pre-built backup of the
pipeline database (the Git LFS file `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`,
baked into its own image, `pipeline-transform-load`, by the
`publish-pipeline-transform-load` CI job in `.gitlab/ci/publish.yml`), re-uploads the generated users'
avatars into object storage, and then runs the `Load.*` stored procedures to load the
restored data into the app schema — all three steps in one container, one
run:

```bash
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.seed.yaml \
  run --rm pipeline-transform-load
```

`pipeline-transform-load` writes the restored backup into the
`biergartendata-prod` volume it shares with the long-running `sqlserver`
container (mounted at `/var/opt/mssql` in both), running as that image's own
`mssql` service account (UID/GID 10001) so the backup file it writes is readable
by the engine process restoring it.

The job runs as the `biergarten-prod-seed` Compose project and attaches to the
external `biergarten-prodnet` network, which the main prod stack creates, so it
reaches `sqlserver` and `seaweedfs` under the same hostnames the API uses. It
exits when seeding finishes; `--rm` removes the container. Bring the prod stack
up first, because the seed project has no visibility into the other project's
health checks, so a run started before SQL Server is accepting connections
fails.

#### First deploy and reset order

The Ansible playbook automates the first deploy (see
[Deploying with Ansible](#deploying-with-ansible)). It starts only `sqlserver` and
`seaweedfs`, migrates, seeds, and then starts the full stack. The manual steps
below start the full stack first, so they end with `restart api`. On a fresh host,
run them in this order:

```bash
docker volume create biergartendata-prod
docker volume create seaweedfsdata-prod
docker volume create dataprotection-prod

docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml pull
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml up -d --wait

docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.migrate.yaml pull
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.migrate.yaml \
  run --rm schema-application
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.migrate.yaml \
  run --rm schema-application-staging
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.seed.yaml pull
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.seed.yaml \
  run --rm pipeline-transform-load

docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml restart api
```

To reset the database, stop the stack and recreate the SQL Server volume before
the `up`:

```bash
docker compose --env-file deploy/compose/.env.prod -f deploy/compose/docker-compose.prod.yaml down
docker volume rm biergartendata-prod
docker volume create biergartendata-prod
```

SQL Server reads `MSSQL_SA_PASSWORD` only when it first initialises
`/var/opt/mssql`, so a volume created under an earlier `DB_PASSWORD` keeps the
old `sa` password and every login fails with `Login failed for user 'sa'`.
Recreating the volume applies the current `DB_PASSWORD`. If the load step of a
seed run fails, all its database changes roll back.
Correct the cause and run the seed job again. `down` leaves
`seaweedfsdata-prod` in place, so uploaded images survive.

A `DB_PASSWORD` containing `$` is interpolated by Compose; double the character
(`$$`) to keep it literal.

#### Production data

A production deployment seeded this way serves the data in the committed
`apps/pipeline/seed/Biergarten.Database.Pipeline.bak`.
That backup holds LLM-generated content (`gpt-6-luna`), not `--mocked` fixtures.
To replace it, see [Create the seed backup](../../pipeline/seed-backup/).
Review
[Pipeline ethics, bias, and known issues](../../pipeline/ethics-and-known-issues/)
for the AI-generated-content disclosure that applies to a deployment seeded from it.

The website meets that obligation with `AiDisclosureDialog`
(`apps/web/app/features/home/components/interactive/AiDisclosureDialog/AiDisclosureDialog.tsx`),
which the root route renders on every full page load, whichever route the
visitor lands on. It is part of the server-rendered HTML rather than mounted
after hydration, so the disclosure is on screen with the first paint.
Acknowledging it hides the dialog for the remainder of that page load; a new
load shows it again.

Keep the seed job and the dialog together: any deployment that runs
`docker-compose.prod.seed.yaml` needs the disclosure in place to satisfy the
ethics documentation.

### 4. Database only (`docker-compose.db.yaml`)

**Purpose**: Run the database, schemas, seed data and object storage for local
backend development outside Docker (for example, `dotnet run` against a
containerized SQL Server)

**Services**:

```yaml
sqlserver                    # SQL Server 2025 (host port SQLSERVER_HOST_PORT, default 1434)
schema-application           # App schema publish (sqlpackage)
schema-application-staging   # Load schema publish (sqlpackage)
schema-pipeline              # Pipeline's own schema publish (sqlpackage)
pipeline                     # Pipeline generation (--mocked --truncate)
pipeline-transform-load      # Loads the pipeline's output into the app schema
seaweedfs                    # S3-compatible object storage (ports 8333, 8888, 9333, 23646)
mailpit                      # Optional, profile "mail": SMTP capture + UI (ports 1025, 8025)
```

No `api` or `web` container. Uses `.env.dev`, the same file as development.

**Start**:

```bash
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.db.yaml up -d

# Also capture email, for an API that runs outside Docker:
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.db.yaml --profile mail up -d

# Use the standard SQL Server port 1433:
SQLSERVER_HOST_PORT=1433 docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.db.yaml up -d
```

## Service dependencies

Docker Compose manages startup order using health checks:

```mermaid
graph TD
    A[sqlserver: health check passes] --> B[schema-application: completes successfully]
    B --> H[schema-application-staging: completes successfully]
    A --> F[schema-pipeline: completes successfully]
    F --> G[pipeline: completes successfully]
    E[seaweedfs: container started] --> G
    H --> C[pipeline-transform-load: completes successfully]
    G --> C
    C --> D[api-specs / unit-tests: start when ready]
    W[web-tests: no depends_on, starts at once]
    E --> API[dev api: starts when ready]
    C --> API
    API --> WEB[dev web: starts after api starts]
```

In development, `pipeline` also depends on `seaweedfs`
(`condition: service_started`, not a health check), and `api` depends on
`seaweedfs` the same way alongside `pipeline-transform-load`.

Production has a shorter chain, because the migrate and seed jobs run outside
the stack: `api` waits for `seaweedfs` to pass its health check, and
`web` waits for `api` to report healthy. This ordering applies to
`docker compose up`; see [Restart tolerance](#restart-tolerance) for what
happens on a host reboot.

**Health Check Example** (SQL Server):

```yaml
healthcheck:
  test:
    [
      'CMD-SHELL',
      "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '${DB_PASSWORD}' -C -Q 'SELECT 1' || exit 1",
    ]
  interval: 10s
  timeout: 5s
  retries: 12
  start_period: 30s
```

**Dependency Configuration**:

```yaml
api:
  depends_on:
    pipeline-transform-load:
      condition: service_completed_successfully
```

## Volumes

### Persistent volumes

**Development**:

- `sqlserverdata-dev` - Database files. The volume persists; the schema jobs drop
  and recreate the databases
- `nuget-cache-dev` - Mounted at `/root/.nuget/packages` in the running `api`
  container. Image builds use the Docker layer cache
- `seaweedfsdata-dev` - SeaweedFS object storage data persists between restarts

**Testing**:

- `sqlserverdata-test` - Test database files, removed by `down -v`
- `seaweedfsdata-test` - SeaweedFS object storage data for tests, removed by `down -v`

**Production**:

- `biergartendata-prod` - Database files, external; survives `down -v`
- `seaweedfsdata-prod` - SeaweedFS object storage, external; survives `down -v`
- `dataprotection-prod` - ASP.NET DataProtection key ring for `api`,
  external; survives `down -v`

See [Production data volumes](#production-data-volumes).

### Compose project names

Docker names a non-external volume `<project>_<volume>`. Each compose file sets its
project name with a top-level `name:`, so the volume names do not depend on the
folder that holds the file:

| Compose file                                        | Project           | Example volume                       |
| --------------------------------------------------- | ----------------- | ------------------------------------ |
| `docker-compose.dev.yaml`, `docker-compose.db.yaml` | `biergarten-dev`  | `biergarten-dev_sqlserverdata-dev`   |
| `docker-compose.test.yaml`                          | `biergarten-test` | `biergarten-test_sqlserverdata-test` |
| `docker-compose.prod.yaml`                          | `biergarten`      | external volumes, see below          |

Before the names were set, the project name came from the old `web/` folder, so
an older local dev database is in `web_sqlserverdata-dev`.

> **Warning:** The next `up` of the dev or database-only stack drops and recreates
> the app and pipeline databases (`CLEAR_DATABASE=true`), which includes copied
> data. Keep the `web_*` volumes while you need the data. To keep the copied data,
> do the copy steps below, and then start only `sqlserver`:
>
> ```bash
> docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.db.yaml up -d sqlserver
> ```

To keep that data, copy
it once into the new volume, then remove the old stopped containers that still
hold the `dev-env-*` names:

```bash
docker volume create \
  --label com.docker.compose.project=biergarten-dev \
  --label com.docker.compose.volume=sqlserverdata-dev \
  biergarten-dev_sqlserverdata-dev
docker run --rm -v web_sqlserverdata-dev:/from:ro -v biergarten-dev_sqlserverdata-dev:/to \
  busybox cp -a /from/. /to/
docker ps -a --filter label=com.docker.compose.project=web --format '{{.Names}}' | xargs docker rm
```

The copied database keeps the `sa` password it was created with, so use the
`.env.dev` that created it. A new `.env.dev` from `generate-env.sh` has a different
`DB_PASSWORD`, and SQL Server then rejects the login. Repeat the copy for
`web_seaweedfsdata-dev` if it exists. Remove the `web_*` volumes once the new stack
works.

### Mounted volumes

**Test Results**:

```yaml
volumes:
  - ./test-results:/app/test-results
```

Test results are written to host filesystem for CI/CD integration.

### Production data volumes

`biergartendata-prod`, `seaweedfsdata-prod` and `dataprotection-prod` are
declared `external: true`. Compose removes only the volumes it owns, so
`docker compose down -v` tears the stack down and leaves the database and the
uploaded photos in place. Deleting them takes an explicit `docker volume rm`.

The trade-off is that Compose creates none of them, and `up` fails with a clear
error until all three exist, hence the `docker volume create` step in
[Deploy Production](#3-production-docker-composeprodyaml). External volumes also
carry their literal name rather than a `<project>_` prefix, so
`docker volume ls` shows `biergartendata-prod`, `seaweedfsdata-prod` and
`dataprotection-prod` unprefixed, unlike the `biergarten-dev_` and `biergarten-test_` prefixed volumes of the dev
and test stacks.

With a system daemon, all three live under `/var/lib/docker/volumes`. With the
rootless daemon of the Ansible deploy, they live under
`~/.local/share/docker/volumes` of the deploy user. To put them on a specific
disk, set the daemon's `data-root` (`/etc/docker/daemon.json`, or
`~/.config/docker/daemon.json` for a rootless daemon), or mount the disk at the
data directory.

Back up the database through SQL Server rather than by copying its files, since
a file copy taken while the engine is running can be torn:

```bash
docker exec prod-env-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P '<db-password>' -C \
  -Q "BACKUP DATABASE [<db-name>] TO DISK = '/var/opt/mssql/data/backup.bak'"
docker cp prod-env-sqlserver:/var/opt/mssql/data/backup.bak .
```

Object storage can be archived directly, with the stack stopped:

```bash
docker run --rm -v seaweedfsdata-prod:/data -v "$PWD:/backup" \
  alpine tar czf /backup/seaweedfs.tar.gz -C /data .
```

### Upgrading SQL Server 2022 volumes to 2025

The compose files pin `mcr.microsoft.com/mssql/server:2025-CU10-ubuntu-24.04`.
SQL Server 2025 upgrades 2022 database files in place on first start, and the
upgrade cannot be reversed, so take a backup first.

1. Back up the database with the `BACKUP DATABASE` command shown above.
2. Stop the stack (omit `-v`):
   `docker compose --env-file deploy/compose/.env.<env> -f deploy/compose/docker-compose.<env>.yaml down`.
3. Pull the new image and start the stack. The existing volume
   (`sqlserverdata-dev`, `biergartendata-prod`) is mounted unchanged and the
   engine upgrades the files at startup.
   On dev, a full `up` also drops and recreates the databases
   (`CLEAR_DATABASE=true`). To keep the upgraded data, start only `sqlserver`.
4. Check `docker logs <env>-env-sqlserver` for the upgrade messages and wait for
   the `sqlcmd` healthcheck to report healthy.

Dev and test volumes can also be recreated from scratch with `down -v`, which
reruns the schema, pipeline, and load steps against 2025.

## Networks

Each environment uses isolated bridge networks:

- `devnet` - Development network
- `testnet` - Testing network (fully isolated)
- `prodnet` - Production network

## Environment variables

All containers except `mailpit` and `web-tests` get environment variables from
`.env` files:

```yaml
env_file: '.env.dev' # or .env.test, .env.prod

environment:
  ASPNETCORE_ENVIRONMENT: 'Development'
  DOTNET_RUNNING_IN_CONTAINER: 'true'
  DB_SERVER: '${DB_SERVER}'
  DB_NAME: '${DB_NAME}'
  DB_USER: '${DB_USER}'
  DB_PASSWORD: '${DB_PASSWORD}'
  ACCESS_TOKEN_SECRET: '${ACCESS_TOKEN_SECRET}'
  REFRESH_TOKEN_SECRET: '${REFRESH_TOKEN_SECRET}'
  CONFIRMATION_TOKEN_SECRET: '${CONFIRMATION_TOKEN_SECRET}'
  SEAWEEDFS_SERVICE_URL: '${SEAWEEDFS_SERVICE_URL}'
  SEAWEEDFS_ACCESS_KEY_ID: '${SEAWEEDFS_ACCESS_KEY_ID}'
  SEAWEEDFS_SECRET_ACCESS_KEY: '${SEAWEEDFS_SECRET_ACCESS_KEY}'
  SEAWEEDFS_BUCKET: '${SEAWEEDFS_BUCKET}'
```

For complete list, see
[Environment Variables](../../web/environment-variables/).

## Common commands

### View services

```bash
# Running services
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml ps

# All containers (including stopped)
docker ps -a
```

### View logs

```bash
# All services
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml logs -f

# Specific service
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml logs -f api

# Last 100 lines
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml logs --tail=100 api
```

### Execute commands in container

```bash
# Interactive shell
docker exec -it dev-env-api bash

# Open sqlcmd (replace <db-password> with the value of DB_PASSWORD from .env.dev)
docker exec -it dev-env-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '<db-password>' -C
```

### Restart services

```bash
# Restart all services
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml restart

# Restart specific service
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml restart api

# Rebuild and restart
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up -d --build api
```

### Build images

```bash
# Build all images
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml build

# Build specific service
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml build api

# Build without cache
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml build --no-cache
```

### Clean up

```bash
# Stop and remove containers
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down

# Remove containers and volumes
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down -v

# Remove containers, volumes, and images
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down -v --rmi all

# System-wide cleanup
docker system prune -af --volumes
```

## Dockerfile structure

### Multi-stage build

The Biergarten.Api and Biergarten.Api.Specs Dockerfiles copy only the build props and the project files before
`dotnet restore`. The restore layer then stays cached until a project file or a package version
changes. `COPY --parents` keeps each file's folder path, so the `ProjectReference` paths still
resolve. It needs the `docker/dockerfile:1` syntax line.

```dockerfile
# syntax=docker/dockerfile:1
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY --parents Directory.Build.props Directory.Packages.props global.json **/*.csproj ./
RUN dotnet restore "Project/Project.csproj"
COPY . .
RUN dotnet build "Project/Project.csproj" -c Release

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Project/Project.csproj" -c Release -o /app/publish

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Project.dll"]
```

## Additional resources

- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [SQL Server Docker Images](https://hub.docker.com/_/microsoft-mssql-server)
