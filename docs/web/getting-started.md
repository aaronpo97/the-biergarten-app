---
title: Getting started — local setup for backend and frontend
description: 'Local setup guide for the .NET backend and React Router frontend.'
lastUpdated: 2026-12-29
tags:
  - getting-started
  - setup
  - onboarding
---

This guide covers local setup for the Biergarten stack: the .NET backend in
`apps/` and `libs/` (one root `Biergarten.slnx`) and the React Router frontend in
`apps/web`.

## Prerequisites

- **.NET SDK 10.0.101+**
- **Node.js 22.22+**
- **Docker Desktop** or equivalent Docker Engine setup

## Recommended path: Docker for backend, Node for frontend

### 1. Clone the repository

```bash
git clone https://gitlab.com/aaronpo97/the-biergarten-app
cd the-biergarten-app
```

### 2. Configure backend environment variables

Generate `.env.dev` with freshly randomized secrets:

```bash
cd deploy/compose
./generate-env.sh .env.dev
cd ../..
```

Use `generate-env.sh` instead of a plain copy of `.env.example`. A copy keeps the
placeholder secrets.

The dev stack reads these values from `.env.dev`. The script fills in the secrets, and the
template supplies the other values:

```bash
# Database and pipeline
DB_SERVER=sqlserver,1433
DB_NAME=Biergarten
DB_USER=sa
DB_PASSWORD=<generated>
PIPELINE_DB_NAME=BiergartenPipeline

# Tokens and the website session
ACCESS_TOKEN_SECRET=<generated>
REFRESH_TOKEN_SECRET=<generated>
CONFIRMATION_TOKEN_SECRET=<generated>
SESSION_SECRET=<generated>
WEBSITE_BASE_URL=http://localhost:3000

# Email (Mailpit in dev); SMTP_HOST, SMTP_PORT and SMTP_FROM_EMAIL have no default
SMTP_HOST=mailpit
SMTP_PORT=1025
SMTP_FROM_EMAIL=noreply@thebiergarten.app

# Object storage (SeaweedFS in dev); all four are required
SEAWEEDFS_SERVICE_URL=http://seaweedfs:8333
SEAWEEDFS_ACCESS_KEY_ID=<generated>
SEAWEEDFS_SECRET_ACCESS_KEY=<generated>
SEAWEEDFS_BUCKET=my-bucket
```

See [Environment Variables](../../web/environment-variables/) for the full list, and its
[Generating an env file](../../web/environment-variables/#generating-an-env-file)
section for details on `generate-env.sh`.

### 3. Start the backend stack

```bash
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up -d
```

This starts SQL Server, the schema publish, seeding, the API, the website (`web`),
Mailpit (local dev SMTP), and SeaweedFS (local dev S3-compatible object storage for
photo uploads).

Available endpoints:

| Service          | URL                           |
| ---------------- | ----------------------------- |
| Website          | http://localhost:3000         |
| API Swagger      | http://localhost:8080/swagger |
| Health Check     | http://localhost:8080/health  |
| Mailpit UI       | http://localhost:8025         |
| SeaweedFS S3 API | http://localhost:8333         |

### 4. Start the frontend

```bash
cd apps/web
npm install
API_BASE_URL=http://localhost:8080 SESSION_SECRET=dev-secret-change-me npm run dev
```

The website will be available at the local address printed by React Router dev.
The `web` container from step 3 also serves the website on port 3000. The dev server
uses Vite's default port (5173), so both can run.

Required frontend runtime variables for local work:

- `API_BASE_URL` - Base URL for the .NET API
- `SESSION_SECRET` - Cookie session signing secret for the website server

### 5. Optional: run Storybook

```bash
cd apps/web
npm run storybook
```

Storybook runs at http://localhost:6006 by default.

## Useful commands

### Backend

```bash
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml logs -f
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml down -v
```

### Frontend

```bash
cd apps/web
npm run lint
npm run typecheck
npm run format:check
npm run test:unit
npm run test:storybook
npm run test:storybook:playwright
```

### Build without the SQL database projects

`Biergarten.Code.slnf` contains the projects of `Biergarten.slnx` except the SQL database projects.
Use it to build the .NET code only.

```bash
dotnet build Biergarten.Code.slnf
```

## Manual backend setup

If you do not want to use Docker, you can run the backend locally.

### 1. Set environment variables

The API accepts `DB_CONNECTION_STRING` or the four `DB_*` parts.
The loader (`Biergarten.Pipeline.TransformLoad`) reads only the four parts, so set them.

```bash
export DB_SERVER="localhost,1433"   # compose SQL Server: localhost,1434
export DB_NAME="Biergarten"
export DB_USER="sa"
export DB_PASSWORD='YourStrong!Passw0rd'
export DB_CONNECTION_STRING="Server=$DB_SERVER;Database=$DB_NAME;User Id=$DB_USER;Password=$DB_PASSWORD;TrustServerCertificate=True;"
export ACCESS_TOKEN_SECRET="<generated>"
export REFRESH_TOKEN_SECRET="<generated>"
export CONFIRMATION_TOKEN_SECRET="<generated>"
export WEBSITE_BASE_URL="http://localhost:3000"
export SEAWEEDFS_SERVICE_URL="http://localhost:8333"
export SEAWEEDFS_ACCESS_KEY_ID="<generated>"
export SEAWEEDFS_SECRET_ACCESS_KEY="<generated>"
export SEAWEEDFS_BUCKET="my-bucket"
# Email: an SMTP server, for example Mailpit
export SMTP_HOST="localhost"
export SMTP_PORT="1025"
export SMTP_USE_SSL="false"
export SMTP_FROM_EMAIL="noreply@thebiergarten.app"
```

### 2. Publish the schemas and load seed data

Three SQL Database Projects to publish: the app schema, the `Load` schema
(synonyms + load procedures, in the app database), and the pipeline's own
schema (in a second database). Then run the generator and the loader.

```bash
# Run from the repo root.
dotnet tool install -g microsoft.sqlpackage  # once per machine
export PIPELINE_DB_NAME="BiergartenPipeline"
PIPELINE_DB_CONNECTION_STRING="Server=$DB_SERVER;Database=$PIPELINE_DB_NAME;User Id=$DB_USER;Password=$DB_PASSWORD;TrustServerCertificate=True;"

# App schema
dotnet build apps/database/Biergarten.Database.Application/Biergarten.Database.Application.sqlproj
sqlpackage /Action:Publish \
  /SourceFile:apps/database/Biergarten.Database.Application/bin/Debug/Biergarten.Database.Application.dacpac \
  /TargetConnectionString:"$DB_CONNECTION_STRING"

# Load schema (needs PipelineDbName for its cross-database synonyms)
dotnet build apps/database/Biergarten.Database.ApplicationStaging/Biergarten.Database.ApplicationStaging.sqlproj
sqlpackage /Action:Publish \
  /SourceFile:apps/database/Biergarten.Database.ApplicationStaging/bin/Debug/Biergarten.Database.ApplicationStaging.dacpac \
  /TargetConnectionString:"$DB_CONNECTION_STRING" \
  /Variables:PipelineDbName="$PIPELINE_DB_NAME"

# Pipeline's own schema, in its own database
dotnet build apps/database/Biergarten.Database.Pipeline/Biergarten.Database.Pipeline.sqlproj
sqlpackage /Action:Publish \
  /SourceFile:apps/database/Biergarten.Database.Pipeline/bin/Debug/Biergarten.Database.Pipeline.dacpac \
  /TargetConnectionString:"$PIPELINE_DB_CONNECTION_STRING"

# Generate seed data into the pipeline database (deterministic, no model or network)
dotnet run --project apps/pipeline/src/Biergarten.Pipeline -- \
  --mocked --truncate --connection-string "$PIPELINE_DB_CONNECTION_STRING"

# Load the generated data into the app database
dotnet run --project apps/pipeline/src/Biergarten.Pipeline.TransformLoad
```

### 3. Start the API

```bash
dotnet run --project apps/api/src/Biergarten.Api/Biergarten.Api.csproj
```

## Next steps

- Review [Architecture](../../web/architecture/)
- Run backend and frontend checks from [Testing](../../web/testing/)
- Use [Docker Guide](../../web/docker/) for container troubleshooting
