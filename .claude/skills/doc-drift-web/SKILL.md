---
name: doc-drift-web
description:
  Checks whether recent changes under apps/, libs/ or deploy/ have made apps/docs/src/content/docs/web/
  stale. Use when the user asks to check for doc drift on the web app, before committing
  changes to apps/, libs/ or apps/web, or when asked "does this need a doc update" for
  web/API/frontend work.
---

# Doc Drift Check — Web

Given a diff scoped to `apps/`, `libs/` and `deploy/` (uncommitted changes, a range of commits, or a specific PR),
determine whether it invalidates any factual claim in `apps/docs/src/content/docs/web/`.

## Steps

1. Run `git diff -- apps/ libs/ deploy/` (or `git diff <base>...<head> -- apps/ libs/ deploy/` if a range is given) to
   see what changed.
2. Based on which files changed, identify the relevant doc(s):
   - `apps/api/src/Biergarten.Api/**`, `apps/api/src/Features.*/**` (general) →
     `apps/docs/src/content/docs/web/architecture.md`
   - `apps/api/src/Biergarten.Api.Features/Users/**/Authentication/**`, identity/token code
     (`ITokenService`, `RefreshToken*`, `ConfirmEmail*`, login/registration handlers) →
     `apps/docs/src/content/docs/web/token-validation.md`,
     `apps/docs/src/content/docs/web/diagrams/auth/*.mmd` (pick the matching flow: login,
     registration, refresh-token, confirm-user, delete-account,
     update-email/password/profile/username, resend-confirmation, error-handling)
   - `apps/database/**`, `libs/src/Biergarten.Api.Domain.Entities/**` →
     `apps/docs/src/content/docs/web/database.md`,
     `apps/docs/src/content/docs/web/diagrams/database-schema/*.mmd` (pick the matching
     schema: beer, brewery, identity, location, media)
   - Host wiring / DI registration (`apps/api/src/Biergarten.Api/**Program.cs`, `apps/pipeline/src/**Program.cs`) →
     `apps/docs/src/content/docs/web/diagrams/vertical-slice/host-wiring.mmd`
   - New project references between `Features.*`/`Shared.*`/`Domain.*` projects (new
     `.csproj` `<ProjectReference>`) →
     `apps/docs/src/content/docs/web/diagrams/vertical-slice/project-references.mmd`
   - `apps/**/Dockerfile`, `.dockerignore`, `apps/web/Dockerfile*`, compose/deploy config →
     `apps/docs/src/content/docs/web/docker.md`,
     `apps/docs/src/content/docs/web/diagrams/deployment/*.mmd` (dev, test, minimal,
     db-only, prod), `apps/docs/src/content/docs/web/diagrams/deployment.md`
   - `deploy/compose/.env.example`, `deploy/compose/.env.test`, appsettings →
     `apps/docs/src/content/docs/web/environment-variables.md`
   - `apps/api/tests/Biergarten.Api.Specs/**`, test infra/fixtures →
     `apps/docs/src/content/docs/web/testing.md`
   - New backend project setup, dev tooling →
     `apps/docs/src/content/docs/web/getting-started.md`
   - `apps/web/**` → `apps/docs/src/content/docs/web/architecture.md` (Frontend
     architecture section)
   - A new file added under `apps/docs/src/content/docs/web/**` → also check
     `apps/docs/src/content/docs/index.mdx` and `apps/docs/astro.config.mjs` sidebar are
     updated to reference it
3. Read the relevant doc section(s) and check each specific factual claim (tables,
   "currently X", "not yet implemented", roadmap checkboxes) against the diff. For
   diagrams, this means reading the `.mmd` source (not just the wrapping `.md`) and
   checking nodes/edges/labels against the diff — a schema or flow change can invalidate a
   diagram without touching any prose.
4. Report only what's actually stale — do not rewrite unrelated prose, do not invent
   claims not grounded in the diff.
5. If nothing is affected, say so plainly and make no edits.
6. For confirmed drift, propose the exact edit (old text → new text, or the changed `.mmd`
   node/edge) rather than committing directly, unless explicitly told to apply it. Flag
   `.mmd` changes separately since they may need a re-render
   (`apps/docs/rendered-diagrams/web/**`) via `apps/docs/makefile`.
