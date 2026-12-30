---
title: Environment variables for the backend, frontend, and Docker
description: 'Environment variables used by the backend, frontend, and Docker containers.'
lastUpdated: 2026-12-28
tags:
  - environment-variables
  - configuration
  - secrets
  - docker
---

This document covers the environment variables used by the Biergarten stack.
[Other variables](#other-variables) lists the variables for tools and deployment.

## Overview

The application uses environment variables for:

- **.NET API backend** - database connections, token secrets, runtime settings
- **React Router website** - API base URL and session signing
- **Docker containers** - environment-specific orchestration

## Configuration patterns

### Backend (.NET API)

Configuration is read through `IConfiguration`, with most keys named as constants
in `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`. `Program.cs` reads
`DATAPROTECTION_KEYS_PATH` by its name. Required values go through
`ConfigurationHelpers.GetKeyOrThrow` (and the typed `GetIntKeyOrThrow` /
`GetBooleanKeyOrThrow`), which throw an `InvalidOperationException` when a value
is missing or unparseable.

### Frontend (`apps/web`)

The website reads runtime values from the server environment for its auth and
API integration. In Docker, the `web` service is wired into the same
`deploy/compose/.env.dev` / `.env.prod` files as the backend; running it
locally with `npm run dev` reads from the shell environment.

### Docker

Environment-specific `.env` files loaded via `env_file:` in the `deploy/compose/docker-compose.*.yaml` files:

- `.env.dev` - Development
- `.env.test` - Testing
- `.env.prod` - Production

### Generating an env file

`deploy/compose/generate-env.sh` copies `.env.example` to a target file and replaces the
secret-bearing values (`DB_PASSWORD`, `ACCESS_TOKEN_SECRET`,
`REFRESH_TOKEN_SECRET`, `CONFIRMATION_TOKEN_SECRET`, `SESSION_SECRET`,
`SMTP_USERNAME`, `SMTP_PASSWORD`, `SEAWEEDFS_ACCESS_KEY_ID`,
`SEAWEEDFS_SECRET_ACCESS_KEY`) with freshly randomized ones via `openssl`.
It also writes the generated password into the commented `# DB_CONNECTION_STRING=` line.
Non-secret values stay the same. The output file is written with `600`
permissions.

```bash
cd deploy/compose
./generate-env.sh .env.dev
```

Pass the output path, and optionally a template path, as arguments (default
output: `.env`, default template: `.env.example`). The script prompts before
overwriting an existing file. Randomized `SMTP_USERNAME`/`SMTP_PASSWORD` are dev
placeholders; replace them with real provider credentials for
staging/production.

## Backend variables (.NET API)

### Database connection

**Option 1: Component-Based (Recommended for Docker)**

Build connection string from individual components:

```bash
DB_SERVER=sqlserver,1433          # SQL Server host and port
DB_NAME=Biergarten                # Database name
DB_USER=sa                        # SQL Server username
DB_PASSWORD=YourStrong!Passw0rd   # SQL Server password
DB_TRUST_SERVER_CERTIFICATE=True  # Optional, defaults to True
```

**Option 2: Full Connection String (Local Development)**

Provide complete connection string:

```bash
DB_CONNECTION_STRING="Server=localhost,1433;Database=Biergarten;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
```

**Priority**: `DB_CONNECTION_STRING` is checked first. If not found, connection
string is built from components.

**Implementation**: See `DefaultSqlConnectionFactory.cs`

### JSON Web Token (JWT) authentication secrets (backend)

The backend uses separate secrets for different token types to enable
independent key rotation and validation isolation.

```bash
# Access token secret (1-hour tokens)
ACCESS_TOKEN_SECRET=<generated-secret>              # Signs short-lived access tokens

# Refresh token secret (21-day tokens)
REFRESH_TOKEN_SECRET=<generated-secret>             # Signs long-lived refresh tokens

# Confirmation token secret (30-minute tokens)
CONFIRMATION_TOKEN_SECRET=<generated-secret>        # Signs email confirmation tokens

# Website base URL (used in confirmation emails)
WEBSITE_BASE_URL=https://thebiergarten.app          # Base URL for the website
```

**Security Requirements**:

- Use at least 32 characters per secret
- Use secrets generated from 127 or more random bytes in production (base64
  encoding turns 127 bytes into a longer string, well over 127 characters)
- Generate secrets with a cryptographically secure random function
- Never reuse secrets across token types or environments
- Rotate secrets periodically in production

`deploy/compose/generate-env.sh` (see [Generating an env file](#generating-an-env-file))
generates its JWT/session secrets with `openssl rand -base64 32`, i.e. 32 raw
bytes rather than the 127 recommended above. It's fine for development and
testing; for production, generate secrets manually with the 127-byte commands
below and set them in `.env.prod` yourself.

**Generate Secrets**:

**macOS/Linux - Generate a cryptographically secure base64 secret (127 raw
bytes)**

```bash
openssl rand -base64 127
```

**Windows - PowerShell 5.1 compatible (cryptographically secure, 127 raw
bytes)**

```powershell
$bytes = New-Object byte[] 127
$rng = [System.Security.Cryptography.RNGCryptoServiceProvider]::new()
$rng.GetBytes($bytes)
[Convert]::ToBase64String($bytes)
$rng.Dispose()
```

**Windows - PowerShell 7+ compatible (cryptographically secure, 127 raw bytes)**

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(127))
```

**Token Expiration**:

- **Access tokens**: 1 hour
- **Refresh tokens**: 21 days
- **Confirmation tokens**: 30 minutes

(Defined in the `TokenServiceExpirationHours` class in `apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs`.)

**JWT Implementation**:

- **Algorithm**: HS256 (HMAC-SHA256)
- **Handler**: Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler
- **Validation**: Token signature, expiration, and malformed token checks

### Brewery writes (backend)

```bash
BREWERY_MAX_FOUNDING_YEARS_AHEAD=4
```

- **Required**: No
- **Purpose**: The number of years after the current UTC year that `foundedYear` can be in brewery
  create and update. The earliest year is 1000.
- **Values**: A whole number from 0 to 100. The API does not start with any other value.

### Featured brewery (backend)

```bash
FEATURED_BREWERY_SELECTION_STRATEGY=Random
FEATURED_BREWERY_COOLDOWN_DAYS=7
FEATURED_BREWERY_STARTUP_MAX_RETRIES=5
```

- **Required**: No
- **Default**: `Random`, `7` and `5`
- **Effect**: Sets the selection strategy of the daily rotation, the number of days for which a
  featured brewery is not selected again, and the number of retries of a failed startup rotation
- **Cooldown fallback**: If each brewery is in cooldown, the rotation selects the least recently
  featured brewery
- **Retries**: The delay starts at 5 seconds and doubles for each retry
- **Validation**: The API stops at startup if the strategy name is unknown, if the cooldown is not a
  whole number from 1 to 30, or if the retry count is not a whole number from 0 to 5

### Schema publish control

```bash
CLEAR_DATABASE=true
```

- **Required**: No
- **Default**: `false`
- **Effect**: If set to `true`, drops and recreates the database before
  publishing the schema
- **Usage**: Development and testing environments only
- **Warning**: Never use in production

### Seed-data pipeline

```bash
PIPELINE_DB_NAME=BiergartenPipeline
```

- **Required**: Yes, for `schema-application-staging` (needs it as
  a `PipelineDbName` SQL variable, to create its cross-database synonyms into
  the pipeline database), `schema-pipeline` and `pipeline`
  (as the `DB_NAME` of the pipeline's own, separate database), and
  `pipeline-transform-load` (only on the backup-restore path, to name
  the database it restores into)
- **Effect**: Names the second SQL Server database the seed-data pipeline
  writes into — separate from the app's own `DB_NAME` database, on the same
  server
- **Implementation**: see [Database](../../web/database/#data-seeding) and the
  [Pipeline README](../../pipeline/)

### ASP.NET Core configuration

```bash
ASPNETCORE_ENVIRONMENT=Development    # Development, Production, Staging
ASPNETCORE_URLS=http://0.0.0.0:8080  # Binding address and port
DOTNET_RUNNING_IN_CONTAINER=true     # Flag for container execution
```

`ASPNETCORE_URLS` is hardcoded directly in `docker-compose.dev.yaml` and
`docker-compose.prod.yaml`, so it's required only for Docker. Outside Docker,
`dotnet run` falls back to the `http` profile in
`Biergarten.Api/Properties/launchSettings.json` (`http://localhost:5069`), so manual
backend setup (see [Getting Started](../../web/getting-started/#manual-backend-setup))
doesn't need to set it.

### Slow request logging

`PerformanceLoggingBehavior` reads its threshold from the `PerformanceLogging`
section of `Biergarten.Api/appsettings.json`. Any request handled in at least this
many milliseconds is logged as a warning.

```json
"PerformanceLogging": {
  "SlowRequestThresholdMs": 500
}
```

The value can be overridden with the environment variable
`PerformanceLogging__SlowRequestThresholdMs`. The setting is bound through
`IOptionsMonitor`, but .NET's environment-variable configuration provider reads
the process environment once at startup and does not watch for changes, so
editing the variable on a running container has no effect until it restarts.

## Frontend variables (`apps/web`)

The website's core runtime variables are:

```bash
API_BASE_URL=http://api:8080        # Base URL for the .NET API (container DNS name in Docker)
SESSION_SECRET=<generated-secret>        # Cookie session signing secret
NODE_ENV=development                     # Standard Node runtime mode
PORT=3000                                # Port the built server listens on
```

The `web` Docker service hardcodes `API_BASE_URL` to `http://api:8080`
(the backend's in-network service name); only `SESSION_SECRET` is sourced from
the env file. `NODE_ENV` and `PORT` are set per compose file: `development` /
`3000` in dev, `production` / `5656` in prod.

### Frontend variable details

#### `API_BASE_URL`

- **Required**: No. Set it when the API is not at the default address
- **Default in code**: `http://localhost:8080`
- **Used by**: `apps/web/app/features/auth/auth.server.ts`,
  `apps/web/app/features/breweries/breweries.server.ts`,
  `apps/web/app/features/catalog/beers.server.ts`,
  `apps/web/app/features/users/users.server.ts`
- **Purpose**: Routes website auth and API calls to the .NET API

#### `SESSION_SECRET`

- **Required**: No, but set it in every shared or production environment. The code
  default is public
- **Default in local code path**: `dev-secret-change-me`
- **Used by**: React Router cookie session storage in `auth.server.ts`
- **Purpose**: Signs and validates the website session cookie

#### `NODE_ENV`

- **Required**: No
- **Typical values**: `development`, `production`, `test`
- **Purpose**: Controls secure cookie behavior and runtime mode

#### `PORT`

- **Required**: No
- **Default**: `3000`
- **Hardcoded by Docker**: `3000` in dev, `5656` in prod
- **Purpose**: Port that the Express server (`server.js`) binds to

### SMTP configuration (backend)

Read by `apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs` for sending confirmation
and account emails.

```bash
SMTP_HOST=mailpit                        # Required, no default
SMTP_PORT=1025                           # Required
SMTP_USERNAME=<username>                 # Optional, no default
SMTP_PASSWORD=<password>                 # Optional, no default
SMTP_USE_SSL=false                       # Optional, defaults to true
SMTP_FROM_EMAIL=noreply@thebiergarten.app # Required, no default
SMTP_FROM_NAME=The Biergarten App        # Optional, defaults to "The Biergarten"
```

- **Implementation**: `apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs` is
  registered as a scoped service and throws when it's first resolved (the
  first request that sends an email) if `SMTP_HOST`, `SMTP_PORT`, or
  `SMTP_FROM_EMAIL` is missing
- **Local dev**: point at the `mailpit` Docker service (SMTP on port 1025, web
  UI on http://localhost:8025)
- **Production**: point at a real provider (SendGrid, Mailgun, Amazon SES, and
  so on)

### DataProtection keys (backend)

```bash
DATAPROTECTION_KEYS_PATH=/keys   # Optional
```

- Set in `deploy/compose/docker-compose.prod.yaml`, which mounts the `dataprotection-prod` volume at `/keys`.
- The key ring persists across container recreation and deploys.
- The `Dockerfile` creates `/keys` owned by `APP_UID`, so the volume is writable by the app user.

### File storage configuration (backend)

Read by `libs/src/Biergarten.Storage/S3FileStorageProvider.cs` for uploading
and retrieving photos via an S3-compatible object store.

```bash
SEAWEEDFS_SERVICE_URL=http://seaweedfs:8333   # Required, no default
SEAWEEDFS_PUBLIC_URL=http://localhost:8333    # Optional, defaults to SEAWEEDFS_SERVICE_URL
SEAWEEDFS_ACCESS_KEY_ID=admin                 # Required, no default
SEAWEEDFS_SECRET_ACCESS_KEY=secret            # Required, no default
SEAWEEDFS_BUCKET=my-bucket                    # Required, no default
```

- **Implementation**: `S3FileStorageProvider` throws on construction if any of
  the four required values is missing
- **Local dev**: point at the `seaweedfs` Docker service (S3 API on port 8333)
- **Production**: point at any S3-compatible endpoint (AWS S3, a hosted
  SeaweedFS cluster, and so on); `ForcePathStyle` is always enabled, which
  SeaweedFS requires and AWS S3 also accepts
- **`SEAWEEDFS_PUBLIC_URL`**: the endpoint download URLs are signed against,
  used by `GetPresignedUrl` and reaching the API response as
  `PublicUserProfileDto.AvatarUrl`. A presigned URL is signed over its host, so
  this has to be the address the browser uses (`http://localhost:8333` with the
  dev compose file, which publishes the S3 API port), separate from the
  in-network `SEAWEEDFS_SERVICE_URL` the API uploads through. The two can be the
  same value wherever one address serves both

## Docker-specific variables

### SQL Server container

The compose files don't read a `MSSQL_SA_PASSWORD`/`ACCEPT_EULA`/`MSSQL_PID` triple
from the env file; they hardcode `ACCEPT_EULA` and `MSSQL_PID` and map
`DB_PASSWORD` from the env file onto the SQL Server image's own
`MSSQL_SA_PASSWORD` variable:

```yaml
environment:
  ACCEPT_EULA: 'Y'
  MSSQL_SA_PASSWORD: '${DB_PASSWORD}'
  MSSQL_PID: 'Express'
```

**Password Requirements** (for `DB_PASSWORD`, which becomes the SA password):

- Minimum 8 characters
- At least three of these four: uppercase letters, lowercase letters, digits, symbols

## Environment file structure

### Backend/Docker (`deploy/compose/` directory)

```
deploy/compose/.env.example          # Template (tracked in Git)
deploy/compose/.env.dev             # Development config (gitignored)
deploy/compose/.env.test            # Testing config (gitignored)
deploy/compose/.env.prod            # Production config (gitignored)
```

**Setup**:

```bash
cd deploy/compose
./generate-env.sh .env.dev
```

See [Generating an env file](#generating-an-env-file) above — `generate-env.sh`
randomizes the secret-bearing values, so it's the preferred way to create any
`.env.dev`/`.env.test`/`.env.prod` file. A plain copy of the template keeps the
placeholder secrets. Replace each placeholder before you start the stack.
The `ACCESS_TOKEN_SECRET` placeholder is 26 bytes, and token signing needs 32 bytes or more.

**Docker Compose Mapping**:

- `deploy/compose/docker-compose.dev.yaml` → `deploy/compose/.env.dev`
- `deploy/compose/docker-compose.test.yaml` → `deploy/compose/.env.test`
- `deploy/compose/docker-compose.prod.yaml` → `deploy/compose/.env.prod`
- `deploy/compose/docker-compose.prod.seed.yaml` → `deploy/compose/.env.prod`
- `deploy/compose/docker-compose.prod.migrate.yaml` → `deploy/compose/.env.prod`
- `deploy/compose/docker-compose.db.yaml` → `deploy/compose/.env.dev`

## Variable reference table

| Variable                               | Backend | Frontend | Docker | Required  | Notes                                                                           |
| -------------------------------------- | :-----: | :------: | :----: | :-------: | ------------------------------------------------------------------------------- |
| `DB_SERVER`                            |    ✓    |          |   ✓    |   Yes\*   | SQL Server address                                                              |
| `DB_NAME`                              |    ✓    |          |   ✓    |   Yes\*   | Database name                                                                   |
| `DB_USER`                              |    ✓    |          |   ✓    |   Yes\*   | SQL username                                                                    |
| `DB_PASSWORD`                          |    ✓    |          |   ✓    |   Yes\*   | SQL password                                                                    |
| `DB_CONNECTION_STRING`                 |    ✓    |          |        |   Yes\*   | Alternative to components                                                       |
| `DB_TRUST_SERVER_CERTIFICATE`          |    ✓    |          |   ✓    |    No     | Defaults to `True`                                                              |
| `PIPELINE_DB_NAME`                     |    ✓    |          |   ✓    | Yes\*\*\* | Pipeline's own database name, separate from `DB_NAME`                           |
| `ACCESS_TOKEN_SECRET`                  |    ✓    |          |   ✓    |    Yes    | Access token signing                                                            |
| `REFRESH_TOKEN_SECRET`                 |    ✓    |          |   ✓    |    Yes    | Refresh token signing                                                           |
| `CONFIRMATION_TOKEN_SECRET`            |    ✓    |          |   ✓    |    Yes    | Confirmation token signing                                                      |
| `WEBSITE_BASE_URL`                     |    ✓    |          |   ✓    |    Yes    | Website URL for emails                                                          |
| `FEATURED_BREWERY_SELECTION_STRATEGY`  |    ✓    |          |   ✓    |    No     | Defaults to `Random`                                                            |
| `FEATURED_BREWERY_COOLDOWN_DAYS`       |    ✓    |          |   ✓    |    No     | Defaults to `7`                                                                 |
| `FEATURED_BREWERY_STARTUP_MAX_RETRIES` |    ✓    |          |   ✓    |    No     | Defaults to `5`                                                                 |
| `BREWERY_MAX_FOUNDING_YEARS_AHEAD`     |    ✓    |          |   ✓    |    No     | Defaults to `4`                                                                 |
| `SMTP_HOST`                            |    ✓    |          |   ✓    |    Yes    | SMTP server host                                                                |
| `SMTP_PORT`                            |    ✓    |          |   ✓    |    Yes    | SMTP server port                                                                |
| `SMTP_USERNAME`                        |    ✓    |          |   ✓    |    No     | SMTP auth username                                                              |
| `SMTP_PASSWORD`                        |    ✓    |          |   ✓    |    No     | SMTP auth password                                                              |
| `SMTP_USE_SSL`                         |    ✓    |          |   ✓    |    No     | Defaults to `true`                                                              |
| `SMTP_FROM_EMAIL`                      |    ✓    |          |   ✓    |    Yes    | Email sender address                                                            |
| `SMTP_FROM_NAME`                       |    ✓    |          |   ✓    |    No     | Defaults to `The Biergarten`                                                    |
| `SEAWEEDFS_SERVICE_URL`                |    ✓    |          |   ✓    |    Yes    | S3-compatible endpoint URL                                                      |
| `DATAPROTECTION_KEYS_PATH`             |    ✓    |          |   ✓    |    No     | Directory for the DataProtection key ring; framework default storage when unset |
| `SEAWEEDFS_PUBLIC_URL`                 |    ✓    |          |   ✓    |    No     | Endpoint download URLs are signed against; defaults to `SEAWEEDFS_SERVICE_URL`  |
| `SEAWEEDFS_ACCESS_KEY_ID`              |    ✓    |          |   ✓    |    Yes    | S3 access key                                                                   |
| `SEAWEEDFS_SECRET_ACCESS_KEY`          |    ✓    |          |   ✓    |    Yes    | S3 secret key                                                                   |
| `SEAWEEDFS_BUCKET`                     |    ✓    |          |   ✓    |    Yes    | S3 bucket name                                                                  |
| `API_BASE_URL`                         |         |    ✓     |   ✓    |    No     | Website-to-API base URL; defaults to `http://localhost:8080`                    |
| `SESSION_SECRET`                       |         |    ✓     |   ✓    |    No     | Website session signing; set it outside local development                       |
| `NODE_ENV`                             |         |    ✓     |   ✓    |    No     | Runtime mode                                                                    |
| `PORT`                                 |         |    ✓     |   ✓    |    No     | Frontend server port                                                            |
| `CLEAR_DATABASE`                       |         |          |   ✓    |    No     | Read by the schema publish script                                               |
| `ASPNETCORE_ENVIRONMENT`               |    ✓    |          |   ✓    |    No     | ASP.NET environment (defaults to Production when unset)                         |
| `ASPNETCORE_URLS`                      |    ✓    |          |   ✓    |  Yes\*\*  | API binding address                                                             |
| `DOTNET_RUNNING_IN_CONTAINER`          |    ✓    |          |   ✓    |    No     | Container flag                                                                  |

\* Either `DB_CONNECTION_STRING` OR the component variables (`DB_SERVER`,
`DB_NAME`, `DB_USER`, `DB_PASSWORD`) must be provided. `DB_PASSWORD` is also
what the compose files forward as the SQL Server container's
`MSSQL_SA_PASSWORD`; `ACCEPT_EULA` and `MSSQL_PID` are hardcoded in the compose
files rather than read from the env file (see
[SQL Server container](#sql-server-container)).

\*\* Required for Docker, where it's hardcoded in the compose files. Outside
Docker, `dotnet run` falls back to the `applicationUrl` in
`launchSettings.json`.

\*\*\* Required by `schema-application-staging`,
`schema-pipeline`, and `pipeline`; only needed by
`pipeline-transform-load` on the backup-restore path (production).
Not used by `api` or `schema-application`, which only ever talk to `DB_NAME`.

## Other variables

| Variable                    | Used by                     | Notes                                                             |
| --------------------------- | --------------------------- | ----------------------------------------------------------------- |
| `PIPELINE_BAK_RESTORE_PATH` | `pipeline-transform-load`   | Required when `pipeline.bak` is present: path for the backup copy |
| `PIPELINE_DATA_DIRECTORY`   | `pipeline-transform-load`   | Required when `pipeline.bak` is present: SQL Server data folder   |
| `SQLSERVER_HOST_PORT`       | `docker-compose.db.yaml`    | Host port of SQL Server; defaults to `1434`                       |
| `OPENAI_API_KEY`            | `Biergarten.Pipeline`       | Required with `--openai`                                          |
| `IMAGE_TAG`                 | `docker-compose.prod*.yaml` | Tag of the registry images; defaults to `latest`                  |

## Validation

### Backend validation

The featured-brewery settings are validated at startup.
The other variables are validated lazily, the first time the service that reads them is
resolved, so a missing value surfaces on the first request that needs it:

- Missing required variables (`ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET`,
  `CONFIRMATION_TOKEN_SECRET`, `SMTP_HOST`, `SMTP_PORT`, `SMTP_FROM_EMAIL`,
  `WEBSITE_BASE_URL`, `SEAWEEDFS_SERVICE_URL`, `SEAWEEDFS_ACCESS_KEY_ID`,
  `SEAWEEDFS_SECRET_ACCESS_KEY`, `SEAWEEDFS_BUCKET`, DB connection values) cause
  the application to fail with an `InvalidOperationException`
- The HS256 signing library (`Microsoft.IdentityModel`) requires token secrets of 32 bytes
  or more. The application code adds no length check of its own

### Frontend validation

The website relies on runtime defaults for local development and on the server
environment when deployed.

- `API_BASE_URL` defaults to `http://localhost:8080`
- `SESSION_SECRET` falls back to a development-only local secret
- `NODE_ENV` controls secure cookie behavior

## Example configuration files

### `.env.dev` (backend/Docker)

```bash
# Database
DB_SERVER=sqlserver,1433
DB_NAME=Biergarten
DB_USER=sa
DB_PASSWORD=Dev_Password_123!
PIPELINE_DB_NAME=BiergartenPipeline

# JWT Authentication Secrets
ACCESS_TOKEN_SECRET=<generated-with-openssl>
REFRESH_TOKEN_SECRET=<generated-with-openssl>
CONFIRMATION_TOKEN_SECRET=<generated-with-openssl>
WEBSITE_BASE_URL=http://localhost:3000

# Frontend session signing
SESSION_SECRET=<generated-with-openssl>

# SMTP (Mailpit in dev)
SMTP_HOST=mailpit
SMTP_PORT=1025
SMTP_USE_SSL=false
SMTP_FROM_EMAIL=noreply@thebiergarten.app
SMTP_FROM_NAME=The Biergarten App

# SeaweedFS (S3-compatible storage)
SEAWEEDFS_SERVICE_URL=http://seaweedfs:8333
SEAWEEDFS_PUBLIC_URL=http://localhost:8333
SEAWEEDFS_ACCESS_KEY_ID=<generated-with-openssl>
SEAWEEDFS_SECRET_ACCESS_KEY=<generated-with-openssl>
SEAWEEDFS_BUCKET=my-bucket

# Schema publish
CLEAR_DATABASE=true

# ASP.NET Core
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://0.0.0.0:8080
```

`ACCEPT_EULA` and `MSSQL_PID` aren't read from this file — the compose files
hardcode them, and the SQL Server container gets its SA password from
`DB_PASSWORD` above (see [SQL Server container](#sql-server-container)).

### Frontend local runtime example

```bash
API_BASE_URL=http://localhost:8080
SESSION_SECRET=<generated-with-openssl>
NODE_ENV=development
```
