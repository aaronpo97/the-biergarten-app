---
name: doc-drift
description: Checks whether changes to apps/, libs/, deploy/, CI or the root build files have made
    docs/web/, docs/pipeline/ or README.md stale, and checks changed doc statements against the
    code. Use when the user asks to check for doc drift, before committing changes to apps/,
    libs/, deploy/ or .gitlab/, after a rename or move, or when asked "does this need a doc
    update". For a full check of every doc statement, use the doc-audit skill.
---

# Doc Drift Check

Given a diff (uncommitted changes, a range of commits, or a merge request), find each statement
in `docs/web/`, `docs/pipeline/` or `README.md` that the diff makes wrong.
The check reads the code, not only the diff: a doc statement is correct only if the code agrees.
This skill checks only the docs that a diff can affect.
To check every statement in the docs, use the `doc-audit` skill.

## Steps

1. Get the changed files:

    ```bash
    git diff --name-status <base>...<head>   # or: git diff --name-status (uncommitted)
    ```

2. For each changed path, find the docs in the [path map](#path-map).
   A path can match several rows. Check every doc that a matching row names.
3. If the diff renames, moves or deletes something (a file, project, class, method, route,
   compose service, image, volume, env var, CLI flag, table or column), search the docs for the
   old name and check every hit, including hits inside code blocks and diagrams:

    ```bash
    grep -rn "<old name>" docs README.md
    ```

4. If the diff changes a doc in `docs/` or `README.md`, check each changed statement against the
   code, even when no code changed.
5. Read the relevant doc sections and check each factual claim (tables, lists, counts, paths,
   names, "currently X", "not yet implemented", roadmap checkboxes) against the code.
   For diagrams, read the `.mmd` source, not only the wrapping `.md`, and check each node, edge
   and label.
   In `docs/pipeline/roadmap.md` and `docs/pipeline/diagrams/planned/`, planned work is not an
   error. Check only statements about the current state, items that the code now implements,
   and cross-references.
6. Report only statements that are wrong. Do not rewrite unrelated prose.
7. If nothing is affected, say so and make no edits.
8. For each wrong statement, propose the exact edit (old text → new text, or the changed `.mmd`
   node or edge). Do not commit unless the user tells you to apply it.
   Flag `.mmd` changes separately: `apps/docs/makefile` re-renders the diagrams.

## Path map

Each backtick token in this table is a path glob from the repository root (`**` matches any
depth, `*` matches inside one folder). `.gitlab/ci/scripts/doc-drift-map-check.sh` fails CI if a
glob matches no tracked file, so update this table when you move or rename a path.
Put section names in plain text, not in backticks.

<!-- doc-drift-map:start -->

| Changed paths                                                                                                                                            | Docs to check                                                                                                                                                                               |
| -------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `apps/api/src/Biergarten.Api/**`                                                                                                                         | `docs/web/architecture.md` (Backend architecture), `docs/web/diagrams/vertical-slice.md`, `docs/web/diagrams/vertical-slice/host-wiring.mmd`                                                |
| `apps/api/src/Biergarten.Api.Features/**`                                                                                                                | `docs/web/architecture.md` (Layer responsibilities, Design patterns), `docs/web/diagrams/vertical-slice.md` (routes, slices, shared types)                                                  |
| `apps/api/src/Biergarten.Api.Features/Users/**`, `apps/api/src/Biergarten.Api/Authentication/**`, `libs/src/Biergarten.Security/**`                      | `docs/web/token-validation.md`, `docs/web/diagrams/auth/*.mmd`, `docs/web/architecture.md` (Security architecture)                                                                          |
| `apps/api/src/Biergarten.Api.Features/Emails/**`, `apps/api/src/Biergarten.Api.EmailTemplates/**`                                                        | `docs/web/token-validation.md`, `docs/web/diagrams/auth/registration.mmd`, `docs/web/diagrams/auth/resend-confirmation.mmd`, `docs/web/environment-variables.md` (SMTP)                     |
| `apps/api/src/Biergarten.Api.Features/PhotoUpload/**`, `libs/src/Biergarten.Storage/**`                                                                  | `docs/web/architecture.md`, `docs/web/environment-variables.md` (SeaweedFS)                                                                                                                 |
| `apps/api/src/Biergarten.Api.Domain/**`                                                                                                                  | `docs/web/architecture.md` (domain entities), `docs/web/database.md`                                                                                                                        |
| `apps/api/src/Biergarten.Api.Features/*/Repository/**`, `libs/src/Biergarten.Data/**`                                                                    | `docs/web/database.md` (Writes), `docs/web/write-design.md`                                                                                                                                 |
| `apps/database/Biergarten.Database.Application/**`                                                                                                       | `docs/web/database.md`, `docs/web/write-design.md`, `docs/web/diagrams/database-schema.md`, `docs/web/diagrams/database-schema/*.mmd`                                                       |
| `apps/database/Biergarten.Database.ApplicationStaging/**`                                                                                                | `docs/web/database.md` (Data seeding), `docs/pipeline/index.md`                                                                                                                             |
| `apps/database/Biergarten.Database.Pipeline/**`                                                                                                          | `docs/pipeline/index.md`, `docs/pipeline/seed-backup.md`, `docs/pipeline/ethics-and-known-issues.md`                                                                                        |
| `apps/pipeline/src/Biergarten.Pipeline/**`                                                                                                               | `docs/pipeline/index.md`, `docs/pipeline/roadmap.md`, `docs/pipeline/ethics-and-known-issues.md`, `docs/pipeline/diagrams/current/*.mmd`, `docs/pipeline/diagrams/planned/*.mmd`            |
| `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts/**`, `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/**` | `docs/pipeline/ethics-and-known-issues.md` (prompt change log, counts)                                                                                                                      |
| `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/**`                                                                                                 | `docs/pipeline/index.md`, `docs/pipeline/seed-backup.md`, `docs/web/database.md` (Data seeding), `docs/web/getting-started.md` (Manual backend setup)                                       |
| `apps/pipeline/seed/**`, `apps/pipeline/scripts/**`                                                                                                      | `docs/pipeline/seed-backup.md`, `docs/pipeline/ethics-and-known-issues.md`                                                                                                                  |
| `apps/api/tests/**`, `apps/pipeline/tests/**`, `libs/tests/**`                                                                                           | `docs/web/testing.md`                                                                                                                                                                       |
| `apps/web/**`                                                                                                                                            | `docs/web/architecture.md` (Frontend architecture), `docs/web/getting-started.md`, `docs/web/environment-variables.md` (frontend variables)                                                 |
| `apps/web/.storybook/**`, `apps/web/tests/**`, `apps/web/*.config.ts`                                                                                    | `docs/web/testing.md`                                                                                                                                                                       |
| `libs/src/Biergarten.Configuration/**`, `apps/api/src/Biergarten.Api/appsettings*.json`, `deploy/compose/.env.example`, `deploy/compose/generate-env.sh` | `docs/web/environment-variables.md`, `docs/web/getting-started.md`, `README.md` (Configuration)                                                                                             |
| `deploy/compose/docker-compose*.yaml`, `**/Dockerfile*`, `.dockerignore`                                                                                 | `docs/web/docker.md`, `docs/web/diagrams/deployment.md`, `docs/web/diagrams/deployment/*.mmd`, `docs/web/getting-started.md`, `docs/web/testing.md`, `README.md` (Quick start, Testing)     |
| `deploy/ansible/**`                                                                                                                                      | `docs/web/ansible.md`, `docs/web/docker.md` (production), `docs/web/diagrams/deployment/prod-topology.mmd`                                                                                  |
| `.gitlab-ci.yml`, `.gitlab/ci/**`                                                                                                                        | `docs/web/testing.md` (Continuous integration), `docs/web/branching.md`, `docs/web/ansible.md` (Deploy from GitLab CI)                                                                      |
| `.gitlab/merge_request_templates/**`, `.gitlab/issue_templates/**`                                                                                       | `docs/web/branching.md`                                                                                                                                                                     |
| `Biergarten.slnx`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `**/*.csproj`, `**/*.sqlproj`                                     | `README.md` (Tech stack, Repository structure), `docs/web/getting-started.md`, `docs/web/architecture.md`, `docs/web/testing.md`, `docs/web/diagrams/vertical-slice/project-references.mmd` |
| `apps/docs/**`, `docs/**`                                                                                                                                | `docs/index.mdx`, `apps/docs/astro.config.mjs` (sidebar)                                                                                                                                    |

<!-- doc-drift-map:end -->

If a new or removed folder changes the layout of `apps/` or `libs/`, also check the Repository
structure section of `README.md`.
