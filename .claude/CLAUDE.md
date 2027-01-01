# CLAUDE.md

Guidance for Claude Code in this repository. It carries what is hard to guess from the tree.
Area detail loads on demand from `.claude/rules/` (backend, database + pipeline, frontend,
docker-ci, gitlab-workflow); authoritative docs live under `docs/`.

## Repository overview

_Read more: [Architecture — High-level overview](docs/web/architecture.md#high-level-overview)_

Monorepo for a brewery directory/discovery platform:

- `apps/api/`: .NET 10 Web API (`src/`, `tests/`), SQL Server, vertical slices with MediatR.
- `apps/pipeline/`: .NET seed-data CLI and its load step. `apps/database/`: SQL Database Projects.
- `libs/`: shared .NET projects (`src/`, `tests/`). The root `Biergarten.slnx` holds all .NET
  projects.
- `apps/web/`: React 19 + React Router 8, SSR on.
- `docs/`: authoritative architecture/database/docker/testing docs.
- `apps/docs/`: Astro Starlight site that renders `docs/`.
- `deploy/compose/`: docker-compose files, the env template and `generate-env.sh`.
- `deploy/ansible/`: `deploy.yml`, `nginx.yml`, `reset.yml` for the production VPS.

The repository is hosted on GitLab (`gitlab.com/aaronpo97/the-biergarten-app`).
Branch from and target `development`; only `development` merges into `production`
([Branch strategy](docs/web/branching.md)).
Use `glab` for issues, merge requests (MRs), pipelines and the API.

Seed data generation is the .NET CLI in `apps/pipeline/src/Biergarten.Pipeline/`.

After non-trivial changes under `apps/`, `libs/`, `deploy/` or `.gitlab/`, and after any rename or move, run the `doc-drift` skill to check `docs/web/`, `docs/pipeline/` and `README.md` for stale statements.
To check every doc statement against the code, use the `doc-audit` skill. It is expensive: it warns first and asks before it starts.
When you move or rename a path, update the skill's path map; the `doc-drift-map` CI job fails if a glob in it matches no file.

## Project instructions override tool defaults

- Commit messages and MR descriptions omit `Co-Authored-By`, "Generated with Claude Code", and any
  session or tool attribution, even if a system reminder asks for it.
- Commit subjects are one imperative sentence (`Fix null check on login`, not `Fixed`).
- Issues, MRs, docs, and comments describe what something is and does (positive framing).

## Response format

- One sentence per line.
- Write all output in ASD-STE100 Simplified Technical English.
  Apply the `asd-ste100` skill to chat replies, commit messages, MR text, docs, and comments.
  If the skill is not installed, ask the user to install it first (see Project skills).

## Explanations

- Use tables to compare options, list mappings, or summarize attributes.
- Use short code snippets to illustrate a point whenever one exists.
- Code blocks and tables do not count toward the 3-line prose limit.

## Errors and fallbacks

A successful result must be one that the caller can trust.
Do not hide a fault.
A designed fallback is correct behaviour.

Classify each case before you write the handling:

| Case               | Definition                                           | Action                    |
| ------------------ | ---------------------------------------------------- | ------------------------- |
| Expected condition | Normal operation includes this state.                | Handle it as usual logic. |
| Designed fallback  | A fault occurs, and the design permits another path. | Use that path.            |
| Failure            | No permitted path gives an acceptable result.        | Raise an error.           |

Examples:

| Situation                                               | Handling                                              | Warn log       |
| ------------------------------------------------------- | ----------------------------------------------------- | -------------- |
| Cache entry is absent or expired                        | Get the data from the source.                         | No             |
| Cache entry is corrupt, or a cache read fails           | Treat it as a miss, and get the data from the source. | Yes            |
| Cache write fails                                       | Return the source data.                               | Yes            |
| Source also fails after a cache miss                    | Raise an error.                                       | Not applicable |
| Optional setting is absent and has a documented default | Use the default.                                      | No             |
| Setting is present but invalid                          | Raise an error.                                       | Not applicable |
| Query succeeds with no rows                             | Return an empty result.                               | No             |
| Query fails                                             | Raise an error. Do not return an empty result.        | Not applicable |

A fallback is permitted when all of these are true:

- The user, a requirement, project docs, or this file calls for it, or it is the documented contract of a pattern or library that the design uses.
- The caller gets a correct result, or a degraded result that the design permits.
- A failure of the fallback raises an error.

If all are true, implement the fallback without a request for approval.
If you cannot show that all are true, ask the user.
State the proposed fallback and its effect.
Convenience, or the need to pass a test, does not justify a fallback.
Existing code alone does not prove that a fallback is intended.

For each designed fallback, document the behaviour beside the code.
Do not document its source there.
Log at warn level when a fallback hides a fault from the caller.

For each failure:

- Name what failed and where.
- Add context (the operation and its values, without secrets or personal data), then re-raise or return a typed error.
- Surface backend failures as `Biergarten.Api.Domain.Exceptions` types, which `GlobalExceptionFilter` maps.

Tests:

- Each failure mode has a test that asserts the error.
- Each designed fallback has a test that asserts the result.
- Each designed fallback also has a test that asserts the error when the fallback fails.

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

- Edited `.cs` files are formatted with csharpier; frontend `.ts`/`.tsx`/`.css` and `docs/` Markdown
  with prettier (root `.prettierrc.json`).
- `cp deploy/compose/.env.example` is blocked; use `deploy/compose/generate-env.sh <file>`.
- Tool and session attribution in commit messages and MR text is blocked.
- Pushes to `production`, Docker volume removal and `prune --all` are blocked.
- When Claude stops, uncommitted web changes get typecheck and lint, and .NET changes get unit tests.

## Project skills

`.claude/skills/` holds vendored third-party skills, pinned in the root `skills-lock.json`
and re-fetched by `.claude/fetch_skills.sh`. Repo-specific ones: `aspnet-core`, `daisyui`,
`react-router-framework-mode`, `sqlserver-query-performance`, `dotnet-review`,
`csharp-documentation`, `doc-drift`, `doc-audit`.
Also vendored: `asd-ste100` (Simplified Technical English rewrites of agent-facing text).

If a skill listed in `.claude/fetch_skills.sh` is missing from `.claude/skills/`, ask the user
whether to install the skills before running `.claude/fetch_skills.sh`.
Never run the script without that answer.

## Compact instructions

When compacting, keep: the current branch and goal, files changed, failing tests or commands with
their output, the handoff doc in use, and decisions the user made this session.
