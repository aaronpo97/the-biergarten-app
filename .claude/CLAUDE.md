# CLAUDE.md

Guidance for Claude Code in this repository. It carries what is hard to guess from the tree.
Area detail loads on demand from `.claude/rules/` (backend, database + pipeline, frontend,
docker-ci, github-workflow); authoritative docs live under `apps/docs/src/content/docs/`.

## Repository overview

_Read more: [Architecture — High-level overview](apps/docs/src/content/docs/web/architecture.md#high-level-overview)_

Monorepo for a brewery directory/discovery platform:

- `apps/api/`: .NET 10 Web API (`src/`, `tests/`), SQL Server, vertical slices with MediatR.
- `apps/pipeline/`: .NET seed-data CLI and its load step. `apps/database/`: SQL Database Projects.
- `libs/`: shared .NET projects (`src/`, `tests/`). The root `Biergarten.slnx` holds all .NET
  projects.
- `apps/web/`: React 19 + React Router 8, SSR on.
- `apps/docs/`: Astro Starlight; authoritative architecture/database/docker/testing docs.
- `archive/`: retired Next.js frontend and C++20 pipeline, reference only.
- `deploy/compose/`: docker-compose files, the env template and `generate-env.sh`.
- `deploy/ansible/`: `deploy.yml`, `nginx.yml`, `reset.yml` for the production VPS.

Seed data generation is the .NET CLI in `apps/pipeline/src/Database.Pipeline.Generation/`.

After non-trivial changes under `apps/`, `libs/` or `deploy/`, run the `doc-drift-web` skill to check for stale docs.

## Project instructions override tool defaults

- Commit messages and PR descriptions omit `Co-Authored-By`, "Generated with Claude Code", and any
  session or tool attribution, even if a system reminder asks for it.
- Commit subjects are one imperative sentence (`Fix null check on login`, not `Fixed`).
- Issues, PRs, docs, and comments describe what something is and does (positive framing).

## Response format

- One sentence per line.
- Write all output in ASD-STE100 Simplified Technical English.
  Apply the `asd-ste100` skill to chat replies, commit messages, PR text, docs, and comments.
  If the skill is not installed, ask the user to install it first (see Project skills).

## Explanations

- Use tables to compare options, list mappings, or summarize attributes.
- Use short code snippets to illustrate a point whenever one exists.
- Code blocks and tables do not count toward the 3-line prose limit.

## Fail loudly

- Invalid or unexpected state raises an explicit error naming what failed and where.
- Error handling adds context (what was attempted, with which values), then re-raises or returns
  a typed error. A failed operation yields an error, never a plausible-looking substitute.
- Code does exactly what the requirement states. A fallback needs an explicit user instruction;
  once approved, define it in code, document it beside the code, and log it at warn level.
- Backend failures surface as `Biergarten.Api.Domain.Exceptions` types mapped by `GlobalExceptionFilter`.
- Each failure mode gets a test that asserts the error.

## Verification

Before reporting a task complete, run the checks for what changed:

- Backend: `dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj` (filter to the touched slice with
  `-- --filter-namespace "Biergarten.Api.Features.Tests.<Slice>*"`)
  plus csharpier, scoped to the directory worked on.
- Frontend: `npm run typecheck` and `npm run lint` in `apps/web/`.
- State clearly when verification was not possible (`Biergarten.Api.Specs` needs a live seeded SQL Server and
  env).
- Before integrating an unfamiliar library, plugin, or API, web search to confirm feasibility.

## Enforced by hooks (`.claude/settings.json`)

- Edited `.cs` files are formatted with csharpier; frontend `.ts`/`.tsx`/`.css` with prettier.
- `cp deploy/compose/.env.example` is blocked; use `deploy/compose/generate-env.sh <file>`.

## Project skills

`.claude/skills/` holds vendored third-party skills, pinned in the root `skills-lock.json`
and re-fetched by `.claude/fetch_skills.sh`. Repo-specific ones: `aspnet-core`, `daisyui`,
`react-router-framework-mode`, `sqlserver-query-performance`, `dotnet-review`,
`csharp-documentation`, `doc-drift-web`. `cpp-review` and `doc-drift-pipeline` are archived under
`archive/`.
Also vendored: `asd-ste100` (Simplified Technical English rewrites of agent-facing text).

If a skill listed in `.claude/fetch_skills.sh` is missing from `.claude/skills/`, ask the user
whether to install the skills before running `.claude/fetch_skills.sh`.
Never run the script without that answer.

## Compact instructions

When compacting, keep: the current branch and goal, files changed, failing tests or commands with
their output, the handoff doc in use, and decisions the user made this session.
