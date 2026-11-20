# CLAUDE.md

Guidance for Claude Code (claude.ai/code) in this repository. This file carries what is hard to
guess from the tree; each section links the authoritative doc under `docs-site/src/content/docs/`
for the detail.

## Repository overview

_Read more:
[Architecture — High-level overview](docs-site/src/content/docs/web/architecture.md#high-level-overview)_

A full-stack brewery directory/discovery platform, organized as a monorepo:

| Path                       | Stack                       | Role                                                          |
| -------------------------- | --------------------------- | ------------------------------------------------------------- |
| `web/backend/`             | .NET 10 Web API, SQL Server | Vertical-slice architecture with MediatR                      |
| `web/frontend/`            | React 19 + React Router 8   | SSR enabled via `react-router.config.ts`                      |
| `docs-site/`               | Astro Starlight             | Authoritative architecture/database/docker/testing docs       |
| `archive/`                 | Next.js, C++20              | Retired frontend and seed-data CLI, reference only            |
| `ansible/`                 | Ansible                     | `deploy.yml`, `nginx.yml`, `reset.yml` for the production VPS |

Seed data generation now lives inside `web/backend/Database/Pipeline/` as a .NET CLI (see
[Database](#database)); the earlier C++20 pipeline is archived at `archive/tooling/pipeline/`.

After non-trivial changes under `web/`, check whether the docs went stale — the `doc-drift-web`
skill automates that check.

## Commands

### Backend (`web/backend/`)

_Read more: [Getting started — Backend](docs-site/src/content/docs/web/getting-started.md#backend)_

```bash
dotnet test --project Features/Features.Breweries.Tests/Features.Breweries.Tests.csproj  # one slice
for proj in Features/*.Tests Shared/*.Tests; do dotnet test --project "$proj"; done      # all units
dotnet test --project API/API.Specs/API.Specs.csproj  # integration; needs live seeded SQL + env
dotnet tool restore && dotnet csharpier format --config-path .csharpierrc.json .
```

- The solution is `Biergarten.API.slnx` (XML `.slnx`, not `.sln`).
- NuGet versions are centrally managed in `Directory.Packages.props`: add a `<PackageVersion>`
  there and reference it with a bare `<PackageReference Include="..." />`. Transitive pinning is
  deliberately off.
- `global.json` pins `dotnet test` to `Microsoft.Testing.Platform`, required for xUnit v3 on
  .NET 10. Use `--report-trx` / `--report-trx-filename` and
  `--coverage --coverage-output-format cobertura`; VSTest-style flags and `coverlet.collector` do
  not work here.
- C# style is csharpier, 4-space indent, 100 columns (`.csharpierrc.json`).

### Frontend (`web/frontend/`)

_Read more:
[Getting started — Frontend](docs-site/src/content/docs/web/getting-started.md#frontend)_

```bash
npm run dev              # needs API_BASE_URL and SESSION_SECRET
npm run typecheck        # react-router typegen first, then tsc
npm run lint             # lint:fix to apply; format:check / format for prettier
npm run test:storybook             # Vitest browser-mode story tests
npm run test:storybook:playwright  # Playwright against Storybook
```

### Docker (full stack, and the test run CI performs)

_Read more:
[Docker](docs-site/src/content/docs/web/docker.md#1-development-docker-composedevyaml) ·
[Testing — Running tests with Docker](docs-site/src/content/docs/web/testing.md#running-tests-with-docker-recommended)
· [Environment variables](docs-site/src/content/docs/web/environment-variables.md)_

```bash
cd web && ./generate-env.sh .env.dev && cd ..
docker compose --env-file web/.env.dev -f web/docker-compose.dev.yaml up --build -d

cd web && ./generate-env.sh .env.test && cd ..
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml up -d
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml wait api.specs unit.tests frontend.tests
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml down -v
```

- Always generate env files with `web/generate-env.sh`, never `cp web/.env.example` — the script
  substitutes freshly randomized secrets where the template has placeholders.
- Results land in `web/test-results/`, not `./test-results/`.
- `--abort-on-container-exit` is deliberately avoided: the one-shot `database.schema*`,
  `database.pipeline`, and `database.pipeline.transform-load` jobs exit mid-run and would end the
  run early.

### Pipeline (`web/backend/Database/Pipeline/`)

_Read more: [Pipeline — Quick start](docs-site/src/content/docs/pipeline/index.md#quick-start) ·
[Roadmap](docs-site/src/content/docs/pipeline/roadmap.md)_

```bash
dotnet run --project Database/Pipeline/Database.Pipeline.Generation -- --mocked  # deterministic; no model or network
dotnet test --project Database/Pipeline/Database.Pipeline.Generation.Tests/Database.Pipeline.Generation.Tests.csproj
```

A .NET 10 CLI, not the archived C++ pipeline (`archive/tooling/pipeline/`). No in-process model
inference: `--openai`/`--ollama` talk to a chat endpoint over HTTP, so there's no CMake/GPU
toolchain to build. Run from `Database/Pipeline/Database.Pipeline.Generation/` (or pass
`--prompt-dir` explicitly) so its curated JSON fixtures and `prompts/` resolve. Writes into the
pipeline's own `Generated`/`Reference`/`Metadata` schema (`Database.Schema.Generation`); loading
that into the app DB is a separate step (see [Database](#database)).

### CI

_Read more:
[Testing — Continuous integration](docs-site/src/content/docs/web/testing.md#continuous-integration)_

`tests.yml` path-filters by diff, so an individual test job may legitimately not run —
`tests-passed` is the job to use as the required status check. `format.yml` lints only the changed
files, per language.

## Backend architecture

_Read more:
[Architecture — Backend](docs-site/src/content/docs/web/architecture.md#backend-architecture) ·
[Vertical-slice diagrams](docs-site/src/content/docs/web/diagrams/vertical-slice.md) ·
[JWT token validation](docs-site/src/content/docs/web/token-validation.md)_

Vertical-slice: each capability is one project owning its MediatR commands/queries/handlers,
FluentValidation validators, Dapper repository, and DTOs end to end.

- `API.Core` is a thin host only — MediatR wiring, `AddApplicationPart` per slice, JWT auth,
  `GlobalExceptionFilter`, OpenAPI. Controllers and business logic belong in a slice.
- No slice references another, with exactly two exceptions: `Features.Users` →
  `Features.PhotoUpload` (avatar uploads) and `Features.Emails` → `Features.Users` (notification
  handlers). `Features.Emails` and `Features.PhotoUpload` have no `Controllers/` — other slices
  reach them via MediatR/DI.
- One folder per operation under `Commands/<Op>/` or `Queries/<Op>/`, holding the record, its
  `IRequestHandler`, and (for commands) a validator. Controllers bind straight to the Command/Query,
  except authenticated routes that need the caller's id injected from the JWT.
- Queries return a dedicated `Dto`, never a domain entity. `UserController.GetAuthenticated` is the
  sole exception.
- Repositories are raw Dapper/ADO.NET SQL, one per slice, on `DapperRepository`. Optimistic
  concurrency goes through `UPDATE ... WHERE ... AND RowVersion = @RowVersion`.
- Repositories throw `Domain.Exceptions` types directly and `API.Core/GlobalException.cs` maps type
  to status (`ConflictException` 409, `NotFoundException` 404, `SqlException` 503, and so on). A
  plain `ArgumentException` is unmapped and therefore surfaces as 500.
- `Shared.Application` holds the MediatR pipeline behaviors, including
  `UnhandledExceptionLoggingBehavior`, which redacts properties named `password`/`token`.
- `Features.Beers` is an empty scaffold: absent from `Biergarten.API.slnx`, referenced by nothing,
  `RootNamespace` still `Features.Breweries`.

## Database

_Read more: [Database](docs-site/src/content/docs/web/database.md) ·
[Schema diagrams](docs-site/src/content/docs/web/diagrams/database-schema.md)_

- SQL Server 2025, schema declared in the SQL Database Projects at
  `web/backend/Database/Schema/Database.Schema.Application/` (the app DB) and
  `web/backend/Database/Schema/Database.Schema.Generation/` (the pipeline's staging DB), one
  `.sql` file per table. Deployment publishes a `.dacpac` with `sqlpackage`, which diffs against
  the target — **there is no migration history**: edit the table file to the desired end state.
- Tables are schema-qualified in code (`Auth.UserAccount`), never `dbo`.
- Seed data comes from the pipeline (`Database/Pipeline/Database.Pipeline.Generation`) and is
  loaded into the app DB by the `Load.*` stored procedures
  (`Database/Schema/Database.Schema.ApplicationStaging/`), run by
  `Database/Pipeline/Database.Pipeline.TransformLoad`. Several tables are schema-only with no
  repository or seed path yet; the Database doc maps which.

## Frontend architecture

_Read more:
[Architecture — Frontend](docs-site/src/content/docs/web/architecture.md#frontend-architecture) ·
[Architecture — Theme system](docs-site/src/content/docs/web/architecture.md#theme-system)_

- Features under `app/features/` own their own `routes/`, `components/`, `hooks/`, schemas, and
  server-side loader helpers; shared UI sits in `app/components/ui/`. Routes are registered in
  `app/routes.ts` (config-based routing).
- Stories are **colocated** as `*.stories.tsx` beside the component they cover; the top-level
  `stories/` directory holds only `Configure.mdx`.
- Style with semantic DaisyUI tokens (`primary`, `success`, `surface`, `highlight`) over hard-coded
  colors, across four Biergarten themes (Lager, Stout, Cassis, Weizen).
- Defer client-only children such as Leaflet maps past hydration with
  `app/components/ClientOnly.tsx`.
- Handoff docs track, per page, which data is real versus filler and which backend work closes
  each gap. Read the relevant one before touching those routes and update it when a gap closes:
  `HOME_HANDOFF.md`, `BREWERY_HANDOFF.md`, `USER_PROFILE_HANDOFF.md`, and `BEER_HANDOFF.md`, each
  in its feature folder under `web/frontend/app/features/`.

## Testing conventions

_Read more: [Testing — Test structure](docs-site/src/content/docs/web/testing.md#test-structure)_

- One unit test project per slice (`Features.*.Tests`), mirroring the slice's `Commands/`/`Queries/`
  folders with one file per handler plus a `*ValidatorTests.cs` beside any handler whose
  command/query has a validator. Dependencies are mocked with Moq; no database required.
  `Features.Emails.Tests` differs — its notification handlers live under `Notifications/`.
- `API.Specs` holds Reqnroll (Gherkin) integration tests against a live seeded database, with email
  and file storage mocked via `TestApiFactory`.
- Assertions use AwesomeAssertions (a FluentAssertions fork).

## GitHub workflow

Work is tracked in `aaronpo97/the-biergarten-app` (private) and GitHub Project #3, with `Status`
(Backlog / Ready / In progress / In review / Done), `Priority` (P0–P2), and `Size` (XS–XL)
fields.
Milestones group issues by the slice of product they deliver, so several are open at once and an
`S`-number is a label rather than an order to work through. Labels beyond the GitHub defaults are
`segment:*` (product area), `area:*` (repo area), `priority:*`, and the workflow states `blocked`,
`needs refinement`, and `decision` (needs a product decision, not engineering work); `gh label list`
and `gh api repos/aaronpo97/the-biergarten-app/milestones` give current values.

- Issues follow a BDD template (`.github/ISSUE_TEMPLATE/feature_request.md`): a User Story,
  numbered Given-When-Then acceptance criteria, Subtasks, and Context, carrying `feature` + `BDD`.
- Fill in `.github/pull_request_template.md` properly, using `Fixes #N` to auto-close and the
  ` ```release-note ` block for user-facing changes; the `pull-request-descriptions` skill covers
  the house style.
- PRs are squash-merged into `main` with the PR number in the subject (e.g.
  `Add SQL Server query performance skill (#583)`).

## Project skills

`.claude/skills/` holds vendored third-party skills, pinned in `.claude/skills/skills-lock.json` and
re-fetched by `.claude/fetch_skills.sh` (which documents the `npx skills add` command behind each).
Repo-specific ones worth knowing: `aspnet-core`, `daisyui`, `react-router-framework-mode`,
`sqlserver-query-performance`, `dotnet-review`, `csharp-documentation`, and `doc-drift-web`.
`cpp-review` and `doc-drift-pipeline` are archived at `archive/cpp-review/` and
`archive/doc-drift-pipeline/` along with the C++20 pipeline they covered.
