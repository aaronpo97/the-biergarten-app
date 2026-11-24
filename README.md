# The Biergarten App

The Biergarten App is a full-stack directory and discovery platform for
breweries. It provides:

- JWT-based user authentication, with email confirmation and refresh-token
  reissue
- A searchable database of brewery locations
- An offline data-generation pipeline that uses large language models (LLMs)
  via OpenAI or a local OpenAI-compatible endpoint, enriched with Wikipedia
  context, to synthesize realistic seed data

The repository is organized into:

- A .NET backend under `apps/`: the Web API (`apps/api/`), the seed-data
  pipeline (`apps/pipeline/`) and the SQL Database Projects (`apps/database/`),
  with shared .NET projects under `libs/` and one root `Biergarten.slnx`
- A server-rendered React website (React Router + Vite) under `apps/web/`

Specialized documentation (setup, architecture, docker, testing, diagrams, and
pipeline notes) lives under `docs-site/`.

## Documentation

Website + backend (active stack):

- [Getting Started](docs-site/src/content/docs/web/getting-started.md)
- [Architecture](docs-site/src/content/docs/web/architecture.md)
- [Database](docs-site/src/content/docs/web/database.md)
- [Docker Guide](docs-site/src/content/docs/web/docker.md)
- [Testing](docs-site/src/content/docs/web/testing.md)
- [Environment Variables](docs-site/src/content/docs/web/environment-variables.md)
- [Token Validation](docs-site/src/content/docs/web/token-validation.md)

Data generation pipeline (.NET CLI):

- [Pipeline Overview](docs-site/src/content/docs/pipeline/index.md)
- [Ethics & Known Issues](docs-site/src/content/docs/pipeline/ethics-and-known-issues.md)

## Current status

Active areas in the repository:

- .NET 10 backend (vertical-slice architecture with MediatR) + SQL Server
- React 19 website (React Router 8 + Vite)
- Shared Biergarten theme system + Storybook coverage
- Auth flows and account/email integration (local Mailpit in dev compose)
- Photo upload to S3-compatible object storage (local SeaweedFS in dev compose)
- .NET data generation pipeline (OpenAI or a local OpenAI-compatible endpoint)

Archived/reference areas:

- `archive/next-js-web-app/` contains an older Next.js frontend retained for
  reference
- `archive/tooling/pipeline/` contains the retired C++20 seed-data CLI,
  superseded by the .NET pipeline under `apps/pipeline/`

## Tech stack

- **Backend**: .NET 10, ASP.NET Core, SQL Server 2025, SQL Database Project
  (published with `sqlpackage`)
- **Frontend**: React 19, React Router 8, Vite 7, Tailwind CSS 4, DaisyUI 5,
  Leaflet/React Leaflet (brewery maps)
- **UI Documentation**: Storybook 10, Vitest browser mode, Playwright
- **Testing**: xUnit, Reqnroll (BDD), AwesomeAssertions, Moq
- **Infrastructure**: Docker, Docker Compose
- **Security**: Argon2id password hashing, JSON Web Tokens (JWT) for
  access/refresh/confirmation
- **Data Pipeline**: .NET 10 CLI, OpenAI/local OpenAI-compatible chat endpoints

## Requirements

- .NET SDK 10 or later
- Node.js 22 or later
- Docker Desktop, or an equivalent Docker Engine setup

See [Getting Started](docs-site/src/content/docs/web/getting-started.md) for the full
prerequisite list.

## Quick start

For full setup details, use [Getting Started](docs-site/src/content/docs/web/getting-started.md).
This section is the shortest path to a working dev environment.

### Full stack (Docker)

```bash
git clone https://github.com/aaronpo97/the-biergarten-app
cd the-biergarten-app

cd deploy/compose && ./generate-env.sh .env.dev && cd ../..
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up --build -d
```

`generate-env.sh` copies `.env.example` and replaces the secret-bearing values
with freshly randomized ones; a plain `cp` leaves placeholder secrets in
place. See [Environment Variables](docs-site/src/content/docs/web/environment-variables.md#generating-an-env-file)
for details.

Access:

- Website: http://localhost:3000
- API Swagger: http://localhost:8080/swagger
- Health Check: http://localhost:8080/health
- Mailpit UI (dev SMTP): http://localhost:8025
- SeaweedFS S3 API (dev object storage): http://localhost:8333

### Frontend (Node, outside Docker)

```bash
cd apps/web
npm install
API_BASE_URL=http://localhost:8080 SESSION_SECRET=dev-secret-change-me npm run dev
```

Optional frontend tools:

```bash
cd apps/web
npm run storybook
npm run test:storybook
npm run test:storybook:playwright
```

## Repository structure

```text
Biergarten.slnx     All .NET projects; Directory.*.props and global.json beside it

apps/
  api/              src/: API.Core (host), Features.* (vertical slices)
                    tests/: Features.*.Tests, API.Specs
  pipeline/         src/: seed-data generator + transform-load; tests/
  database/         SQL Database Projects (Database.Schema.*)
  web/              React Router website + Storybook + Playwright/Vitest

libs/
  src/              Shared.*, Domain.*, Configuration, Database.Connection
  tests/            Shared.*.Tests

deploy/
  compose/          docker-compose files, env template, generate-env.sh
  ansible/          Production VPS playbooks

docs-site/
  src/content/docs/
    web/            Architecture, setup, docker, testing, diagrams
    pipeline/       Pipeline docs, ethics notes, diagrams

archive/
  next-js-web-app/  Older Next.js frontend (reference only)
  tooling/pipeline/ Retired C++20 seed-data CLI (reference only)
```

## Testing

Create a test environment file, then run the full test stack (backend and
frontend) with Docker:

```bash
cd deploy/compose && ./generate-env.sh .env.test && cd ../..
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api.specs unit.tests frontend.tests
```

`up --abort-on-container-exit` is deliberately not used: the one-shot schema-deploy
and pipeline jobs (`database.schema`, `database.schema.generation`,
`database.schema.application-staging`, `database.pipeline`,
`database.pipeline.transform-load`) and `frontend.tests` can exit before the
other test containers, which would end the run early. See
[Docker](docs-site/src/content/docs/web/docker.md) for the reasoning.

[`.github/workflows/tests.yml`](.github/workflows/tests.yml) runs the same
test Docker Compose configuration on every push and pull request to `main`,
but not these exact commands: it path-filters by diff, building and waiting on
only the `api.specs`/`unit.tests` or `frontend.tests` containers a given change
actually touches. See [Testing](docs-site/src/content/docs/web/testing.md) for
the full CI command list.

## Configuration

Common active variables:

- Backend/Docker: `DB_SERVER`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`,
  `ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET`, `CONFIRMATION_TOKEN_SECRET`,
  `WEBSITE_BASE_URL`
- Frontend runtime: `API_BASE_URL`, `SESSION_SECRET`, `NODE_ENV`

See [Environment Variables](docs-site/src/content/docs/web/environment-variables.md) for details.

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Run the checks in [Testing](docs-site/src/content/docs/web/testing.md) (backend tests,
   `npm run lint`, `npm run typecheck`)
5. Push to the branch (`git push origin feature/amazing-feature`)
6. Open a Pull Request

## Support

Report bugs and request features via
[GitHub Issues](https://github.com/aaronpo97/the-biergarten-app/issues).

## License

GPL-3.0. See [LICENSE.md](LICENSE.md).
