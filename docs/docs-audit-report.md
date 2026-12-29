---
title: Documentation audit
description: 'Verdicts for the statements in README.md and docs/ at commit 9894553d.'
lastUpdated: 2026-12-28
draft: true
tags:
  - documentation
  - audit
---

Scope: `README.md` and all Markdown, MDX and Mermaid files in `docs/` (62 files, 10,230 lines).
Commit: `9894553d`. Date: 2026-12-28. The audit changed no repository file.

## Totals

| Verdict      | Rows |
| ------------ | ---- |
| INCORRECT    | 33   |
| STALE        | 8    |
| PARTIAL      | 146  |
| UNVERIFIABLE | 57   |

The audit checked about 1,511 statements. Many verified rows group related statements.
The orchestrator checked the INCORRECT and STALE rows against the code. PARTIAL rows are as the subagents reported them.

## Possible product defects (found by reading the code, not run)

1. Confirmation emails link to `/users/confirm`. The web confirm page is `/confirm` (`EmailDispatcher.cs:35,56`, `routes.ts`).
2. Both email templates say that the link expires in 24 hours. The token lasts 30 minutes (`ITokenService.cs:44`).
3. `GET /api/city/{id}` has the constraint `{id:guid}` on an `int` ID (`CityController.cs:17`).
4. A cancelled pipeline run can leave its generation batch `Running` (`PipelineOrchestrator.cs:165-175`).
5. `biergarten_env` in Ansible has no `FEATURED_BREWERY_*` variables, so production uses the Compose defaults.

## Most serious documentation problems

1. `docker.md`: the old-volume copy steps do not say that the next dev or db `up` drops the databases (`CLEAR_DATABASE=true`).
2. `environment-variables.md`: the copied env template and the example `.env.dev` can give a stack that does not work.
3. `getting-started.md`: the manual export block has no SMTP variables.
4. `pipeline/index.md`: the quick-start commands do not work as written.
5. `testing.md`: the Compose command does not run `Biergarten.Pipeline.Tests`.

# Documentation audit: overview and environment variables

Commit `9894553d`, audit date 2026-12-28.

### README.md

Summary: about 41 statements checked; 0 incorrect, 0 stale, 2 partial, 1 unverifiable.

#### Issues

| #   | Location          | Statement (short quote)                                           | Verdict      | Evidence and fix                                                                                                                                             |
| --- | ----------------- | ----------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | README.md:66      | ".NET SDK 10 or later"                                            | PARTIAL      | `global.json` sets the SDK floor to 10.0.101 with `latestMajor` roll-forward, so 10.0.100 is too old. [1] Minor. Correct text: ".NET SDK 10.0.101 or later". |
| 2   | README.md:67      | "Node.js 22 or later"                                             | PARTIAL      | `react-router` 8.5.5 declares `node >=22.22.0`, so Node 22.0 to 22.21 does not satisfy it. [2] Correct text: "Node.js 22.22 or later".                       |
| 3   | README.md:182-183 | "only people with access to the GitLab repository can contribute" | UNVERIFIABLE | Depends on GitLab project permissions.                                                                                                                       |

#### Verified statements

| Location          | Statement (short quote)                                                                                                                                 |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| README.md:3-7     | brewery directory and discovery platform; JWT authentication, email confirmation, refresh-token reissue                                                 |
| README.md:8       | searchable database of brewery locations (nearby radius search)                                                                                         |
| README.md:9-12    | offline pipeline, OpenAI or local OpenAI-compatible endpoint, Wikipedia context                                                                         |
| README.md:15-18   | .NET backend under apps/, libs/, one root Biergarten.slnx; server-rendered React website                                                                |
| README.md:20-38   | documentation under docs/; nine links resolve                                                                                                           |
| README.md:44-49   | current status: .NET 10 + MediatR + SQL Server; React 19 / React Router 8; themes and Storybook; auth and Mailpit; photo upload and SeaweedFS; pipeline |
| README.md:53-54   | .NET 10, ASP.NET Core, SQL Server 2025, SQL Database Project published with sqlpackage                                                                  |
| README.md:55-58   | frontend, UI documentation and testing stack versions                                                                                                   |
| README.md:59-62   | Docker Compose, Argon2id, JWT types, .NET 10 pipeline CLI                                                                                               |
| README.md:68-76   | Docker requirement; Getting Started links                                                                                                               |
| README.md:81-91   | clone URL, generate-env.sh, dev compose command, secret randomization, anchor                                                                           |
| README.md:95-99   | five service URLs and ports                                                                                                                             |
| README.md:103-115 | npm install, npm run dev, Storybook and test scripts                                                                                                    |
| README.md:120-142 | repository structure: all paths and project names                                                                                                       |
| README.md:149-160 | test env generation, up -d, wait command, one-shot jobs, Docker doc link                                                                                |
| README.md:162-167 | tests.yml uses the test compose file on development pushes and MRs, path-filtered in MRs                                                                |
| README.md:173-178 | backend and frontend variable names; link                                                                                                               |
| README.md:186-195 | branch, commit, checks, push, MR into development; only development merges into production                                                              |
| README.md:199-204 | GitLab Issues URL; GPL-3.0 and LICENSE.md                                                                                                               |

### docs/index.mdx

Summary: about 9 statements checked; 0 incorrect, 0 stale, 0 partial, 2 unverifiable.

#### Issues

| #   | Location             | Statement (short quote)                                                               | Verdict      | Evidence and fix                               |
| --- | -------------------- | ------------------------------------------------------------------------------------- | ------------ | ---------------------------------------------- |
| 1   | docs/index.mdx:20-22 | "drafted and maintained with AI assistance (Claude, Sonnet or Opus, via Claude Code)" | UNVERIFIABLE | Depends on authoring practice.                 |
| 2   | docs/index.mdx:23-24 | "AI-authored changes are reviewed by a maintainer before merging"                     | UNVERIFIABLE | Depends on review process and GitLab settings. |

#### Verified statements

| Location             | Statement (short quote)                                                                   |
| -------------------- | ----------------------------------------------------------------------------------------- |
| docs/index.mdx:10-16 | documentation for the app; three section links and descriptions                           |
| docs/index.mdx:22    | Mermaid sources under diagrams/                                                           |
| docs/index.mdx:26-30 | doc-drift diffs code changes against docs; doc-audit checks each statement with citations |
| docs/index.mdx:30-32 | doc-drift-map CI job fails an MR when a path map entry matches no file                    |
| docs/index.mdx:34-37 | pipeline generates brewery and user seed data; ethics link                                |

### docs/web/getting-started.md

Summary: about 32 statements checked; 0 incorrect, 0 stale, 4 partial, 0 unverifiable.

#### Issues

| #   | Location                            | Statement (short quote)                           | Verdict | Evidence and fix                                                                                                                                                                                                                                                                       |
| --- | ----------------------------------- | ------------------------------------------------- | ------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/getting-started.md:17      | ".NET SDK 10+"                                    | PARTIAL | The floor is 10.0.101. [1] Minor. Correct text: ".NET SDK 10.0.101+".                                                                                                                                                                                                                  |
| 2   | docs/web/getting-started.md:18      | "Node.js 22+"                                     | PARTIAL | `react-router` 8.5.5 requires `node >=22.22.0`. [2] Correct text: "Node.js 22.22+".                                                                                                                                                                                                    |
| 3   | docs/web/getting-started.md:148-167 | "Set environment variables" (manual export block) | PARTIAL | The block omits `SMTP_HOST`, `SMTP_PORT` and `SMTP_FROM_EMAIL`, which have no default. [3] The manual path has no env file that supplies them, so email sending fails. Add `SMTP_HOST=localhost`, `SMTP_PORT=1025`, `SMTP_FROM_EMAIL=noreply@thebiergarten.app`, `SMTP_USE_SSL=false`. |
| 4   | docs/web/getting-started.md:154,179 | "compose SQL Server: localhost,1434"              | PARTIAL | The port is correct. [4] But `PIPELINE_DB_CONNECTION_STRING` hard-codes `localhost,1433` and a literal password, so a reader who sets `DB_SERVER` to port 1434 still publishes and generates against 1433. [5] Use `Server=$DB_SERVER` and `Password=$DB_PASSWORD`.                    |

#### Verified statements

| Location                             | Statement (short quote)                                                                   |
| ------------------------------------ | ----------------------------------------------------------------------------------------- |
| docs/web/getting-started.md:11-13,19 | backend in apps/ and libs/, one Biergarten.slnx, frontend apps/web; Docker requirement    |
| docs/web/getting-started.md:26-44    | clone, generate-env.sh .env.dev, plain copy keeps placeholders, script and template roles |
| docs/web/getting-started.md:48-71    | dev env values; SMTP no-default note; four SeaweedFS values required                      |
| docs/web/getting-started.md:74-86    | links and anchor; dev compose command; started services                                   |
| docs/web/getting-started.md:90-96    | five service URLs                                                                         |
| docs/web/getting-started.md:101-113  | npm run dev command; web on 3000, Vite on 5173; variable meanings                         |
| docs/web/getting-started.md:119-122  | Storybook on port 6006                                                                    |
| docs/web/getting-started.md:130-143  | compose logs/down commands; frontend scripts                                              |
| docs/web/getting-started.md:150-151  | API accepts DB_CONNECTION_STRING or DB_* parts; loader reads only the parts               |
| docs/web/getting-started.md:172-174  | three SQL Database Projects and their databases                                           |
| docs/web/getting-started.md:177-197  | sqlpackage install, project and dacpac paths, publish arguments, PipelineDbName           |
| docs/web/getting-started.md:199-210  | pipeline --mocked --truncate --connection-string; loader and API run commands             |
| docs/web/getting-started.md:215-217  | next-step links                                                                           |

### docs/web/environment-variables.md

Summary: about 58 statements checked; 2 incorrect, 0 stale, 9 partial, 3 unverifiable.

#### Issues

| #   | Location                                  | Statement (short quote)                                              | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                          |
| --- | ----------------------------------------- | -------------------------------------------------------------------- | ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/environment-variables.md:380-382 | "Uppercase, lowercase, digits, and special characters"               | INCORRECT    | `generate-env.sh`, the recommended path, builds the password from hex plus `!`, with no uppercase letter. [6] SQL Server policy requires three of the four categories (external fact). Correct text: "at least three of: uppercase, lowercase, digits, symbols".                          |
| 2   | docs/web/environment-variables.md:431     | `WEBSITE_BASE_URL` row: Docker column blank                          | INCORRECT    | The compose files pass it to containers. [7] [8] [9] Tick the Docker column.                                                                                                                                                                                                              |
| 3   | docs/web/environment-variables.md:404-407 | a plain copy "works too, but leaves the placeholder secrets"         | PARTIAL      | The `ACCESS_TOKEN_SECRET` placeholder is 26 bytes. [10] The app signs with HS256 [11] and `Microsoft.IdentityModel` rejects HS256 keys under 256 bits (IDX10720, library behaviour, not run here), so token issue fails until the value is edited. Say the placeholders must be replaced. |
| 4   | docs/web/environment-variables.md:486-487 | "No minimum length is enforced on the token secrets in code"         | PARTIAL      | The app code has no check, but its signing path [12] uses `Microsoft.IdentityModel`, which requires at least 32 bytes for HS256 (library behaviour, not run here). Say the library enforces 32 bytes.                                                                                     |
| 5   | docs/web/environment-variables.md:500-541 | example `.env.dev`                                                   | PARTIAL      | It omits `PIPELINE_DB_NAME`, which the dev stack needs for `schema-application-staging`, `schema-pipeline`, `pipeline` and the loader. [13] [14] [15] [16] Add `PIPELINE_DB_NAME=BiergartenPipeline`.                                                                                     |
| 6   | docs/web/environment-variables.md:12      | "covers the environment variables used by the Biergarten stack"      | PARTIAL      | Missing: `PIPELINE_BAK_RESTORE_PATH` and `PIPELINE_DATA_DIRECTORY` [17], `SQLSERVER_HOST_PORT` [18], `OPENAI_API_KEY` [19], `IMAGE_TAG` [20]. Add them or link to the doc that covers each.                                                                                               |
| 7   | docs/web/environment-variables.md:26-27   | "keys named as constants in ... ConfigurationKeys.cs"                | PARTIAL      | `DATAPROTECTION_KEYS_PATH` is a string literal with no constant. [21] Say "most keys", or add the constant.                                                                                                                                                                               |
| 8   | docs/web/environment-variables.md:35-37   | `web` service wired into ".env.dev / .env.test / .env.prod"          | PARTIAL      | The test compose file has no `web` service; it has `web-tests`, with no `env_file`. [22] Remove `.env.test`.                                                                                                                                                                              |
| 9   | docs/web/environment-variables.md:49-55   | listed secrets replaced; "Non-secret values are left untouched"      | PARTIAL      | The script also rewrites the commented `# DB_CONNECTION_STRING=` line with the generated password. [23] Add that line to the list.                                                                                                                                                        |
| 10  | docs/web/environment-variables.md:300     | "built server (`build/server/index.js`) binds to"                    | PARTIAL      | `server.js` reads `PORT` and listens; it imports `build/server/index.js` as the request handler. [24] Correct text: "the Express server (`server.js`)".                                                                                                                                   |
| 11  | docs/web/environment-variables.md:443     | "keys stay in memory when unset"                                     | PARTIAL      | When unset, the app configures nothing, so the ASP.NET Core default key storage applies. [25] The default can persist to the user profile (framework behaviour). Correct text: "the framework default key storage applies".                                                               |
| 12  | docs/web/environment-variables.md:151     | "PowerShell 7+ compatible"                                           | UNVERIFIABLE | External runtime fact. `RandomNumberGenerator.GetBytes(int)` arrived in .NET 6, so PowerShell 7.0 and 7.1 probably lack it. Consider "7.2+".                                                                                                                                              |
| 13  | docs/web/environment-variables.md:272-275 | env provider "reads the process environment once at startup"         | UNVERIFIABLE | Framework behaviour. The `IOptionsMonitor` binding is confirmed.                                                                                                                                                                                                                          |
| 14  | docs/web/environment-variables.md:343-345 | `ForcePathStyle`, "which SeaweedFS requires and AWS S3 also accepts" | UNVERIFIABLE | The code always sets it [26]; the server requirements are external.                                                                                                                                                                                                                       |

#### Verified statements

| Location                                  | Statement (short quote)                                                                   |
| ----------------------------------------- | ----------------------------------------------------------------------------------------- |
| docs/web/environment-variables.md:16-30   | three areas; GetKeyOrThrow helpers throw InvalidOperationException                        |
| docs/web/environment-variables.md:34-46   | web reads server environment or shell; env files via env_file                             |
| docs/web/environment-variables.md:48-68   | script path, secret list, openssl, 600 permissions, arguments, defaults, overwrite prompt |
| docs/web/environment-variables.md:76-97   | DB variables, TrustServerCertificate default, priority, DefaultSqlConnectionFactory       |
| docs/web/environment-variables.md:101-134 | token secrets, lifetimes, WEBSITE_BASE_URL, openssl rand -base64 32                       |
| docs/web/environment-variables.md:138-171 | generation commands, lifetimes and their class, HS256, JsonWebTokenHandler                |
| docs/web/environment-variables.md:175-189 | featured brewery variables, defaults, fallback, retries, validation ranges                |
| docs/web/environment-variables.md:193-219 | CLEAR_DATABASE; PIPELINE_DB_NAME consumers and links                                      |
| docs/web/environment-variables.md:223-252 | ASPNETCORE variables, launchSettings 5069, slow request logging and override              |
| docs/web/environment-variables.md:258-297 | web variables, Docker values, API_BASE_URL users, SESSION_SECRET, NODE_ENV, PORT default  |
| docs/web/environment-variables.md:303-333 | SMTP variables and behaviour; DataProtection volume and Dockerfile ownership              |
| docs/web/environment-variables.md:337-352 | SeaweedFS variables, construction failure, public URL, AvatarUrl                          |
| docs/web/environment-variables.md:358-378 | ACCEPT_EULA, MSSQL_PID, DB_PASSWORD mapping                                               |
| docs/web/environment-variables.md:388-416 | env file list, gitignore status, setup command, compose mapping                           |
| docs/web/environment-variables.md:420-476 | remaining variable table rows and footnotes                                               |
| docs/web/environment-variables.md:480-496 | startup versus lazy validation; frontend defaults                                         |
| docs/web/environment-variables.md:543-553 | values not read from the file; frontend local example                                     |

### docs/web/architecture.md

Summary: 165 statements checked; 4 incorrect, 1 stale, 10 partial, 0 unverifiable.

#### Issues

| #   | Location                         | Statement (short quote)                                                                               | Verdict   | Evidence and fix                                                                                                                                                                                                                                                                                  |
| --- | -------------------------------- | ----------------------------------------------------------------------------------------------------- | --------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/architecture.md:30      | "under [`diagrams/auth/`](diagrams/auth/)"                                                            | PARTIAL   | The folder exists, but the site has no page at that relative URL. From `/web/architecture/` the link resolves to `/web/architecture/diagrams/auth/`, and the auth folder has only per-flow pages. [27] [28] Fix: remove the link and keep the path as code text, or link the per-flow pages only. |
| 2   | docs/web/architecture.md:53      | "Each feature folder owns its own MediatR commands/queries/handlers, validators, and repository"      | PARTIAL   | `Emails` has no commands, queries, validators or repository (notification handlers and services only). `Locations` has no validators. [29] [30] Fix: "Each feature folder owns the handlers, validators and repository that it needs."                                                            |
| 3   | docs/web/architecture.md:149     | "bodies bind to Command types"                                                                        | PARTIAL   | Only register and login bind a Command. The other bodies bind `*Request` records, and the action builds the Command. [31] [32] [33] Fix: "bodies bind to a Command, or to a Request record when the action adds the caller ID or a route value".                                                  |
| 4   | docs/web/architecture.md:150     | "(for commands) a FluentValidation validator"                                                         | PARTIAL   | Many command folders have no validator, for example `DeleteBrewery`, `FeatureBrewery`, `ConfirmUser` and the three `Locations` creates. [34] [35] Fix: "and a FluentValidation validator where the operation needs one" (queries can have one too).                                               |
| 5   | docs/web/architecture.md:194     | "duplicating it four times would be worse than sharing it"                                            | PARTIAL   | The project has six slices. [36] Fix: "duplicating it in each slice".                                                                                                                                                                                                                             |
| 6   | docs/web/architecture.md:224     | Infrastructure dependencies: "Domain entities"                                                        | INCORRECT | `Biergarten.Data`, `Storage`, `Security` and `Configuration` have no reference to `Biergarten.Api.Domain`. The only project reference they use is to `Biergarten.Configuration`. [37] [38] [39] Fix: "`Biergarten.Configuration`".                                                                |
| 7   | docs/web/architecture.md:225     | "External libraries (ADO.NET, JWT, Argon2, MailKit, AWSSDK.S3, and so on)"                            | PARTIAL   | JWT and MailKit packages belong to `Biergarten.Api.Features`, not to an infrastructure project. [40] [41] Fix: "Dapper, Microsoft.Data.SqlClient, Konscious Argon2, AWSSDK.S3".                                                                                                                   |
| 8   | docs/web/architecture.md:244     | "`UserAvatar`: The join between a user account and its active avatar photo"                           | INCORRECT | `UserAvatar` joins a user profile (`UserProfileId`) to a photo. [42] [43] Fix: "between a user profile and its active avatar photo".                                                                                                                                                              |
| 9   | docs/web/architecture.md:314-321 | Repository list per slice                                                                             | PARTIAL   | The list omits `Beers` and `Locations`, `IUserFollowRepository`, `IRefreshTokenRepository` and `IBreweryRatingRepository`. [44] [45] [46] [47] Fix: add them, or mark the list as examples.                                                                                                       |
| 10  | docs/web/architecture.md:369-371 | "Referential checks ... explicit `SELECT 1` ... run inside the same transaction as the write"         | PARTIAL   | Creates insert first and translate error 547; the `SELECT 1` checks run in the CATCH block after ROLLBACK. Some writes do check inside the transaction. [48] [49] Fix: "Creates rely on foreign keys and find the missing row after error 547; other writes check inside the batch."              |
| 11  | docs/web/architecture.md:372-373 | "Optimistic concurrency uses each table's `RowVersion` (`ROWVERSION`) column"                         | STALE     | The geography tables and `BeerStyle` have no `RowVersion` since a4d07d6e. `docs/web/database.md` says this. [50] [51] Fix: "uses the `RowVersion` column of the tables that have one".                                                                                                            |
| 12  | docs/web/architecture.md:425     | "(via brewery comments) links back to commenter profiles"                                             | INCORRECT | The brewery page shows filler comments with no `userAccountId`, so no commenter name is a link. [52] [53] [54] Fix: remove the clause, or "comments can link to profiles when they get real account IDs".                                                                                         |
| 13  | docs/web/architecture.md:582-583 | "`BeerStyle` and `BeerPost` are read and written by the `Biergarten.Api.Features.Beers` repositories" | INCORRECT | The API only reads `BeerStyle`; no API SQL writes it. `Load.LoadBeerStyles` inserts it. [55] [56] Fix: "`BeerPost` is read and written, and `BeerStyle` is read".                                                                                                                                 |
| 14  | docs/web/architecture.md:200     | `Common/` (root) contents: `ResponseBody` and `ClaimsPrincipalExtensions` (line 200)                  | PARTIAL   | The root also holds `SqlWriteErrors`, which maps batch `THROW` numbers to domain exceptions. [57] Fix: add `SqlWriteErrors`.                                                                                                                                                                      |
| 15  | docs/web/architecture.md:92-95   | Mermaid "Infrastructure Layer": only `Biergarten.Data`                                                | PARTIAL   | The Features project also references `Biergarten.Storage`, `Biergarten.Security`, `Biergarten.Configuration` and `Biergarten.Api.EmailTemplates`; lines 215-220 list the first three as infrastructure. [58] Fix: add the nodes.                                                                  |

#### Verified statements

| Location          | Statement (short quote)                                                                                                                                     |
| ----------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 11-17             | .NET 10, SQL Server, MediatR slices; React 19 + React Router 8 in `apps/web`; SSR                                                                           |
| 23-43 (except 30) | Diagram folder links; ten auth flow links; shared error-handling mapping                                                                                    |
| 52, 55-58         | Six slices in one project; Emails and PhotoUpload have no controllers; `CityController` registered                                                          |
| 60-91, 97-111     | Mermaid host, slice and domain nodes; Common behaviours; cross-slice edges                                                                                  |
| 118-139           | Host role; `Program.cs`, `ServiceCollectionExtensions.cs`, `GlobalException.cs`, `JwtAuthenticationHandler`; OpenAPI/Swagger/health; dependencies and rules |
| 141-148, 151-155  | Per-slice folders; background service; `Selection/`; `Dtos/`; `AddFeaturesX()`                                                                              |
| 159-168           | Emails handles notifications; `UploadPhotoCommand` internal; S3 retry with exponential backoff, four attempts, non-transient not retried                    |
| 172-189           | Slice dependencies; Argon2 and adapter locations; EmailTemplates; two exceptions; MediatR only; `UserAccountDto`                                            |
| 201               | Three pipeline behaviours and redaction                                                                                                                     |
| 215-220           | Infrastructure projects and types                                                                                                                           |
| 232-243, 245-257  | Domain entities and their descriptions (18 entity files)                                                                                                    |
| 261-268           | Domain has no dependencies; POCOs                                                                                                                           |
| 280-293           | Commands/Queries; binding exception for authenticated routes; `GetAllBeersQuery`; `ValidationBehavior`; DTOs                                                |
| 298-304           | `CreateBreweryCommand` and handler example                                                                                                                  |
| 322-344           | Connection factory, `DapperRepository`, `CreateConnection()`, `RollbackQuietlyAsync()`, interface example                                                   |
| 350-356           | `AddValidationAndMediatR()`, `AddFeaturesX()`, lifetimes                                                                                                    |
| 364-368, 374-381  | Dapper inline SQL; nearby search `STDistance`; domain exceptions and filter; keys, CHECK, cascades                                                          |
| 387-416           | Website tree                                                                                                                                                |
| 420-424, 426-430  | Routes, auth demo card on dashboard, profile and following list, cookie session, API calls, Storybook                                                       |
| 434-442           | Four themes and semantic tokens                                                                                                                             |
| 450-454           | Registration, confirmation, login, refresh rotation, request authentication                                                                                 |
| 458-485           | Argon2id settings; HS256; claims; `TokenServiceExpirationHours`; no issuer/audience validation; no `Jwt:*` settings                                         |
| 489-519           | Database link; SQL-first; `Microsoft.Build.Sql`, `.dacpac`, `sqlpackage`                                                                                    |
| 524-548           | Project file tree; sibling SQL projects and schemas                                                                                                         |
| 554-569           | Pipeline database; five `Load.*` procedures in one transaction; five synonyms; avatar re-upload; links and anchor                                           |
| 572-580           | Seed data and the procedures that load it                                                                                                                   |
| 583-596           | Comment/like/rating repositories; tables with no seed data or repository; `DapperUserStore`; featured brewery reads and writes; post-deployment seed rows   |
| 604-626           | Container names and purposes; compose files                                                                                                                 |
| 632-644           | Health checks, `/health`, interval 10s, retries 12, start period 30s                                                                                        |
| 653-666           | Test projects, Reqnroll, Moq, testing link                                                                                                                  |

### docs/web/domain-leakage.md

Summary: 40 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote)                                                                        |
| -------- | ---------------------------------------------------------------------------------------------- |
| 17-22    | Domain project, two namespaces, `BreweryPost`, `CoordinateData`, exception types               |
| 24-37    | Five contract surfaces and examples; definition of leak                                        |
| 41-51    | DR1-DR5, the test names and folder; DR4 test is planned (no such test exists)                  |
| 53-58    | Rule summary and sources                                                                       |
| 62-77    | `ContractBoundaryTests` behaviour; `CoordinatesDto`                                            |
| 81-87    | `ExceptionBoundaryTests` scope and failure cases                                               |
| 89-102   | Exception to status table; generic 500 message; `StatusCodesByExceptionType` sends the message |
| 104-106  | `libs/` throws .NET exceptions (`ConfigurationHelpers`)                                        |

### docs/web/diagrams/vertical-slice.md

Summary: 52 statements checked; 1 incorrect, 0 stale, 7 partial, 0 unverifiable.

#### Issues

| #   | Location                                    | Statement (short quote)                                                                                        | Verdict   | Evidence and fix                                                                                                                                |
| --- | ------------------------------------------- | -------------------------------------------------------------------------------------------------------------- | --------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/vertical-slice.md:15-16   | "otherwise just runs a stored procedure over a plain SQL connection"                                           | PARTIAL   | It runs five `Load.*` procedures in one transaction. [59] Fix: "runs the `Load.*` stored procedures".                                           |
| 2   | docs/web/diagrams/vertical-slice.md:28      | "Solid arrows show the two that exist"                                                                         | PARTIAL   | The two slice dependencies are thick arrows (`==>`). The foundation and template arrows are also solid. [60] Fix: "Thick arrows".               |
| 3   | docs/web/diagrams/vertical-slice.md:33-35   | "Every DB-backed slice uses the same foundation: `Common/`, `Biergarten.Api.Domain` and `Biergarten.Data`"     | INCORRECT | `Locations` uses `Common` and `Data` but no `Biergarten.Api.Domain` type. [30] Fix: say that `Locations` does not use the domain project.       |
| 4   | docs/web/diagrams/vertical-slice.md:51-52   | "each owns its own controller (where present), commands/queries + handlers, validators, and Dapper repository" | PARTIAL   | `Emails` has no commands, queries, validators or repository; `Locations` has no validators. [29] [30] Fix: "each owns the parts that it needs". |
| 5   | docs/web/diagrams/vertical-slice.md:53-54   | "`Users` covers auth, account management, and profile/avatar"                                                  | PARTIAL   | It also covers follows (`Commands/Follows`, follow queries). [61] Fix: add follows.                                                             |
| 6   | docs/web/diagrams/vertical-slice.md:67-69   | "`BeerController` (`/api/beer`): create, update and delete ... read ... list"                                  | PARTIAL   | It also has rating, comment and like endpoints. [62] Fix: add them.                                                                             |
| 7   | docs/web/diagrams/vertical-slice.md:84-91   | `Common/` contents: two behaviours, `ResponseBody`, claims helper                                              | PARTIAL   | It omits `UnhandledExceptionLoggingBehavior` and `SqlWriteErrors`. [63] [64] Fix: add both.                                                     |
| 8   | docs/web/diagrams/vertical-slice.md:100-101 | "`BeerPost` and `BeerStyle` are read and written by the `Beers` repositories"                                  | PARTIAL   | `BeerStyle` is read only. [55] Fix: "`BeerPost` is read and written; `BeerStyle` is read".                                                      |

#### Verified statements

| Location       | Statement (short quote)                                                                                                                                     |
| -------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 2-8            | Title, description, two diagrams                                                                                                                            |
| 12-14, 17-22   | One Features assembly registered; TransformLoad is not a MediatR host and uses Storage for avatars; database projects publish schemas; host diagram include |
| 26-32          | One project; the two dependencies; `SliceBoundaryTests` with NetArchTest and listed exceptions                                                              |
| 35-41          | One box for fifteen arrows; diagram include                                                                                                                 |
| 45-49          | Host contents; controllers in four folders; PhotoUpload and Emails have handlers only                                                                       |
| 55-66          | PhotoUpload and Emails invocation; featured brewery service, strategy and env var names, retries; `CityController`; `Load.LoadGeography`                    |
| 70-71          | `BeerStyleController`; own SQL on `Brewery.BreweryPost`                                                                                                     |
| 73-82          | Slice isolation exceptions, handlers, publishers, namespace                                                                                                 |
| 85-91          | Behaviour threshold setting; `ResponseBody` use; 204 endpoints; claims helper                                                                               |
| 93-99, 102-103 | Domain project use and entity list; exceptions                                                                                                              |
| 105-119        | `Biergarten.Data`; replaces `Infrastructure.Sql`; three database projects                                                                                   |
| 121-132        | TransformLoad behaviour; omitted `Biergarten.Configuration` and its users                                                                                   |

### docs/web/diagrams/vertical-slice/host-wiring.mmd

Summary: 18 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                               | Statement (short quote)                                 | Verdict | Evidence and fix                                                                                  |
| --- | ------------------------------------------------------ | ------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/vertical-slice/host-wiring.mmd:29-30 | Only `PhotoSlice` among slices has an edge to `Storage` | PARTIAL | `Users` also uses `IFileStorageProvider` to make signed photo URLs. [65] Fix: add `UsersSlice --> | IFileStorageProvider | Storage`. |

#### Verified statements

| Location | Statement (short quote)                              |
| -------- | ---------------------------------------------------- |
| 7-10     | API, TransformLoad, database projects, Storage nodes |
| 14-19    | Six slice nodes and their controller/MediatR labels  |
| 22-28    | Six API registration edges                           |
| 29-30    | Both drawn Storage edges                             |

### docs/web/diagrams/vertical-slice/project-references.mmd

Summary: 20 statements checked; 1 incorrect, 0 stale, 2 partial, 0 unverifiable.

#### Issues

| #   | Location                                                       | Statement (short quote)                                                  | Verdict   | Evidence and fix                                                                                                                                                                                     |
| --- | -------------------------------------------------------------- | ------------------------------------------------------------------------ | --------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/vertical-slice/project-references.mmd:17, 30 | "every DB-backed slice uses all three"; `LocationsSlice --> FOUNDATION`  | INCORRECT | `Locations` has no `Biergarten.Api.Domain` dependency. [30] Fix: point `LocationsSlice` to `Common` and `DBConn` only, and change the group label.                                                   |
| 2   | docs/web/diagrams/vertical-slice/project-references.mmd:33     | `EmailsSlice --> EmailTemplates` is the only shared dependency of Emails | PARTIAL   | `Emails` also uses `Biergarten.Api.Domain.Exceptions`. [66] Fix: add `EmailsSlice --> Domain`.                                                                                                       |
| 3   | docs/web/diagrams/vertical-slice/project-references.mmd:24-33  | Shared projects that slices use                                          | PARTIAL   | `Biergarten.Storage` (Users, PhotoUpload) and `Biergarten.Security` (Users) are not drawn, and the notes list only `Configuration` as omitted. [67] Fix: add the two nodes, or list them as omitted. |

#### Verified statements

| Location     | Statement (short quote)                             |
| ------------ | --------------------------------------------------- |
| 7-15         | Features project group and six slices               |
| 19-21, 24    | `Common`, `Domain`, `Data`, `EmailTemplates` nodes  |
| 26-27        | `UploadPhotoCommand` and the two notification edges |
| 28-29, 31-32 | Beers, Breweries, PhotoUpload, Users to foundation  |
| 34           | Dapper SQL to SQL Server tables                     |

### docs/web/token-validation.md

Summary: 44 statements checked; 2 incorrect, 0 stale, 8 partial, 0 unverifiable.

#### Issues

| #   | Location                             | Statement (short quote)                                                                                                           | Verdict   | Evidence and fix                                                                                                                                                                                                                                                                                                                                                                         |
| --- | ------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------- | --------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/token-validation.md:230     | "User clicks link, token posted to `/api/auth/confirm`"                                                                           | INCORRECT | Product defect behind the statement. The emailed link is `{WEBSITE_BASE_URL}/users/confirm?token=...` [68] [69]. The website serves the confirm page at `/confirm` [70]. `/users/confirm` matches `users/:id` [71], whose loader looks up a profile with ID `confirm` [72], so the click posts no token. Fix the code: build the link as `/confirm` (and update `EmailDispatcherTests`). |
| 2   | docs/web/token-validation.md:184-189 | "Each token is validated for ... Claims Presence (Sub, UniqueName) ... UserId claim must be a valid GUID"                         | PARTIAL   | Claim presence and GUID checks apply to refresh and confirmation tokens only, in `TokenService` [73]. Access tokens get signature and lifetime checks only [74] [75]; a bad user ID is rejected later, only on endpoints that read it [76]. Correct text: checks 3 and 4 apply to refresh and confirmation tokens.                                                                       |
| 3   | docs/web/token-validation.md:195-199 | "Validation failures return HTTP 401 ... (... missing header ...) `HandleChallengeAsync` always returns the same generic message" | INCORRECT | The generic message covers access-token (Bearer) failures only [77]. Refresh and confirmation failures throw `UnauthorizedException`, and the filter returns the exception message [78], for example "Refresh token is invalid, expired, or has already been used" [79] or "User account not found" [80]. A missing `X-Refresh-Token` header gives 400, not 401 [81] [82].               |
| 4   | docs/web/token-validation.md:23-26   | "a token is accepted for roughly five minutes past its stated expiry"                                                             | PARTIAL   | True for the JWT lifetime check [83]. A refresh token also needs `Expiry > SYSUTCDATETIME()` in the database, with no skew [84] [85]. Correct text: the grace period applies to access and confirmation tokens.                                                                                                                                                                          |
| 5   | docs/web/token-validation.md:68-70   | "Access-token validation bypasses `ITokenService` and the `...Features.Users` slice entirely"                                     | PARTIAL   | It bypasses `ITokenService`. `ITokenInfrastructure` and `JwtInfrastructure` are in the Users slice [86] [87]. Correct text: "bypasses `ITokenService`".                                                                                                                                                                                                                                  |
| 6   | docs/web/token-validation.md:207     | Access token "Generation: During login"                                                                                           | PARTIAL   | Also at registration [88] and on refresh [89].                                                                                                                                                                                                                                                                                                                                           |
| 7   | docs/web/token-validation.md:217     | Refresh token "Generation: During login"                                                                                          | PARTIAL   | Also at registration [90] and on rotation [91].                                                                                                                                                                                                                                                                                                                                          |
| 8   | docs/web/token-validation.md:228     | Confirmation token "Generation: During user registration"                                                                         | PARTIAL   | Also on resend [92].                                                                                                                                                                                                                                                                                                                                                                     |
| 9   | docs/web/token-validation.md:108     | Link `../../web/database/#database-error-handling`                                                                                | PARTIAL   | Resolves on the docs site only. From `docs/web/token-validation.md` in the repository it points to `web/database/`, which does not exist. The heading exists [93].                                                                                                                                                                                                                       |
| 10  | docs/web/token-validation.md:32-133  | Source links `../../apps/api/src/...` (8 links)                                                                                   | PARTIAL   | All targets exist in the repository. The docs site has no link rewrite and publishes only docs pages, so these links resolve to missing pages there [94].                                                                                                                                                                                                                                |

#### Verified statements

| Location                             | Statement (short quote)                                                   |
| ------------------------------------ | ------------------------------------------------------------------------- |
| docs/web/token-validation.md:16-20   | Three token types, lifetimes 1 hour / 21 days / 30 minutes                |
| docs/web/token-validation.md:22-23   | Lifetimes come from `TokenServiceExpirationHours`                         |
| docs/web/token-validation.md:23-24   | `ClockSkew` is not overridden                                             |
| docs/web/token-validation.md:32-39   | `ITokenInfrastructure`: `GenerateJwt()`, `ValidateJwtAsync()`             |
| docs/web/token-validation.md:44-46   | `JsonWebTokenHandler`, HS256, lifetime/signature/format checks            |
| docs/web/token-validation.md:52-61   | `ITokenService` generation methods and signatures                         |
| docs/web/token-validation.md:65-66   | `ValidateRefreshTokenAsync`, `ValidateConfirmationTokenAsync`             |
| docs/web/token-validation.md:69-70   | `JwtAuthenticationHandler` calls `ValidateJwtAsync()` directly            |
| docs/web/token-validation.md:72-76   | `ValidatedToken(UserId, Username, Principal)`                             |
| docs/web/token-validation.md:81-83   | Three secret keys, claim extraction, `UnauthorizedException`              |
| docs/web/token-validation.md:85-89   | `AddFeaturesUsers()` registers both; handler uses the same container      |
| docs/web/token-validation.md:97-104  | `ConfirmUserHandler` flow                                                 |
| docs/web/token-validation.md:106-110 | `DapperUserStore` backs Identity over the three tables with Dapper        |
| docs/web/token-validation.md:116-122 | Resend handler flow and `ConfirmationEmailResendRequestedNotification`    |
| docs/web/token-validation.md:128-131 | `RefreshTokenHandler` flow                                                |
| docs/web/token-validation.md:137-139 | register, login, refresh routes are `[AllowAnonymous]`                    |
| docs/web/token-validation.md:141-147 | confirm and confirm/resend require a JWT                                  |
| docs/web/token-validation.md:149-159 | PATCH username, email (resets confirmation), password, profile            |
| docs/web/token-validation.md:160-162 | DELETE account, blocked by posts, comments, photos                        |
| docs/web/token-validation.md:168-172 | Three independent secrets, expiry per token type                          |
| docs/web/token-validation.md:177-179 | Environment variable names and token lifetimes                            |
| docs/web/token-validation.md:186-187 | Signature and expiry checks                                               |
| docs/web/token-validation.md:190-191 | Refresh token hash in `Auth.UserRefreshToken`, unrevoked and unexpired    |
| docs/web/token-validation.md:208-211 | Access token usage, validation, expiry, refresh                           |
| docs/web/token-validation.md:218-222 | Refresh token storage (`__session`), header, validation, rotation, expiry |
| docs/web/token-validation.md:229     | Confirmation token is emailed in a link                                   |
| docs/web/token-validation.md:231-233 | Validated via `ConfirmUserHandler`, account confirmed, 30-minute expiry   |
| docs/web/token-validation.md:237-238 | Test directories                                                          |
| docs/web/token-validation.md:242-248 | `TokenServiceValidationTests` coverage                                    |
| docs/web/token-validation.md:250-257 | `TokenServiceRefreshTests` coverage                                       |
| docs/web/token-validation.md:259-273 | Three command test files and their cases                                  |
| docs/web/token-validation.md:277-293 | Three BDD feature files and their cases                                   |
| docs/web/token-validation.md:299-302 | Reuse-chain invalidation is absent; rotation exists                       |
| docs/web/token-validation.md:304-306 | Structured validation logging and alerting are absent                     |

### docs/web/diagrams/auth/confirm-user.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                   | Statement (short quote)       |
| ------------------------------------------ | ----------------------------- |
| docs/web/diagrams/auth/confirm-user.md:1-4 | Title and description         |
| docs/web/diagrams/auth/confirm-user.md:6-8 | Includes `./confirm-user.mmd` |

### docs/web/diagrams/auth/delete-account.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                     | Statement (short quote)         |
| -------------------------------------------- | ------------------------------- |
| docs/web/diagrams/auth/delete-account.md:1-4 | Title and description           |
| docs/web/diagrams/auth/delete-account.md:6-8 | Includes `./delete-account.mmd` |

### docs/web/diagrams/auth/login.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                            | Statement (short quote) |
| ----------------------------------- | ----------------------- |
| docs/web/diagrams/auth/login.md:1-4 | Title and description   |
| docs/web/diagrams/auth/login.md:6-8 | Includes `./login.mmd`  |

### docs/web/diagrams/auth/refresh-token.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                    | Statement (short quote)        |
| ------------------------------------------- | ------------------------------ |
| docs/web/diagrams/auth/refresh-token.md:1-4 | Title and description          |
| docs/web/diagrams/auth/refresh-token.md:6-8 | Includes `./refresh-token.mmd` |

### docs/web/diagrams/auth/registration.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                   | Statement (short quote)       |
| ------------------------------------------ | ----------------------------- |
| docs/web/diagrams/auth/registration.md:1-4 | Title and description         |
| docs/web/diagrams/auth/registration.md:6-8 | Includes `./registration.mmd` |

### docs/web/diagrams/auth/resend-confirmation.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                          | Statement (short quote)              |
| ------------------------------------------------- | ------------------------------------ |
| docs/web/diagrams/auth/resend-confirmation.md:1-4 | Title and description                |
| docs/web/diagrams/auth/resend-confirmation.md:6-8 | Includes `./resend-confirmation.mmd` |

### docs/web/diagrams/auth/update-email.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                   | Statement (short quote)       |
| ------------------------------------------ | ----------------------------- |
| docs/web/diagrams/auth/update-email.md:1-4 | Title and description         |
| docs/web/diagrams/auth/update-email.md:6-8 | Includes `./update-email.mmd` |

### docs/web/diagrams/auth/update-password.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                      | Statement (short quote)          |
| --------------------------------------------- | -------------------------------- |
| docs/web/diagrams/auth/update-password.md:1-4 | Title and description            |
| docs/web/diagrams/auth/update-password.md:6-8 | Includes `./update-password.mmd` |

### docs/web/diagrams/auth/update-profile.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                     | Statement (short quote)         |
| -------------------------------------------- | ------------------------------- |
| docs/web/diagrams/auth/update-profile.md:1-4 | Title and description           |
| docs/web/diagrams/auth/update-profile.md:6-8 | Includes `./update-profile.mmd` |

### docs/web/diagrams/auth/update-username.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                      | Statement (short quote)          |
| --------------------------------------------- | -------------------------------- |
| docs/web/diagrams/auth/update-username.md:1-4 | Title and description            |
| docs/web/diagrams/auth/update-username.md:6-8 | Includes `./update-username.mmd` |

### docs/web/diagrams/auth/error-handling.md

Summary: 3 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                       | Statement (short quote)                 |
| ---------------------------------------------- | --------------------------------------- |
| docs/web/diagrams/auth/error-handling.md:1-4   | Title and description                   |
| docs/web/diagrams/auth/error-handling.md:6-10  | Filter name and the endpoints it covers |
| docs/web/diagrams/auth/error-handling.md:12-14 | Includes `./error-handling.mmd`         |

### docs/web/diagrams/auth/error-handling.mmd

Summary: 1 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                       | Statement (short quote)                                                                                                                  |
| ---------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| docs/web/diagrams/auth/error-handling.mmd:4-12 | Eight mappings: 400, 409, 404, 401, 403, 400, 503, 500 and the `{message, errors}` body (one row per mapping checked against the filter) |

### docs/web/diagrams/auth/confirm-user.mmd

Summary: 10 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                      | Statement (short quote)                                                     | Verdict | Evidence and fix                                                                                                                                                       |
| --- | --------------------------------------------- | --------------------------------------------------------------------------- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/auth/confirm-user.mmd:27-31 | "Validate ... extract userId" / "JWT-->>TokenSvc: ValidatedToken or throws" | PARTIAL | `ValidateJwtAsync` returns a `ClaimsPrincipal` [95]. `TokenService` extracts the user ID and builds `ValidatedToken` [96]. Correct label: "ClaimsPrincipal or throws". |

#### Verified statements

| Location                                      | Statement (short quote)                                                   |
| --------------------------------------------- | ------------------------------------------------------------------------- |
| docs/web/diagrams/auth/confirm-user.mmd:2-16  | Participants and box labels                                               |
| docs/web/diagrams/auth/confirm-user.mmd:18-22 | POST confirm with Bearer token, `ConfirmUserCommand`                      |
| docs/web/diagrams/auth/confirm-user.mmd:25    | `ValidateConfirmationTokenAsync`                                          |
| docs/web/diagrams/auth/confirm-user.mmd:34-37 | Invalid token gives 401                                                   |
| docs/web/diagrams/auth/confirm-user.mmd:39-50 | `FindByIdAsync` and `SELECT` on `UserAccount`                             |
| docs/web/diagrams/auth/confirm-user.mmd:52-55 | User not found gives 401 with message                                     |
| docs/web/diagrams/auth/confirm-user.mmd:57-58 | `SetEmailConfirmedAsync` on the injected email store                      |
| docs/web/diagrams/auth/confirm-user.mmd:60-66 | `UpdateAsync`, `UPDATE` with `RowVersion`, idempotent verification insert |
| docs/web/diagrams/auth/confirm-user.mmd:72-76 | `ConfirmationPayload`, 200 and message                                    |

### docs/web/diagrams/auth/delete-account.mmd

Summary: 10 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                     | Statement (short quote)                                                                                      | Verdict | Evidence and fix                                                                                           |
| --- | -------------------------------------------- | ------------------------------------------------------------------------------------------------------------ | ------- | ---------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/auth/delete-account.mmd:38 | "UserCredential, UserVerification, and UserProfile cascade on delete (UserAvatar cascades transitively ...)" | PARTIAL | `UserRefreshToken` also cascades [97], and `UserCoverPhoto` cascades through `UserProfile` [98]. Add both. |

#### Verified statements

| Location                                                 | Statement (short quote)                                                   |
| -------------------------------------------------------- | ------------------------------------------------------------------------- |
| docs/web/diagrams/auth/delete-account.mmd:2-12           | Participants and box labels                                               |
| docs/web/diagrams/auth/delete-account.mmd:14-18          | DELETE account with Bearer token, `DeleteAccountCommand`                  |
| docs/web/diagrams/auth/delete-account.mmd:21-31          | `FindByIdAsync`, 404 when absent                                          |
| docs/web/diagrams/auth/delete-account.mmd:33-37          | Single delete batch: locks, 50404/50409, likes, ratings, follows, account |
| docs/web/diagrams/auth/delete-account.mmd:38             | Likes, ratings, follows deleted in the same transaction                   |
| docs/web/diagrams/auth/delete-account.mmd:38 (NO ACTION) | Posts, comments, photos block the delete (error 547) with rollback        |
| docs/web/diagrams/auth/delete-account.mmd:40-47          | `AccountHasDependentRecords` or success                                   |
| docs/web/diagrams/auth/delete-account.mmd:49-56          | 409 for dependent records and other failures                              |
| docs/web/diagrams/auth/delete-account.mmd:57-62          | 200 "Account deleted successfully."                                       |

### docs/web/diagrams/auth/login.mmd

Summary: 10 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                               | Statement (short quote)                              |
| -------------------------------------- | ---------------------------------------------------- |
| docs/web/diagrams/auth/login.mmd:2-18  | Participants and box labels                          |
| docs/web/diagrams/auth/login.mmd:20-23 | POST login, `LoginCommand`                           |
| docs/web/diagrams/auth/login.mmd:24-28 | `LoginValidator` and 400 body                        |
| docs/web/diagrams/auth/login.mmd:33-45 | `FindByNameAsync`, query and hydration               |
| docs/web/diagrams/auth/login.mmd:47-50 | Unknown user gives 401                               |
| docs/web/diagrams/auth/login.mmd:52-61 | `CheckPasswordAsync` and Argon2 verification note    |
| docs/web/diagrams/auth/login.mmd:63-66 | Bad password gives 401                               |
| docs/web/diagrams/auth/login.mmd:68-82 | Access and refresh token generation                  |
| docs/web/diagrams/auth/login.mmd:83-91 | SHA-256 hash and insert into `Auth.UserRefreshToken` |
| docs/web/diagrams/auth/login.mmd:95-99 | `LoginPayload`, 200 and message                      |

### docs/web/diagrams/auth/refresh-token.mmd

Summary: 13 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                       | Statement (short quote)                                                           | Verdict | Evidence and fix                                                                                                          |
| --- | ---------------------------------------------- | --------------------------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/auth/refresh-token.mmd:36-37 | JWT infrastructure "extracts userId/username claims" and returns `ValidatedToken` | PARTIAL | `ValidateJwtAsync` returns a `ClaimsPrincipal` [95]. `TokenService` extracts the claims and builds `ValidatedToken` [73]. |

#### Verified statements

| Location                                         | Statement (short quote)                                         |
| ------------------------------------------------ | --------------------------------------------------------------- |
| docs/web/diagrams/auth/refresh-token.mmd:2-17    | Participants and box labels                                     |
| docs/web/diagrams/auth/refresh-token.mmd:19-27   | POST refresh with `X-Refresh-Token`, validator, anonymous, 400  |
| docs/web/diagrams/auth/refresh-token.mmd:29-35   | `RefreshTokenAsync`, `ValidateJwtAsync` with the refresh secret |
| docs/web/diagrams/auth/refresh-token.mmd:40-44   | Bad signature or expiry gives 401                               |
| docs/web/diagrams/auth/refresh-token.mmd:46-53   | `GetByTokenAsync` query                                         |
| docs/web/diagrams/auth/refresh-token.mmd:55-60   | No active record gives 401 with message                         |
| docs/web/diagrams/auth/refresh-token.mmd:62-79   | `FindByIdAsync`, missing user gives 401                         |
| docs/web/diagrams/auth/refresh-token.mmd:81-86   | New tokens and `RotateAsync`                                    |
| docs/web/diagrams/auth/refresh-token.mmd:88-90   | Rotation batch SQL and lock-order note                          |
| docs/web/diagrams/auth/refresh-token.mmd:92-99   | 50401 on consumed token, else insert and commit                 |
| docs/web/diagrams/auth/refresh-token.mmd:103-107 | Rotation failure gives 401                                      |
| docs/web/diagrams/auth/refresh-token.mmd:108-116 | `LoginPayload`, 200 and message                                 |

### docs/web/diagrams/auth/registration.mmd

Summary: 22 statements checked; 2 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                         | Statement (short quote)                                                                 | Verdict   | Evidence and fix                                                                                                       |
| --- | ------------------------------------------------ | --------------------------------------------------------------------------------------- | --------- | ---------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/auth/registration.mmd:18,87-95 | `CreateUserProfileHandler (Profile slice)`                                              | INCORRECT | No Profile slice exists. The handler is in the Users slice [99]. Correct label: "Users slice".                         |
| 2   | docs/web/diagrams/auth/registration.mmd:142      | "the second of two cross-slice dispatches in this flow (profile creation is the first)" | INCORRECT | `CreateUserProfileCommand` stays inside the Users slice [99] [100]. The notification is the only cross-slice dispatch. |
| 3   | docs/web/diagrams/auth/registration.mmd:130      | `GenerateConfirmationToken(user)`                                                       | PARTIAL   | Signature is `GenerateConfirmationToken(Guid userId, string username)` [101] [102].                                    |

#### Verified statements

| Location                                         | Statement (short quote)                                    |
| ------------------------------------------------ | ---------------------------------------------------------- |
| docs/web/diagrams/auth/registration.mmd:2-22     | Other participants and box labels                          |
| docs/web/diagrams/auth/registration.mmd:24-27    | POST register body and `RegisterUserCommand`               |
| docs/web/diagrams/auth/registration.mmd:28       | Validator rules                                            |
| docs/web/diagrams/auth/registration.mmd:30-32    | 400 body                                                   |
| docs/web/diagrams/auth/registration.mmd:34-38    | `ToApplicationUser()` and `CreateAsync(user, password)`    |
| docs/web/diagrams/auth/registration.mmd:40-44    | Argon2id parameters and PHC format                         |
| docs/web/diagrams/auth/registration.mmd:46-47    | `SetPasswordHashAsync` is in-memory only here              |
| docs/web/diagrams/auth/registration.mmd:49-64    | Uniqueness queries and 2601/2627 guard                     |
| docs/web/diagrams/auth/registration.mmd:66-78    | One-batch insert of account and credential                 |
| docs/web/diagrams/auth/registration.mmd:82-85    | 409 handling                                               |
| docs/web/diagrams/auth/registration.mmd:87,91-97 | `CreateUserProfileCommand(user.Id, "")` and profile insert |
| docs/web/diagrams/auth/registration.mmd:100-108  | Access token: HS256, 1 hour, claims                        |
| docs/web/diagrams/auth/registration.mmd:111-128  | Refresh token: 21 days, hash, insert                       |
| docs/web/diagrams/auth/registration.mmd:132-137  | Confirmation token: 30 minutes, third secret               |
| docs/web/diagrams/auth/registration.mmd:140-145  | `UserRegisteredNotification`, `SendRegistrationEmailAsync` |
| docs/web/diagrams/auth/registration.mmd:146-151  | `RenderUserRegisteredEmailAsync`, Razor component          |
| docs/web/diagrams/auth/registration.mmd:153-158  | MailKit settings and send sequence                         |
| docs/web/diagrams/auth/registration.mmd:161-165  | Handler catches and logs send failures                     |
| docs/web/diagrams/auth/registration.mmd:168-172  | `RegistrationPayload`, 201 and message                     |

### docs/web/diagrams/auth/resend-confirmation.mmd

Summary: 9 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                          | Statement (short quote)           | Verdict | Evidence and fix                               |
| --- | ------------------------------------------------- | --------------------------------- | ------- | ---------------------------------------------- |
| 1   | docs/web/diagrams/auth/resend-confirmation.mmd:49 | `GenerateConfirmationToken(user)` | PARTIAL | The call passes `user.Id, user.UserName` [92]. |

#### Verified statements

| Location                                             | Statement (short quote)                                         |
| ---------------------------------------------------- | --------------------------------------------------------------- |
| docs/web/diagrams/auth/resend-confirmation.mmd:2-18  | Participants and box labels                                     |
| docs/web/diagrams/auth/resend-confirmation.mmd:20-25 | POST confirm/resend with Bearer token and command               |
| docs/web/diagrams/auth/resend-confirmation.mmd:27-38 | `FindByIdAsync` query                                           |
| docs/web/diagrams/auth/resend-confirmation.mmd:40-47 | Silent return for unknown or confirmed user                     |
| docs/web/diagrams/auth/resend-confirmation.mmd:54-57 | Notification, handler, `SendResendConfirmationEmailAsync`       |
| docs/web/diagrams/auth/resend-confirmation.mmd:59-60 | Razor render and SMTP send                                      |
| docs/web/diagrams/auth/resend-confirmation.mmd:63-67 | Handler catches and logs send failures                          |
| docs/web/diagrams/auth/resend-confirmation.mmd:72-77 | 200 "confirmation email has been resent" for all shown outcomes |

### docs/web/diagrams/auth/update-email.mmd

Summary: 7 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                      | Statement (short quote)                                    |
| --------------------------------------------- | ---------------------------------------------------------- |
| docs/web/diagrams/auth/update-email.mmd:2-12  | Participants and box labels                                |
| docs/web/diagrams/auth/update-email.mmd:14-22 | PATCH email, command, validator, 400                       |
| docs/web/diagrams/auth/update-email.mmd:27-38 | `FindByIdAsync`, 404                                       |
| docs/web/diagrams/auth/update-email.mmd:40-43 | `SetEmailAsync`, uniqueness check, resets `EmailConfirmed` |
| docs/web/diagrams/auth/update-email.mmd:44-46 | `UPDATE` with `RowVersion`, verification delete            |
| docs/web/diagrams/auth/update-email.mmd:51-54 | 409 "Email address already exists"                         |
| docs/web/diagrams/auth/update-email.mmd:55-60 | `UpdateEmailPayload`, 200 and message                      |

### docs/web/diagrams/auth/update-password.mmd

Summary: 9 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                         | Statement (short quote)                                        | Verdict | Evidence and fix                                                                                                                                                                                                                                                                                                                                                                 |
| --- | ------------------------------------------------ | -------------------------------------------------------------- | ------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/auth/update-password.mmd:56-62 | `SetPasswordHashAsync`, then `IdentityResult.Success` directly | PARTIAL | The handler calls `UserManager.ChangePasswordAsync` [103]. After the hash is stored, ASP.NET Core Identity (framework source, outside the repository) also calls `DapperUserStore.UpdateAsync`, which updates `Auth.UserAccount` with a `RowVersion` check [104]. That step can return 409 after the new password is committed [105]. Add the `UpdateAsync` call to the diagram. |

#### Verified statements

| Location                                         | Statement (short quote)                         |
| ------------------------------------------------ | ----------------------------------------------- |
| docs/web/diagrams/auth/update-password.mmd:2-15  | Participants and box labels                     |
| docs/web/diagrams/auth/update-password.mmd:17-25 | PATCH password, command, validator rules, 400   |
| docs/web/diagrams/auth/update-password.mmd:30-40 | `FindByIdAsync`, 404                            |
| docs/web/diagrams/auth/update-password.mmd:42-55 | Verify and hash with Argon2, `PasswordMismatch` |
| docs/web/diagrams/auth/update-password.mmd:58-59 | Credential rotation batch, locks, 50404         |
| docs/web/diagrams/auth/update-password.mmd:66-69 | 401 "Current password is incorrect"             |
| docs/web/diagrams/auth/update-password.mmd:70-73 | Other failure gives 409                         |
| docs/web/diagrams/auth/update-password.mmd:74-79 | `UpdatePasswordPayload`, 200 and message        |

### docs/web/diagrams/auth/update-profile.mmd

Summary: 7 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                        | Statement (short quote)                      |
| ----------------------------------------------- | -------------------------------------------- |
| docs/web/diagrams/auth/update-profile.mmd:2-12  | Participants and box labels                  |
| docs/web/diagrams/auth/update-profile.mmd:14-22 | PATCH profile, command, validator, 400       |
| docs/web/diagrams/auth/update-profile.mmd:27-37 | `FindByIdAsync`, 404                         |
| docs/web/diagrams/auth/update-profile.mmd:39-40 | Fields set directly on `ApplicationUser`     |
| docs/web/diagrams/auth/update-profile.mmd:42-45 | `UpdateAsync` and `UPDATE` with `RowVersion` |
| docs/web/diagrams/auth/update-profile.mmd:50-53 | 409 on failure                               |
| docs/web/diagrams/auth/update-profile.mmd:54-59 | `UpdateProfilePayload`, 200 and message      |

### docs/web/diagrams/auth/update-username.mmd

Summary: 6 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | -------- | ----------------------- | ------- | ---------------- |

#### Verified statements

| Location                                         | Statement (short quote)                        |
| ------------------------------------------------ | ---------------------------------------------- |
| docs/web/diagrams/auth/update-username.mmd:2-12  | Participants and box labels                    |
| docs/web/diagrams/auth/update-username.mmd:14-22 | PATCH username, command, validator, 400        |
| docs/web/diagrams/auth/update-username.mmd:27-43 | `FindByIdAsync`, query, 404                    |
| docs/web/diagrams/auth/update-username.mmd:45-50 | `SetUserNameAsync`, uniqueness check, `UPDATE` |
| docs/web/diagrams/auth/update-username.mmd:55-58 | 409 "Username already exists"                  |
| docs/web/diagrams/auth/update-username.mmd:59-64 | `UpdateUsernamePayload`, 200 and message       |

### docs/web/database.md

Summary: about 150 statements checked; 1 incorrect, 0 stale, 11 partial, 1 unverifiable.

#### Issues

| #   | Location            | Statement (short quote)                                                                                    | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                |
| --- | ------------------- | ---------------------------------------------------------------------------------------------------------- | ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | database.md:68      | "Each table is queried directly by the owning feature slice's repository"                                  | PARTIAL      | Some tables have no repository (the doc says this at line 114). `DapperUserStore` (an Identity store) queries the Auth tables. The Beers repository joins Auth and Brewery tables. [106] [107] Fix: "Feature slices query the tables directly; a slice can join tables of other schemas."       |
| 2   | database.md:72      | "A DBML copy of the schema, which covers all 26 tables"                                                    | PARTIAL      | The count of 26 is correct, but the file is not a copy. It has `UserCredential.IsRevoked` and an index on `IsRevoked`, which do not exist (the column is `RevokedAt`), and it marks `FeaturedBrewery.ValidTo` unique. [108] [109] [110] [111] [112] Fix: correct the DBML.                      |
| 3   | database.md:94      | UserFollow: "`CannotFollowOwnAccount` blocks self-follows"                                                 | PARTIAL      | The constraint name is `CK_CannotFollowOwnAccount`. [113]                                                                                                                                                                                                                                       |
| 4   | database.md:132-134 | "fresh database instances are provisioned ... no production data exists yet"                               | UNVERIFIABLE | Runtime state of the production server. The production migrate file keeps the database (`CLEAR_DATABASE: "false"`). [114]                                                                                                                                                                       |
| 5   | database.md:141     | "the next publish diffs the project against the target database and applies the difference"                | PARTIAL      | `publish.sh` sets `BlockOnPossibleDataLoss=true`, so a change that can lose data fails on a retained database. [115] Fix: add this condition.                                                                                                                                                   |
| 6   | database.md:163-164 | "`BeerPostComment`, ... `BreweryPostRating` have repositories but no seed data. Other tables have neither" | INCORRECT    | Other tables have repository or store write paths and no seed data: `FeaturedBrewery`, `UserFollow`, `UserCoverPhoto`, `UserRefreshToken`, `UserVerification`. [116] [117] [118] [119] [120] [121] Fix: list these tables, and limit "neither" to the four tables in the not-yet-wired section. |
| 7   | database.md:178-181 | "Start the batch with `SET XACT_ABORT ON;` and put the writes between `BEGIN TRAN;` and `COMMIT;`"         | PARTIAL      | Single-statement writes do not do this, for example `BeerRepository.DeleteAsync` (two failure reasons, `THROW`), the location creates, `CreateProfileAsync` and `RefreshTokenRepository.AddAsync`. [122] [123] [124] [125] Fix: state that the rule applies to multi-statement batches.         |
| 8   | database.md:192     | "If the operation returns the row, read it back with a `SELECT` after `COMMIT` in the same batch"          | PARTIAL      | Update paths do this. Beer and brewery create insert, then call `GetByIdAsync` in a second round trip. [126] [127] Fix: name these two exceptions, or change the code.                                                                                                                          |
| 9   | database.md:201     | `50409` check: "All other conditions passed (stale `RowVersion`)"                                          | PARTIAL      | `50409` also reports a row state that blocks the write: brewery delete with beers. [128] [129] Fix: "stale `RowVersion`, or the row state blocks the write".                                                                                                                                    |
| 10  | database.md:236-249 | "Put the `INSERT` in a `TRY` block. ... If `ERROR_NUMBER() = 547` ... `THROW 50404`"                       | PARTIAL      | The location creates, `RefreshTokenRepository.AddAsync` and `CreateProfileAsync` send a plain `INSERT` with a foreign key and no `TRY`. `DapperUserStore.CreateAsync` writes two tables without `TRY`. [130] [131] [125] [124] [132]                                                            |
| 11  | database.md:259-260 | "A create of a child row that cascades from an existing parent row ... locks the parent row first"         | PARTIAL      | Only the beer comment create does this. `UserRefreshToken` and `UserProfile` cascade from `UserAccount`, and their creates take no parent lock. [133] [125] [124] [97] [134]                                                                                                                    |
| 12  | database.md:294     | "A credential write (refresh-token rotation) raises `50401` instead"                                       | PARTIAL      | Rotation raises 50401. The password change is also a credential write and raises 50404. [135] [136] Fix: "A refresh-token rotation raises `50401`".                                                                                                                                             |
| 13  | database.md:361     | Link "[Domain rules](domain-leakage.md)"                                                                   | PARTIAL      | The file exists, so the link works in the repository. The docs site has no plugin that rewrites `.md` links, so from the route `/web/database/` it does not resolve. [137] Fix: `../domain-leakage/`.                                                                                           |

#### Verified statements

| Location | Statement (short quote)                                                                                                                                                                  |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 5, 20-26 | SQL Server 2025; six schemas; SQL Database Project path; `Schemas/` and `Tables/<Schema>/` layout; no load order                                                                         |
| 28-54    | Tree: 6 schema files, 26 tables by folder, `PostDeployment.sql`, 9 views by folder                                                                                                       |
| 16, 70   | Links to Architecture and `#direct-sql-via-dapperadonet`                                                                                                                                 |
| 56-61    | View behaviour: `CityDetail`, active avatar and cover views, rating views, `BeerPostLikeCount`                                                                                           |
| 62-65    | `BreweryPostFeaturedDates`; queries that read it; `/breweries` reads `GET /api/brewery/featured`; date shown when newest date is the current UTC day                                     |
| 67-68    | Tables are schema-qualified in code                                                                                                                                                      |
| 76-82    | Key types (`INT IDENTITY(100,100)`, strategy `INT IDENTITY`, others `UNIQUEIDENTIFIER` with `NEWSEQUENTIALID()`); no `RowVersion` on geography and `BeerStyle`; `RowVersion` concurrency |
| 88-91    | `UserAccount`, `UserCredential`, `UserRefreshToken`, `UserVerification` rows: entities, uniqueness, concurrency, delete behaviour, Argon2id, SHA-256, rotation, expiry                   |
| 92-93    | `UserProfile` and `UserAvatar` rows: 1:1, `CityID`, read/write repositories, filtered unique index                                                                                       |
| 94       | `UserFollow`: unique index, write/count/list methods, delete in both directions                                                                                                          |
| 95-97    | `BeerPost`, `BreweryPost`, `BreweryPostLocation` rows: ranges, methods, 409, cascades, `GEOGRAPHY` read, `Load.LoadBeers`                                                                |
| 98-101   | `BeerPostRating`, `BeerPostComment`, `BeerPostLike`, `BreweryPostRating` rows: ranges, length, history, methods, locks, route                                                            |
| 102      | `FeaturedBrewery` row: constraints, computed `ValidTo`, `SET NULL`, the three repository methods, background service, `ManualSelection` unused, no seed data                             |
| 103-105  | `City`, `StateProvince`, `Country` rows: unique keys, unused create handlers, `Load.LoadGeography`                                                                                       |
| 106-109  | `Photo`, `UserCoverPhoto`, `BeerStyle`, strategy rows: upload command, presigned URL, mapping, route, no range columns, `THROW 50000`, seed rows                                         |
| 113-122  | Four unwired tables, their purposes, `BreweryPostLike` delete, history and filtered index                                                                                                |
| 126-130  | `schema-application` container, dacpac, `sqlpackage` diff publish                                                                                                                        |
| 138-140  | Edit the `.sql` files; no migration history                                                                                                                                              |
| 145-156  | Pipeline database schemas; `Biergarten.Pipeline.TransformLoad`; `Load.*` procedures; synonyms; load content and order; README and Roadmap anchors                                        |
| 156-162  | No MediatR or `Features.*` in the load path; avatar re-upload with `S3FileStorageProvider` after a backup restore                                                                        |
| 165      | Anchor to not-yet-wired section                                                                                                                                                          |
| 169-175  | Writes are single batches; write first, lock-first exception; anchors and link                                                                                                           |
| 180-191  | No `DbTransaction`; `XACT_ABORT` rollback; `WHERE` conditions; no authorization in SQL; `@@ROWCOUNT` checks; `THROW`                                                                     |
| 193-200  | `SqlWriteErrors.TryTranslate` path; 50404 and 50401 rows with exceptions and status codes                                                                                                |
| 203-232  | SQL and C# examples; single-statement C# check; idempotent `UnfollowAsync`                                                                                                               |
| 250-255  | Duplicate keys not translated in the batch; `DapperUserStore.CreateAsync`; D4 anchor                                                                                                     |
| 261-269  | Deadlock reason; comment create locks the parent with `HOLDLOCK`                                                                                                                         |
| 273-293  | List of check-before-insert writes; account locks; lock hints and order                                                                                                                  |
| 296-325  | Error 547 lookup; follow example; D6 anchor                                                                                                                                              |
| 329-346  | Authorization steps, `GetOwnershipAsync`, `BeerAuthorization`, 404/403/409, row versions, unit tests, D3 anchor                                                                          |
| 350-360  | Conflict detection; exception-to-status map; `GlobalException.cs`; 500 and 503 cases                                                                                                     |
| 363-369  | `THROW` numbers; `THROW 50000` gives 503; `DapperUserStore` 2601/2627/547 handling                                                                                                       |

### docs/web/write-design.md

Summary: about 95 statements checked; 3 incorrect, 0 stale, 7 partial, 1 unverifiable.

#### Issues

| #   | Location                                                                          | Statement (short quote)                                                                                        | Verdict      | Evidence and fix                                                                                                                                                                                                                           |
| --- | --------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | write-design.md:31                                                                | Summary D6 applies to "Follow, brewery and beer rating, beer like, avatar, cover photo, brewery delete"        | PARTIAL      | The D6 table (lines 210-213) also has email confirmation, password change, account delete and token rotation. [138]                                                                                                                        |
| 2   | write-design.md:50                                                                | "An update or delete has `RowVersion = @RowVersion` in its `WHERE` clause"                                     | PARTIAL      | Not all of them: profile biography and location updates, unfollow, rating removal and unlike have no row version. [139] [140] [141] [142] Fix: "An update or delete of a post or account".                                                 |
| 3   | write-design.md:133-134                                                           | "A create that writes two tables puts `BEGIN TRAN` and `COMMIT` inside the `TRY`"                              | PARTIAL      | Brewery create does. `DapperUserStore.CreateAsync` writes two tables with `XACT_ABORT` and no `TRY`. [132]                                                                                                                                 |
| 4   | write-design.md:163-165                                                           | "A create of a child row that cascades from an existing parent row ... reads the parent row `WITH (HOLDLOCK)`" | PARTIAL      | `BeerCommentRepository` does. The `UserRefreshToken` and `UserProfile` creates (cascade from `UserAccount`) do not. [125] [124] [97]                                                                                                       |
| 5   | write-design.md:209                                                               | D6 `BreweryRepository.DeleteAsync` locked rows: "The brewery's rows in `Beer.BeerPost`"                        | PARTIAL      | The batch first locks the brewery row `WITH (XLOCK, HOLDLOCK)` with its `RowVersion`. [143] Fix: add this lock to the cell.                                                                                                                |
| 6   | write-design.md:220-221                                                           | "Read the checked rows through a unique index whose key matches the `WHERE` clause"                            | PARTIAL      | The brewery delete reads `Beer.BeerPost` by `BrewedByID` through a non-unique index. The follow delete by `FollowingID` also uses a non-unique index. [144] [145] [146] [147] Fix: "an index whose key matches".                           |
| 7   | write-design.md:228-230                                                           | "A write that adds a child row for an account locks the account row first"                                     | PARTIAL      | Ratings, likes and token rotation do. Comment, follow and beer creates do not. [148] [149] [150] Fix: name the writes that lock the account.                                                                                               |
| 8   | write-design.md:289                                                               | "No test in this repository runs these writes from concurrent sessions"                                        | INCORRECT    | Two specs run 5 avatar and 5 cover-photo uploads at the same time (`SaveAvatarAsync`, `SaveCoverPhotoAsync`). [151] [152] [153] Fix: "Only the avatar and cover photo writes have concurrent tests."                                       |
| 9   | write-design.md:18, 334                                                           | D8: "A read is one SQL statement, sent in one round trip"                                                      | INCORRECT    | `GetByBreweryAsync` and `GetByBeerAsync` send two statements in one batch. `DapperUserStore` find methods send three queries in sequence. [154] [155] [156] [157] Fix: "one batch, one round trip", and name the Identity store exception. |
| 10  | write-design.md:338                                                               | "The handler does not join the results of more than one repository call"                                       | INCORRECT    | `GetFollowingHandler` calls `userManager.FindByIdAsync` for the existence check, then `GetFollowingAsync`. [158] Fix: name the exception, or change the code.                                                                              |
| 11  | write-design.md:43-46, 57-62, 92-105, 139-158, 188-189, 265-286, 357-363, 369-471 | Claims about external sources, SQL Server engine internals and reference access dates                          | UNVERIFIABLE | Depends on external pages and engine behaviour. No network calls in this audit. Reference numbers in the text match entries in the list.                                                                                                   |

#### Verified statements

| Location         | Statement (short quote)                                                                                                          |
| ---------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| 17-20            | Scope; D8 anchor; `Database — Writes` link; reference note                                                                       |
| 24-30, 32-33     | Summary table: anchors, applies-to for D1-D5, D7, D8, source ranges                                                              |
| 37-42            | One batch per write, `XACT_ABORT`, in-batch transaction, no `DbTransaction`                                                      |
| 51-55            | 0 rows gives 50409 (409); no lock between read and write; D6 anchor                                                              |
| 66-89            | D3 steps, `GetOwnershipAsync`, `AuthorizeChangeAsync`, client and check row versions, rules in C# with unit tests, options table |
| 108-131          | D4: insert first, foreign key checks, 547 to 50404, photo example matches code                                                   |
| 136              | Earlier design used `REPEATABLEREAD` (commit history)                                                                            |
| 145-148          | `CATCH` re-raises 547; validators cover ABV range                                                                                |
| 166-178          | `BeerCommentRepository.CreateAsync` locks `Beer.BeerPost`; no concurrent test for this order                                     |
| 182-186          | Cascading child tables; account delete removes likes, ratings, follows                                                           |
| 190              | Child foreign keys to `UserAccount` are `NO ACTION`                                                                              |
| 197-200          | Purpose and lock hints of D6                                                                                                     |
| 204-208          | D6 rows: follow, brewery rating, beer rating, beer like, avatar/cover                                                            |
| 210-213          | D6 rows: account update, password change, account delete, token rotation                                                         |
| 217-227, 231-235 | Lock rules: hints, parent lock for absent row and cascade parent, post locks breweries then beers                                |
| 238-254          | Parent lock mode table; missing parent raises 50404; brewery delete combines lock and `RowVersion`                               |
| 256-261          | Options table consistent with code                                                                                               |
| 284, 291-292     | Database does not turn on optimized locking; no test shows the delete lock order                                                 |
| 301-320          | D7: `DATETIME2(3)`, check constraint, later of clock or `ValidFrom`+1 ms, methods, SQL example                                   |
| 322-330          | Old and new rows do not overlap; remove and unlike rules; unique index; brewery rating uses `SYSUTCDATETIME()`                   |
| 340-349          | `GetFeaturedAsync` single statement and SQL snippet                                                                              |
| 355-356, 364-365 | `READ_COMMITTED_SNAPSHOT` not turned on; featured fallback has specs for both branches                                           |

### docs/web/diagrams/database-schema.md

Summary: about 8 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location              | Statement (short quote)                                       | Verdict | Evidence and fix                                                                                                                                                                                                                                 |
| --- | --------------------- | ------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | database-schema.md:12 | Link "[Tables defined in the schema ...](../database.md#...)" | PARTIAL | File and anchor exist, so the link works in the repository. The docs site has no plugin that rewrites `.md` links, so it does not resolve there. [137] Fix: `../../database/#tables-defined-in-the-schema-but-not-yet-wired-to-a-feature-slice`. |

#### Verified statements

| Location | Statement (short quote)                                         |
| -------- | --------------------------------------------------------------- |
| 3, 6-8   | Six diagrams, one per schema, mirroring the project             |
| 8-10     | Tables with `RowVersion` (all but the five named)               |
| 10       | `Social` diagram draws cover photo history and profile location |
| 14-16    | Boxes with no attributes belong to another schema               |
| 18-52    | Six section headings and `.mmd` file paths                      |

### docs/web/diagrams/database-schema/*.mmd

Summary: about 170 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location            | Statement (short quote)                                                           | Verdict | Evidence and fix                                                                                                                                                         |
| --- | ------------------- | --------------------------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | geolocation.mmd:5-6 | "Cross-schema: defined in full in brewery.mmd" (only `City` to `BreweryLocation`) | PARTIAL | `Social.UserProfile.CityID` also references `City`. `social.mmd` draws this edge, but this diagram does not. [159] [160] Fix: add `City \|o--o{ Profile : "located in"`. |

#### Verified statements

| Location                  | Statement (short quote)                                                      |
| ------------------------- | ---------------------------------------------------------------------------- |
| auth.mmd:7-18             | Auth and cross-schema edges and cardinalities                                |
| auth.mmd:20-52            | `User`, `Cred`, `Token`, `Verify` columns, types, keys, nullability          |
| social.mmd:7-16           | Profile, follow, avatar, cover photo, city edges                             |
| social.mmd:18-46          | `Profile`, `Follow`, `Avatar`, `CoverPhoto` columns and filtered index notes |
| media.mmd:7-19            | Photo edges and columns                                                      |
| geolocation.mmd:2-3, 8-25 | `Country`, `StateProvince`, `City` edges, columns, `AK_CityStateProvince`    |
| brewery.mmd:8-23          | Brewery, featured, strategy and cross-schema edges                           |
| brewery.mmd:25-88         | Columns of 8 brewery tables, computed `ValidTo`, filtered index notes        |
| beer.mmd:7-19             | Beer and cross-schema edges                                                  |
| beer.mmd:21-70            | Columns of 6 beer tables                                                     |

### docs/web/docker.md

Summary: 72 statements checked; 2 incorrect, 0 stale, 16 partial, 8 unverifiable.

#### Issues

| #   | Location                                   | Statement (short quote)                                                                          | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                                       |
| --- | ------------------------------------------ | ------------------------------------------------------------------------------------------------ | ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/docker.md:41, 494                 | NuGet package cache volume "speeds up rebuilds" / "speeds up builds"                             | INCORRECT    | `nuget-cache-dev` is mounted into the running `api` container at `/root/.nuget/packages`. Image builds do not use container volumes, and the runtime image runs no restore. [161] [162] Correct text: the volume has no effect on build speed (restore caching comes from the Docker layer cache [163]).               |
| 2   | docs/web/docker.md:36, 493                 | "Local development with persistent data" / "Database files persist between restarts"             | PARTIAL      | The volume persists, but each run of `schema-application` and `schema-pipeline` drops and recreates its database (`CLEAR_DATABASE=true` sets `CreateNewDatabase`). Data does not survive the next `up` that runs these jobs. [164] [165] [166] Correct text: the volume persists; the schema jobs reset the databases. |
| 3   | docs/web/docker.md:100                     | "Containers auto-exit after completion"                                                          | PARTIAL      | Test and one-shot containers exit. `sqlserver` and `seaweedfs` are long-running and stay up until `down`. [167] [168]                                                                                                                                                                                                  |
| 5   | docs/web/docker.md:242-244                 | "runs both schema migrations ... on every deploy"                                                | PARTIAL      | Both are skipped with `skip_migrate=true` (rollback). [169] Add "unless `skip_migrate=true`".                                                                                                                                                                                                                          |
| 6   | docs/web/docker.md:267-268                 | "`run` builds the image only when `--build` is passed"                                           | UNVERIFIABLE | Depends on Compose pull/build behaviour when the image is absent locally (the services have both `image` and `build`). [170]                                                                                                                                                                                           |
| 7   | docs/web/docker.md:278-279                 | "provided Docker itself starts at boot (`systemctl enable docker`)"                              | PARTIAL      | The Ansible deploy runs the stack in the deploy user's rootless daemon. That daemon needs `loginctl enable-linger` and `systemctl --user enable docker`; the system unit does not start it. [171] [172]                                                                                                                |
| 8   | docs/web/docker.md:284-286                 | "`api` opens its database and S3 connections lazily, per request"                                | PARTIAL      | S3 and request queries are lazy, but the `FeaturedBreweryBackgroundService` hosted service queries the database at startup, with retries and doubling delay. [173] [174]                                                                                                                                               |
| 9   | docs/web/docker.md:340-362                 | "The Ansible playbook performs this sequence for you"                                            | PARTIAL      | The playbook order is: pull, create volumes, start only `sqlserver` and `seaweedfs`, migrate, seed, then start the full stack. It does not run `restart api`. The manual steps start the full stack first. [175] [176]                                                                                                 |
| 10  | docs/web/docker.md:388                     | "That backup holds LLM-generated content (`gpt-6-luna`)"                                         | UNVERIFIABLE | The `.bak` is a binary LFS file. The ethics doc agrees. [177]                                                                                                                                                                                                                                                          |
| 11  | docs/web/docker.md:454 (diagram `C --> W`) | Edge from `pipeline-transform-load` to "web-tests: no depends_on, starts at once"                | INCORRECT    | `web-tests` has no `depends_on`; the edge contradicts its own label. [22] Remove the edge (declare `W` as an unconnected node).                                                                                                                                                                                        |
| 12  | docs/web/docker.md:452-454 (diagram)       | `pipeline-transform-load` leads to api-specs/unit-tests; `seaweedfs` leads to dev api            | PARTIAL      | The edge from `pipeline-transform-load` (C) to the dev `api` is missing; `api` waits for it to complete. [178] Add `C --> API`. (`web` waiting on `api` is also not drawn. [179])                                                                                                                                      |
| 13  | docs/web/docker.md:467-476                 | SQL Server health check example with bare `sqlcmd`                                               | PARTIAL      | The compose files use `/opt/mssql-tools18/bin/sqlcmd ... \|\| exit 1`. [180] Use the full path in the example.                                                                                                                                                                                                         |
| 14  | docs/web/docker.md:382-383                 | "A `DB_PASSWORD` containing `$` is interpolated by Compose; double the character"                | UNVERIFIABLE | Compose interpolation behaviour of env files. The Ansible template single-quotes values, so no doubling applies there. [181]                                                                                                                                                                                           |
| 15  | docs/web/docker.md:193-195                 | "Docker seeds each volume with the ownership the image expects and labels it for SELinux"        | UNVERIFIABLE | Docker engine and host behaviour.                                                                                                                                                                                                                                                                                      |
| 16  | docs/web/docker.md:230-232                 | "The registry is private"; deploy token with `read_registry`                                     | UNVERIFIABLE | GitLab project settings.                                                                                                                                                                                                                                                                                               |
| 17  | docs/web/docker.md:135                     | "`wait` blocks until `api-specs`, `unit-tests`, and `web-tests` have all stopped"                | UNVERIFIABLE | Depends on the installed Docker Compose `wait` behaviour.                                                                                                                                                                                                                                                              |
| 18  | docs/web/docker.md:57-60, 76-79, 421       | SeaweedFS serves ports 8333, 8888, 9333, 23646 (S3, Filer, Master, admin UI)                     | UNVERIFIABLE | The ports are published, but the services inside the unpinned `chrislusf/seaweedfs` image depend on its default command. [182]                                                                                                                                                                                         |
| 19  | docs/web/docker.md:497-500                 | Test data is "typically removed after tests"                                                     | PARTIAL      | `sqlserverdata-test` and `seaweedfsdata-test` are named volumes; they stay until `down -v`. [183] Say "removed by `down -v`".                                                                                                                                                                                          |
| 20  | docs/web/docker.md:523-542                 | Copy `web_sqlserverdata-dev` into the new volume "to keep that data"                             | PARTIAL      | The copy works, but the next `up` of the dev or db stack runs the schema jobs with `CLEAR_DATABASE=true`, which drops and recreates the copied databases. [164] [184] [166] Correct text: start only `sqlserver` (or set `CLEAR_DATABASE=false`) to keep the data.                                                     |
| 21  | docs/web/docker.md:562-563                 | "Compose creates neither one, and `up` fails ... until all three exist"; "Both live under" (570) | PARTIAL      | There are three external volumes, so "neither one" and "Both" are wrong. [185] Use "none of them" and "All three".                                                                                                                                                                                                     |
| 22  | docs/web/docker.md:570-572                 | Volumes live under `/var/lib/docker/volumes`; set `data-root` in `/etc/docker/daemon.json`       | PARTIAL      | True for a system daemon. The Ansible deploy uses a rootless daemon, whose volumes and `daemon.json` are under the deploy user's home. [171] [186]                                                                                                                                                                     |
| 23  | docs/web/docker.md:598                     | `docker compose -f docker-compose.<env>.yaml down`                                               | PARTIAL      | Compose files are in `deploy/compose/`; the command fails from the repository root, unlike every other command in the doc. Use `-f deploy/compose/docker-compose.<env>.yaml` with `--env-file`. [187]                                                                                                                  |
| 24  | docs/web/docker.md:599-607                 | "Pull the new image and start the stack. The existing volume ... is mounted unchanged"           | PARTIAL      | The mount is unchanged, but on dev the schema jobs then drop and recreate the upgraded databases. State this. [164] [165]                                                                                                                                                                                              |
| 25  | docs/web/docker.md:619                     | "All containers are configured via environment variables from `.env` files"                      | PARTIAL      | `mailpit` and `web-tests` have no `env_file`. [188] [22]                                                                                                                                                                                                                                                               |
| 26  | docs/web/docker.md:674-675                 | `docker exec dev-env-sqlserver .../sqlcmd ... -C` ("Run command")                                | PARTIAL      | Without `-it` or `-Q "<query>"`, `sqlcmd` gets no input and runs nothing. [189] Add `-it`, or `-Q "SELECT 1"`.                                                                                                                                                                                                         |
| 27  | docs/web/docker.md:752-754                 | External resource links                                                                          | UNVERIFIABLE | External sites.                                                                                                                                                                                                                                                                                                        |

#### Verified statements

| Location                                                                   | Statement (short quote)                                                                                                                                           |
| -------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| docs/web/docker.md:12-13, 15-18                                            | Document scope; Compose orchestrates the services                                                                                                                 |
| docs/web/docker.md:19-27                                                   | Service list: SQL Server 2025, schema publishers, pipeline (mocked locally, backup restore in prod), loader, API, SSR web, test runners                           |
| docs/web/docker.md:29, 141, 164, 175-178, 247, 279, 389-391, 509, 564, 641 | Internal links and anchors (deployment diagram, testing, ansible, seed backup, ethics, environment variables, in-page anchors)                                    |
| docs/web/docker.md:40, 45-46                                               | Persistent volume, SeaweedFS storage, `CLEAR_DATABASE=true`                                                                                                       |
| docs/web/docker.md:42                                                      | Swagger UI off in Production; OpenAPI document served                                                                                                             |
| docs/web/docker.md:43-44                                                   | Seed data; Mailpit                                                                                                                                                |
| docs/web/docker.md:51-60                                                   | Dev service names, pipeline flags `--mocked --truncate`, ports 1434, 8080/8081, 3000, 8025                                                                        |
| docs/web/docker.md:66, 85, 88                                              | Dev up / down / down -v commands                                                                                                                                  |
| docs/web/docker.md:71-75, 77                                               | URLs for website, Swagger, health, Mailpit, SQL Server; SeaweedFS credential variables                                                                            |
| docs/web/docker.md:97-99, 101                                              | Fresh DB, parallel suites, `./test-results/`, `testnet`                                                                                                           |
| docs/web/docker.md:106-115                                                 | Test service names and descriptions                                                                                                                               |
| docs/web/docker.md:122-133                                                 | Test run, result paths and cleanup commands                                                                                                                       |
| docs/web/docker.md:136-140                                                 | One-shot jobs and `web-tests` can exit early                                                                                                                      |
| docs/web/docker.md:149-161                                                 | Prod logging levels, `/swagger` 404, `/openapi` and `/health`, no clearing, Release builds, health checks, restart, only `web` on 127.0.0.1, `biergarten-prodnet` |
| docs/web/docker.md:162-164                                                 | Seeding is a separate compose file                                                                                                                                |
| docs/web/docker.md:169-172                                                 | Prod service list and port 5656                                                                                                                                   |
| docs/web/docker.md:185-190                                                 | Volume creation, pull and up                                                                                                                                      |
| docs/web/docker.md:199-207                                                 | Which prod files pull which images; bare local names; six-image matrix job; separate transform-load job with LFS bak                                              |
| docs/web/docker.md:209-212                                                 | Tags on `production` push and `v*` tag                                                                                                                            |
| docs/web/docker.md:214-228                                                 | `IMAGE_TAG` default, semver without `v`, local builds, `latest`, `sha-<40 hex>`                                                                                   |
| docs/web/docker.md:235                                                     | `docker login` command                                                                                                                                            |
| docs/web/docker.md:240-242                                                 | Ansible logs in with Vault token, needs `image_tag`, templates `.env.prod`                                                                                        |
| docs/web/docker.md:244-246                                                 | First deploy creates volumes and seeds with `biergarten_init` and `confirm_seed`                                                                                  |
| docs/web/docker.md:252-265, 270-272                                        | Migrate jobs: separate file, external network, `CLEAR_DATABASE=false`, order, commands, sqlpackage diff                                                           |
| docs/web/docker.md:276-283                                                 | `unless-stopped` on four services; migrate/seed outside the stack                                                                                                 |
| docs/web/docker.md:290-298                                                 | Four health probes, 30s start period, 12 retries, 60s grace period                                                                                                |
| docs/web/docker.md:304-305                                                 | `up -d --wait` and `ps`                                                                                                                                           |
| docs/web/docker.md:310-336                                                 | Seed: restore bak, avatar upload, `Load.*`, shared volume, UID 10001, project name, network, `--rm`, no cross-project health checks                               |
| docs/web/docker.md:344-379                                                 | Manual command sequence, reset commands, `sa` password note, load rollback, uploads survive                                                                       |
| docs/web/docker.md:394-404                                                 | `AiDisclosureDialog` path, root render, SSR, dismissal per page load, pairing with seed job                                                                       |
| docs/web/docker.md:408-437                                                 | db stack purpose, service list, optional mailpit profile, port default 1434, `.env.dev`, commands                                                                 |
| docs/web/docker.md:441, 445-451                                            | Dependency diagram: schema, pipeline, loader edges                                                                                                                |
| docs/web/docker.md:457-465                                                 | `pipeline` and `api` wait for `seaweedfs` started; prod chain                                                                                                     |
| docs/web/docker.md:480-485                                                 | `api` depends on loader completion (excerpt)                                                                                                                      |
| docs/web/docker.md:495, 499-500, 504-507                                   | Volume names; prod volumes external and survive `down -v`                                                                                                         |
| docs/web/docker.md:513-523                                                 | Top-level `name:` per file, project table, old `web/` project name                                                                                                |
| docs/web/docker.md:538-542                                                 | Copied database keeps old `sa` password; `generate-env.sh` randomises                                                                                             |
| docs/web/docker.md:548-560                                                 | Test results mount; external prod volumes                                                                                                                         |
| docs/web/docker.md:564-568                                                 | External volumes keep literal names                                                                                                                               |
| docs/web/docker.md:574-589                                                 | Database and object storage backup commands                                                                                                                       |
| docs/web/docker.md:593-595, 597, 603-607                                   | Pinned image `2025-CU10-ubuntu-24.04`, in-place upgrade, backup, log check, recreate with `down -v`                                                               |
| docs/web/docker.md:611-615                                                 | Three bridge networks                                                                                                                                             |
| docs/web/docker.md:621-638                                                 | `env_file` and API environment excerpt                                                                                                                            |
| docs/web/docker.md:649-717                                                 | View, log, exec shell, restart, build and clean-up commands (except line 675)                                                                                     |
| docs/web/docker.md:724-748                                                 | Multi-stage build, props and csproj copy before restore, `COPY --parents`, syntax line, SDK and ASP.NET 10.0 images                                               |

### docs/web/diagrams/deployment.md

Summary: 11 statements checked; 0 incorrect, 1 stale, 1 partial, 1 unverifiable.

#### Issues

| #   | Location                              | Statement (short quote)                                                                               | Verdict      | Evidence and fix                                                                                                                                                                                                                                                    |
| --- | ------------------------------------- | ----------------------------------------------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/deployment.md:33-34 | "a reverse proxy (outside this repo) is the only way in"                                              | STALE        | The repo holds an nginx vhost role and playbook. It is a reference copy; the live config is in `ansible-project`. [190] [191] [192] Correct text: "a reverse proxy (live config in `ansible-project`; reference vhost in `deploy/ansible/roles/biergarten_nginx`)". |
| 2   | docs/web/diagrams/deployment.md:8-10  | "Solid arrows are real container traffic; dashed arrows are `depends_on` startup gating with no data" | PARTIAL      | `dev.mmd` draws `DevAPI-->>DevMailpit` dashed, but it is SMTP traffic and `api` has no `depends_on` on `mailpit`. [193] [178]                                                                                                                                       |
| 3   | docs/web/diagrams/deployment.md:57    | "`.trx` results: readable by Visual Studio and Azure DevOps"                                          | UNVERIFIABLE | External tools.                                                                                                                                                                                                                                                     |

#### Verified statements

| Location                              | Statement (short quote)                                                                                |
| ------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| docs/web/diagrams/deployment.md:2-7   | Title, five diagrams: dev, test, prod service, prod topology, database-only                            |
| docs/web/diagrams/deployment.md:12-46 | Section headings, compose file names and `.mmd` includes (files exist)                                 |
| docs/web/diagrams/deployment.md:32-36 | Only `web` publishes a port on 127.0.0.1; `api`, `sqlserver`, `seaweedfs` on `prodnet` unpublished     |
| docs/web/diagrams/deployment.md:52    | Dev network, DNS names, volumes, startup order                                                         |
| docs/web/diagrams/deployment.md:53    | Test network, fresh DB, ephemeral volumes, three test containers and their ordering, results           |
| docs/web/diagrams/deployment.md:54    | Prod network name, three external volumes, `/keys`, startup order, only `web` published, run-once jobs |
| docs/web/diagrams/deployment.md:55    | db stack: same volumes and images, no `api`/`web`, `mail` profile, `SQLSERVER_HOST_PORT` 1434          |
| docs/web/diagrams/deployment.md:56    | `unit-tests` Dockerfile, `Biergarten.slnx`, both test projects, Moq, no database                       |

### docs/web/diagrams/deployment/db-only.mmd

Summary: 4 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                    | Statement (short quote)                                               | Verdict | Evidence and fix                                                                                                                                                               |
| --- | ------------------------------------------- | --------------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | docs/web/diagrams/deployment/db-only.mmd:20 | Pipeline generator touches `seaweedfs` only as `depends_on (started)` | PARTIAL | The mocked generator also uploads user avatars to object storage; the solid traffic arrow is missing. [194] [195] Add `DbOnlyPipeline->>DbOnlySeaweedFS: Upload user avatars`. |

#### Verified statements

| Location                                       | Statement (short quote)                                            |
| ---------------------------------------------- | ------------------------------------------------------------------ |
| docs/web/diagrams/deployment/db-only.mmd:2-10  | Box name, eight participants, port 1434, mailpit profile and ports |
| docs/web/diagrams/deployment/db-only.mmd:13-19 | Schema, Load schema, pipeline schema edges                         |
| docs/web/diagrams/deployment/db-only.mmd:21-24 | Generation, loader dependencies, `Load.*` in one transaction       |

### docs/web/diagrams/deployment/dev.mmd

Summary: 6 statements checked; 0 incorrect, 0 stale, 4 partial, 0 unverifiable.

#### Issues

| #   | Location                                  | Statement (short quote)                                               | Verdict | Evidence and fix                                                                                                                                                       |
| --- | ----------------------------------------- | --------------------------------------------------------------------- | ------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/deployment/dev.mmd:4-13 | Development environment participants                                  | PARTIAL | The `web` service (port 3000, waits for `api`, calls `http://api:8080`) is missing. [196] Add the participant and its edges.                                           |
| 2   | docs/web/diagrams/deployment/dev.mmd:24   | Pipeline generator touches `seaweedfs` only as `depends_on (started)` | PARTIAL | The mocked generator also uploads user avatars to object storage; the solid traffic arrow is missing. [194] [195] Add `DevPipeline->>DevSeaweed: Upload user avatars`. |
| 3   | docs/web/diagrams/deployment/dev.mmd:32   | `DevAPI-->>DevMailpit: SMTP_HOST/PORT` (dashed)                       | PARTIAL | This is real SMTP traffic, not `depends_on`; use a solid arrow. [178]                                                                                                  |
| 4   | docs/web/diagrams/deployment/dev.mmd:30   | `DevAPI` to `DevSeaweed` shown only as `depends_on`                   | PARTIAL | The API also stores and reads photos there (`prod.mmd` draws this). [197] Add a solid arrow.                                                                           |

#### Verified statements

| Location                                                  | Statement (short quote)                                                                     |
| --------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| docs/web/diagrams/deployment/dev.mmd:5-13                 | Service names, SQL Server 2025 on 1434, API 8080 (8081 published, unused), Mailpit ports    |
| docs/web/diagrams/deployment/dev.mmd:16-23, 25-29, 31, 33 | `compose up`, depends_on conditions, publish, generation, load, API connect, localhost:8080 |

### docs/web/diagrams/deployment/prod-topology.mmd

Summary: 3 statements checked; 0 incorrect, 1 stale, 0 partial, 0 unverifiable.

#### Issues

| #   | Location                                         | Statement (short quote)                                       | Verdict | Evidence and fix                                                                                                                     |
| --- | ------------------------------------------------ | ------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | docs/web/diagrams/deployment/prod-topology.mmd:5 | "Reverse proxy (nginx/Caddy/Traefik — not part of this repo)" | STALE   | An nginx reference vhost is in the repo; the live config is external. [190] [191] Label it "nginx (live config in ansible-project)". |

#### Verified statements

| Location                                             | Statement (short quote)                                                                  |
| ---------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| docs/web/diagrams/deployment/prod-topology.mmd:1-13  | `prodnet` name; `web` 5656, `api` 8080, `sqlserver`, `seaweedfs` 8333, unpublished ports |
| docs/web/diagrams/deployment/prod-topology.mmd:15-19 | Internet to proxy to web to api to database and S3 edges                                 |

### docs/web/diagrams/deployment/prod.mmd

Summary: 3 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                   | Statement (short quote)   | Verdict | Evidence and fix                                                                                                                                |
| --- | ------------------------------------------ | ------------------------- | ------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/deployment/prod.mmd:6-12 | Production traffic arrows | PARTIAL | The solid `web` to `api` arrow (`API_BASE_URL=http://api:8080`) is missing; only the `depends_on` edge is drawn. [198] Add `ProdWeb->>ProdAPI`. |

#### Verified statements

| Location                                   | Statement (short quote)                                              |
| ------------------------------------------ | -------------------------------------------------------------------- |
| docs/web/diagrams/deployment/prod.mmd:1-7  | Four participants, ports and unpublished status                      |
| docs/web/diagrams/deployment/prod.mmd:9-13 | Health-gated `depends_on` edges, API to DB and S3, run-once job note |

### docs/web/diagrams/deployment/test.mmd

Summary: 4 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                 | Statement (short quote)                                               | Verdict | Evidence and fix                                                                                                                                                           |
| --- | ---------------------------------------- | --------------------------------------------------------------------- | ------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/diagrams/deployment/test.mmd:23 | Pipeline generator touches `seaweedfs` only as `depends_on (started)` | PARTIAL | The mocked generator also uploads user avatars to object storage; the solid traffic arrow is missing. [194] [195] Add `TestPipeline->>TestSeaweedFS: Upload user avatars`. |

#### Verified statements

| Location                                           | Statement (short quote)                                                                                     |
| -------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| docs/web/diagrams/deployment/test.mmd:2-14         | Participants: services, Specs (Reqnroll + xUnit), unit-tests (Moq, both projects), web-tests, results mount |
| docs/web/diagrams/deployment/test.mmd:16-22, 24-27 | Schema, generation and load edges                                                                           |
| docs/web/diagrams/deployment/test.mmd:29-38        | Parallel Specs, unit-tests and web-tests; dependencies and TRX export                                       |

### docs/web/testing.md

Summary: 165 statements checked; 3 incorrect, 0 stale, 11 partial, 4 unverifiable.

#### Issues

| #   | Location                | Statement (short quote)                                                                       | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                                                                  |
| --- | ----------------------- | --------------------------------------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/testing.md:18  | Overview table: "multi-layered testing approach across backend and frontend" lists the suites | PARTIAL      | The table omits `apps/pipeline/tests/Biergarten.Pipeline.Tests` [199] and its CI job [200]. Fix: add a `Biergarten.Pipeline.Tests` row.                                                                                                                                                                                                           |
| 2   | docs/web/testing.md:29  | "To run all tests, use Docker Compose"; "Executes all test suites in parallel" (also :43)     | INCORRECT    | The compose stack runs `api-specs`, `unit-tests` and `web-tests` only. The `unit-tests` loop globs `apps/api/tests` and `libs/tests`, so `Biergarten.Pipeline.Tests` does not run [201]. The `pipeline-tests` job runs that project [202]. Fix: "To run the API, library and web tests ... The pipeline tests run separately (`pipeline-tests`)." |
| 3   | docs/web/testing.md:95  | "Or run all of them at once via the solution"                                                 | INCORRECT    | The command is a shell loop over project globs and does not use `Biergarten.slnx` [203] [201]. Fix: "Or run all of them with a loop:".                                                                                                                                                                                                            |
| 4   | docs/web/testing.md:129 | "Environment variables set (DB connection, JWT secret)"                                       | PARTIAL      | There are three required secrets: `ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET`, `CONFIRMATION_TOKEN_SECRET` [204]. Fix: "(DB connection, the three token secrets)".                                                                                                                                                                              |
| 5   | docs/web/testing.md:159 | "`npx vitest --project storybook --browser.headless=false --ui`" (Vitest's own UI)            | PARTIAL      | `--ui` needs `@vitest/ui`. It is only an optional peer of `vitest` and is not a dependency of the web app [205] [206]. Fix: add `@vitest/ui` to the dev dependencies, or say that it must be installed first.                                                                                                                                     |
| 6   | docs/web/testing.md:163 | "The default (`headless: true`) is set in `apps/web/vite.config.ts`" (for both suites, :148)  | PARTIAL      | That setting applies to the Vitest project only [207]. The Playwright suite has its own config with no `headless` key, so it uses the Playwright default [208]. Fix: name the Vitest suite, and say Playwright is headless by default.                                                                                                            |
| 7   | docs/web/testing.md:253 | "every run now writes a Cobertura XML report alongside its `.trx` file"                       | PARTIAL      | Only the container and CI invocations pass the coverage flags [201] [209]. The local commands in this doc (:91-96, :122) pass none, and no project setting adds them [210]. Fix: "every container and CI run writes ...".                                                                                                                         |
| 8   | docs/web/testing.md:282 | "Java 11 or later is required"                                                                | UNVERIFIABLE | The script sets no Java version check; the requirement depends on the external Saxon-HE [211].                                                                                                                                                                                                                                                    |
| 9   | docs/web/testing.md:318 | "AwesomeAssertions ... forked from FluentAssertions after its license change" (:315)          | UNVERIFIABLE | External library history; the repository records only the package and version [212].                                                                                                                                                                                                                                                              |
| 10  | docs/web/testing.md:374 | "**Example Feature**" (User Registration Gherkin, :374-385)                                   | PARTIAL      | No step in the specs matches "I have valid registration details", "I register a new account" or "my account should be created". The real scenario uses other steps [213]. Fix: import or copy the real scenario.                                                                                                                                  |
| 11  | docs/web/testing.md:404 | Link "[Domain rules](domain-leakage.md)"                                                      | PARTIAL      | The target file exists, but the docs site has no `.md` link rewrite [214], so the rendered page points to `/web/testing/domain-leakage.md`. Fix: `../domain-leakage/`.                                                                                                                                                                            |
| 12  | docs/web/testing.md:485 | "Integration test example (Reqnroll)" (:485-491)                                              | PARTIAL      | No step matches "a registered user with username", "I POST to" or "the response status should be". The route exists, but the real login scenario reads differently [215]. Fix: use the real scenario.                                                                                                                                             |
| 13  | docs/web/testing.md:497 | "The jobs use the same test Docker Compose configuration as local runs"                       | PARTIAL      | `backend-tests` and `frontend-tests` use compose. `pipeline-tests` starts its own SQL Server with `docker run` and runs `dotnet test` in an SDK container [216]. Fix: "The backend and frontend jobs use ...".                                                                                                                                    |
| 14  | docs/web/testing.md:503 | "See Branch strategy for all pipeline events"                                                 | PARTIAL      | The linked table omits two events that create pipelines: a push to the `docs` branch and a web-started pipeline [217] [218] [219]. Fix: add both rows to `docs/web/branching.md`, or drop "all".                                                                                                                                                  |
| 15  | docs/web/testing.md:523 | "**Pipelines must succeed** is on"                                                            | UNVERIFIABLE | GitLab project setting, not in the repository. The comment in [220] relies on it.                                                                                                                                                                                                                                                                 |
| 16  | docs/web/testing.md:526 | "each of these jobs starts a SQL Server"                                                      | INCORRECT    | `frontend-tests` builds and runs `web-tests` only [221], and `web-tests` has no `depends_on` [22]. Only `backend-tests` and `pipeline-tests` start SQL Server. Fix: "`backend-tests` and `pipeline-tests` each start a SQL Server."                                                                                                               |
| 17  | docs/web/testing.md:537 | "The runner host also runs production"                                                        | UNVERIFIABLE | Runtime infrastructure fact; a script comment states it [222].                                                                                                                                                                                                                                                                                    |
| 18  | docs/web/testing.md:590 | "a fresh `.env.test` generates a new one each run"                                            | PARTIAL      | The password changes only when `generate-env.sh` runs [223], and the doc tells the reader to run it once per checkout (:33). CI runs it in every job [224]. Fix: "while a newly generated `.env.test` has a new password".                                                                                                                        |

#### Verified statements

| Location                    | Statement (short quote)                                                                                                                                        |
| --------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| docs/web/testing.md:1-11    | Front matter title and description                                                                                                                             |
| docs/web/testing.md:22-23   | `Biergarten.Api.Specs` is Reqnroll BDD against a live seeded database; `Biergarten.Api.Features.Tests` has the six slice folders and uses Moq with no database |
| docs/web/testing.md:24-25   | Storybook Vitest project and Storybook Playwright suite                                                                                                        |
| docs/web/testing.md:33-36   | `generate-env.sh` argument, `.env.test` git-ignored, `up -d` and `wait` commands and service names                                                             |
| docs/web/testing.md:40-46   | Starts SQL Server, publishes schema, seeds data, exports to `./test-results/`, returns when the three test containers exit; `web-tests` needs no database      |
| docs/web/testing.md:48-54   | `wait` behaviour; long-running and one-shot service names                                                                                                      |
| docs/web/testing.md:58-70   | Results directory and four result file paths                                                                                                                   |
| docs/web/testing.md:77      | `down -v` removes containers and volumes                                                                                                                       |
| docs/web/testing.md:86-93   | One unit test project, per-slice folders, `Common/`, `Biergarten.Storage.Tests`, `dotnet test` commands and namespace filter                                   |
| docs/web/testing.md:101     | Unit tests need no database                                                                                                                                    |
| docs/web/testing.md:107-109 | `npm run test:storybook`                                                                                                                                       |
| docs/web/testing.md:114-116 | Shared stories covered; Vitest browser mode                                                                                                                    |
| docs/web/testing.md:122-128 | Specs command; SQL Server running, migrated and seeded                                                                                                         |
| docs/web/testing.md:134-144 | `test:storybook:playwright`; server start or reuse from `playwright.storybook.config.ts`                                                                       |
| docs/web/testing.md:148-157 | Headless default; `--headed`, `--ui` for Playwright; Vitest headed command                                                                                     |
| docs/web/testing.md:171-183 | Users coverage items, account deletion behaviour, `UserFollow.feature` including follow cleanup                                                                |
| docs/web/testing.md:187-191 | Beers coverage items and `Beers.feature`, `BeerSocial.feature`                                                                                                 |
| docs/web/testing.md:195-203 | Breweries coverage items, background service behaviour, `FeatureBreweryCommand`, selection strategies, `FeaturedBrewery.feature` and route                     |
| docs/web/testing.md:207-210 | Emails coverage items                                                                                                                                          |
| docs/web/testing.md:214-216 | Locations coverage items                                                                                                                                       |
| docs/web/testing.md:220-223 | PhotoUpload coverage items                                                                                                                                     |
| docs/web/testing.md:227-229 | Storage retry coverage                                                                                                                                         |
| docs/web/testing.md:233-237 | Frontend UI coverage items                                                                                                                                     |
| docs/web/testing.md:241-242 | Planned: password reset and route integration coverage are still absent                                                                                        |
| docs/web/testing.md:246-250 | Microsoft CodeCoverage extension on Microsoft.Testing.Platform; `global.json`; `coverlet.collector` is VSTest only                                             |
| docs/web/testing.md:255-260 | Cobertura paths; uploaded in the `test-results` artifact                                                                                                       |
| docs/web/testing.md:266-275 | `backend-tests` job, XSLT 3.0 stylesheet, script names, `coverage.md` artifact, coverage report, report sections, 50% default and "(low)"                      |
| docs/web/testing.md:279-284 | Local render command, `COVERAGE_THRESHOLD`, Saxon-HE download and checksum                                                                                     |
| docs/web/testing.md:293-305 | Four backend test projects on `xunit.v3`, `OutputType=Exe`, `global.json` runner, TrxReport flags                                                              |
| docs/web/testing.md:309-311 | Reqnroll use                                                                                                                                                   |
| docs/web/testing.md:317-319 | Assertion library, central version, used by all test projects                                                                                                  |
| docs/web/testing.md:323-325 | Moq use                                                                                                                                                        |
| docs/web/testing.md:332-369 | `Biergarten.Api.Specs` tree: 14 features, 11 step files, Persistence, Registration, Mocks, `TestApiFactory` and their comments                                 |
| docs/web/testing.md:389-403 | `SliceBoundaryTests` rules and allowed dependencies, NetArchTest IL limit, `ContractBoundaryTests`, `ExceptionBoundaryTests`                                   |
| docs/web/testing.md:409-442 | `Users/` test tree and comments                                                                                                                                |
| docs/web/testing.md:444-455 | Folder shape of the other slices, `Notifications/`, `Services/`, `Templates/`, `Controllers/`, `Dtos/`, `Architecture/`, `Common/`                             |
| docs/web/testing.md:462-480 | `LoginHandlerTests` example: class, method and constructor names                                                                                               |
| docs/web/testing.md:495-496 | CI entry files; test jobs run on `development` and merge requests                                                                                              |
| docs/web/testing.md:500-502 | `rules:changes`, all jobs on `development`, none on `production`                                                                                               |
| docs/web/testing.md:506-517 | `backend-tests`, `frontend-tests`, `pipeline-tests` services and trigger paths                                                                                 |
| docs/web/testing.md:518-522 | Shared inputs, job scripts, no inline shell, no gate job                                                                                                       |
| docs/web/testing.md:525,528 | Shared `resource_group: compose-test-env`; jobs run one at a time                                                                                              |
| docs/web/testing.md:530-539 | Prune script behaviour, 72 hours, buildx builder, no volume or tagged image prune, `docker rm -v`                                                              |
| docs/web/testing.md:541-550 | Compose jobs build and wait only on their services; command block                                                                                              |
| docs/web/testing.md:552-567 | Exit code check, artifact kept, `up -d` + `wait`, exit codes                                                                                                   |
| docs/web/testing.md:569-579 | `web-tests` container, Docker Guide link, `frontend-tests` job, local commands                                                                                 |
| docs/web/testing.md:583-589 | Reproduction statement; fixed container names, volume names, project name                                                                                      |
| docs/web/testing.md:595     | Cleanup command                                                                                                                                                |
| docs/web/testing.md:602-606 | `ps` command                                                                                                                                                   |
| docs/web/testing.md:610-615 | No host ports in the test stack; 1434 in dev and db stacks; `SQLSERVER_HOST_PORT`                                                                              |
| docs/web/testing.md:619-629 | `down -v` and `logs` commands                                                                                                                                  |

### docs/web/branching.md

Summary: 42 statements checked; 0 incorrect, 0 stale, 0 partial, 4 unverifiable.

#### Issues

| #   | Location                 | Statement (short quote)                                                                          | Verdict      | Evidence and fix                                                                                                                                     |
| --- | ------------------------ | ------------------------------------------------------------------------------------------------ | ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/web/branching.md:18 | Merge method column; "Squash, then fast-forward" (also :43, :114-118 rows except default branch) | UNVERIFIABLE | GitLab project and branch protection settings are outside the repository. The linear history with `(!N)` subjects on `development` agrees with them. |
| 2   | docs/web/branching.md:22 | "Nobody pushes directly to `development` or `production`"                                        | UNVERIFIABLE | Depends on GitLab branch protection.                                                                                                                 |
| 3   | docs/web/branching.md:59 | "`glab mr create` has no option to turn squash off, and the project turns squash on by default"  | UNVERIFIABLE | External CLI behaviour and a project setting.                                                                                                        |
| 4   | docs/web/branching.md:99 | "GitLab has no setting that limits which branch can target another"                              | UNVERIFIABLE | External product behaviour; the job comment states it [225].                                                                                         |

#### Verified statements

| Location                      | Statement (short quote)                                                                                       |
| ----------------------------- | ------------------------------------------------------------------------------------------------------------- |
| docs/web/branching.md:1-10    | Front matter                                                                                                  |
| docs/web/branching.md:12-14   | Two long-lived branches; work goes to `development`, only `development` to `production`                       |
| docs/web/branching.md:18-20   | Branch purposes, sources; CI publishes `production` images; `development` is the default branch               |
| docs/web/branching.md:27-42   | Steps and git commands; one commit per MR with `<MR title> (!N)`                                              |
| docs/web/branching.md:44      | Rebase before merge when `development` moved                                                                  |
| docs/web/branching.md:48-58   | Release MR `glab api` command and its options                                                                 |
| docs/web/branching.md:61-77   | Squash and delete-source rules; fast-forward result; `production` is an ancestor of `development`; fixes path |
| docs/web/branching.md:83-84   | Jobs for MRs into `development` and `production`                                                              |
| docs/web/branching.md:85      | All test suites on push to `development`                                                                      |
| docs/web/branching.md:86      | `publish` with `sha-<commit>`, `docs-pages`, manual `deploy-production`, Ansible anchor                       |
| docs/web/branching.md:87      | `publish` on `v*` tags with version and `latest`                                                              |
| docs/web/branching.md:89-91   | No tests on `production` push; release MR pipeline tests the commit                                           |
| docs/web/branching.md:93-95   | Testing and Docker links and anchors                                                                          |
| docs/web/branching.md:100-108 | `branch-policy` job file, triggers, three failure conditions, squash read at pipeline start                   |
| docs/web/branching.md:114     | Default branch is `development` (matches `origin/HEAD`)                                                       |

### docs/web/ansible.md

Summary: 97 statements checked; 0 incorrect, 3 stale, 7 partial, 13 unverifiable.

#### Issues

| #   | Location                      | Statement (short quote)                                                                                                                  | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| --- | ----------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | docs/web/ansible.md:4         | lastUpdated: 2026-12-14                                                                                                                  | STALE        | The doc changed on 2026-12-20. [226] [227] Fix: update `lastUpdated` to the date of the latest content change.                                                                                                                                                                                                                                                                                                                                                                 |
| 2   | docs/web/ansible.md:193       | `inventory.ini`: Host, port, user, key ... Copy from `inventory.ini.example`                                                             | PARTIAL      | The example sets host, port and user. It sets no key. [228] Fix: "Host, port, user" (add a key with `ansible_ssh_private_key_file` or `--private-key`).                                                                                                                                                                                                                                                                                                                        |
| 3   | docs/web/ansible.md:235       | Mirrors `deploy/compose/.env.example`                                                                                                    | STALE        | The template has three `FEATURED_BREWERY_*` variables that `biergarten_env` does not have, so `.env.prod` gets the compose defaults (`Random`, `7`, `5`). [229] [230] [231] [232] Fix: "Holds the `.env.example` settings, except `DB_CONNECTION_STRING` and `FEATURED_BREWERY_*`; Compose supplies the featured brewery defaults."                                                                                                                                            |
| 4   | docs/web/ansible.md:238       | The host proxy must route that URL to `seaweedfs:8333`. The `seaweedfs` service publishes no host port.                                  | PARTIAL      | The second sentence is correct. A proxy on the host cannot use the compose name `seaweedfs:8333`: the service has no `ports` entry and is only on the bridge network, and Docker is rootless. The only published port is `web` on `127.0.0.1:5656`. The repository gives no path that satisfies this requirement. [233] [234] [235] Fix: publish `127.0.0.1:8333:8333` on `seaweedfs` and document the proxy to `127.0.0.1:8333`, or state that the route is not yet provided. |
| 5   | docs/web/ansible.md:246       | Values must not contain a single quote or newline (preflight checks).                                                                    | PARTIAL      | Preflight checks only the `biergarten_env` values. It does not check `vault_registry_username` or `vault_registry_token`. [236] Fix: "Values that go into `.env.prod` must not contain ...".                                                                                                                                                                                                                                                                                   |
| 6   | docs/web/ansible.md:347       | `dataprotection-prod` holds the ... key ring (`/keys` in `api`). Auth cookies and tokens survive restarts.                               | PARTIAL      | The volume and path are correct. The key ring does not protect auth cookies or tokens. The `web` session cookie is signed with `SESSION_SECRET`. Account tokens are JWTs signed with the `*_TOKEN_SECRET` values, and the Identity DataProtection token providers are not registered. [237] [238] [239] Fix: "`dataprotection-prod` keeps the ASP.NET DataProtection key ring across restarts. Auth cookies and tokens depend on the secrets in `.env.prod`."                  |
| 7   | docs/web/ansible.md:348       | Images built before the `/keys` directory was added lack it. Deploy a `sha-` tag built from this change.                                 | PARTIAL      | `/keys` came with the first Ansible commit, before the registry moved to GitLab, so each image that this pipeline publishes has it. "This change" has no referent. [240] [192] [241] Fix: delete the bullet.                                                                                                                                                                                                                                                                   |
| 8   | docs/web/ansible.md:373-375   | Images were renamed in #769 ... tags from before the rename exist only under the old names ... check out a commit from before the rename | PARTIAL      | The rename is correct. It came before the move to the GitLab registry, so a checkout from before the rename pulls from `ghcr.io`. The text does not say this. The recipe works only if the `ghcr.io` images and login still work (external). [242] [241] [20] Fix: state that those tags are on `ghcr.io`, or remove the recipe.                                                                                                                                               |
| 9   | docs/web/ansible.md:408       | With `biergarten_nginx_manage_cert`, one run issues the certificate and renders the 443 block.                                           | PARTIAL      | The role writes the vhost, then runs certbot, and runs the reload handler only after that (`flush_handlers`). At certbot time nginx has not loaded the new ACME location, so on a host without that vhost the webroot challenge can fail. [243] [244] [245] Found by code reading, not run. Fix: add `flush_handlers` before the certbot task, or qualify the sentence.                                                                                                        |
| 10  | docs/web/ansible.md:416       | `Check docker` fails and `journalctl -u docker` shows `IPv4 forwarding is disabled`                                                      | STALE        | `Check docker` runs as `ansible_user` without `become`, against the rootless daemon. `journalctl -u docker` shows the system daemon. The entry dates from before the rootless deploy. [246] [247] [248] [249] Fix: use `journalctl --user -u docker` in a `machinectl shell` session, or say that the system daemon fails to start during host preparation.                                                                                                                    |
| 11  | docs/web/ansible.md:29        | The host playbooks cover every requirement except the host key.                                                                          | UNVERIFIABLE | The playbooks are in the separate `ansible-project` repository.                                                                                                                                                                                                                                                                                                                                                                                                                |
| 12  | docs/web/ansible.md:45, 55-64 | `ansible-project` user file, playbook command, port 1997, Docker, rootless daemon, fingerprints, key rotation                            | UNVERIFIABLE | Behaviour of the external `ansible-project` repository.                                                                                                                                                                                                                                                                                                                                                                                                                        |
| 13  | docs/web/ansible.md:70-119    | Manual host steps: `useradd` adds subuid lines, `--force`, `linger`, `machinectl`, SELinux labels                                        | UNVERIFIABLE | Behaviour of the host OS and Docker tools.                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| 14  | docs/web/ansible.md:162, 167  | Maintainer role or higher; `glab api` variable path with environment scope filter                                                        | UNVERIFIABLE | GitLab permissions and API.                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| 15  | docs/web/ansible.md:279       | The job records a deployment in **Operate > Environments**                                                                               | UNVERIFIABLE | GitLab UI. The job sets `environment: production`. [250]                                                                                                                                                                                                                                                                                                                                                                                                                       |
| 16  | docs/web/ansible.md:286-288   | Set variables as File, Protected, scope `production`; protect the branch                                                                 | UNVERIFIABLE | GitLab project settings. [251]                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| 17  | docs/web/ansible.md:381-382   | `ansible-project` sets up the shared VPS and owns the live nginx config                                                                  | UNVERIFIABLE | External repository.                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| 18  | docs/web/ansible.md:386-388   | Table of `ansible-project` paths, certificate name, upstream and redirect                                                                | UNVERIFIABLE | External repository.                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| 19  | docs/web/ansible.md:392-397   | Provision changes: SSH 1997, NAT, `127.0.0.1` binding, `AllowUsers`, restricted key, `app_ports`                                         | UNVERIFIABLE | External repository and host state.                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| 20  | docs/web/ansible.md:404-405   | Vhost is a copy of the live one; `ansible-project` owns the live config and SAN certificate                                              | UNVERIFIABLE | External. The role comments say the same. [252]                                                                                                                                                                                                                                                                                                                                                                                                                                |
| 21  | docs/web/ansible.md:410       | nginx needs SELinux permission for the upstream port                                                                                     | UNVERIFIABLE | Host SELinux policy.                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| 22  | docs/web/ansible.md:419       | A changed `vault_db_password` leaves the existing `sa` password                                                                          | UNVERIFIABLE | SQL Server container runtime behaviour.                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| 23  | docs/web/ansible.md:420       | `docker compose run` takes no `--no-build` on older Compose                                                                              | UNVERIFIABLE | Depends on the Compose version on the host. The tasks do omit it.                                                                                                                                                                                                                                                                                                                                                                                                              |

#### Verified statements

| Location                         | Statement (short quote)                                                                   |
| -------------------------------- | ----------------------------------------------------------------------------------------- |
| docs/web/ansible.md:12           | Notes on `deploy/ansible/`                                                                |
| docs/web/ansible.md:22           | Docker and Compose required; preflight runs `docker version` and `docker compose version` |
| docs/web/ansible.md:23           | `net.ipv4.ip_forward = 1` requirement                                                     |
| docs/web/ansible.md:24-25        | `ansible_user` is `biergarten-deploy` with an SSH key; rootless Docker, no `become`       |
| docs/web/ansible.md:26-27        | Python 3 on host; CI uses `StrictHostKeyChecking=yes`                                     |
| docs/web/ansible.md:30           | Links to host playbooks and manual steps resolve                                          |
| docs/web/ansible.md:34-41        | CI key command; private key goes in `DEPLOY_SSH_PRIVATE_KEY`                              |
| docs/web/ansible.md:123-133      | Host key is recorded by hand into `DEPLOY_SSH_KNOWN_HOSTS`                                |
| docs/web/ansible.md:137-142      | Verify command and `name=rootless` expectation                                            |
| docs/web/ansible.md:146-151      | Setup commands and file names                                                             |
| docs/web/ansible.md:154-155      | Edit inventory and vault                                                                  |
| docs/web/ansible.md:156          | `vault_smtp_host`, `vault_seaweedfs_public_url`; other `SMTP_*` values                    |
| docs/web/ansible.md:157          | `--ask-vault-pass` for an encrypted vault                                                 |
| docs/web/ansible.md:161, 164-173 | `DEPLOY_INVENTORY`, `DEPLOY_VAULT_YML`; script prints no values                           |
| docs/web/ansible.md:175-178      | `umask 077`; files gitignored; `--ask-vault-pass`, `--private-key`                        |
| docs/web/ansible.md:182-183      | Deploys prod compose with images published by `.gitlab/ci/publish.yml`                    |
| docs/web/ansible.md:184-185      | `docker` CLI only; `ansible.builtin` only; no collections                                 |
| docs/web/ansible.md:186          | `ansible.cfg` sets inventory, `roles_path`, pipelining                                    |
| docs/web/ansible.md:192          | `ansible.cfg` row                                                                         |
| docs/web/ansible.md:194-195      | `vars.yml` and `vault.yml` rows                                                           |
| docs/web/ansible.md:196-198      | Three playbook rows                                                                       |
| docs/web/ansible.md:199-200      | Two role rows                                                                             |
| docs/web/ansible.md:208          | `image_tag` required, accepted forms                                                      |
| docs/web/ansible.md:209-212      | `biergarten_init`, `confirm_seed`, `skip_migrate`, `confirm_wipe` defaults and meaning    |
| docs/web/ansible.md:216-218      | Role default flags                                                                        |
| docs/web/ansible.md:219-221      | Health URL, wait timeout 300, tag pattern                                                 |
| docs/web/ansible.md:225-227      | Deploy directory                                                                          |
| docs/web/ansible.md:228          | Three compose files                                                                       |
| docs/web/ansible.md:229          | Three volume names                                                                        |
| docs/web/ansible.md:230          | `container_registry`                                                                      |
| docs/web/ansible.md:234          | `env.prod.j2` renders `.env.prod`                                                         |
| docs/web/ansible.md:236          | SMTP host and public URL come from vault; preflight fails when empty                      |
| docs/web/ansible.md:237          | Download URLs are signed against the public URL                                           |
| docs/web/ansible.md:242-245      | Vault secret names                                                                        |
| docs/web/ansible.md:247          | `openssl rand -base64 32`                                                                 |
| docs/web/ansible.md:251-254      | Deploy commands                                                                           |
| docs/web/ansible.md:258-261      | Tags per source                                                                           |
| docs/web/ansible.md:265-267      | `deploy-production` job, manual, after publish, `sha-<commit>`                            |
| docs/web/ansible.md:269-271      | Pipeline flow diagram                                                                     |
| docs/web/ansible.md:273          | Controller image with pinned `ansible-core`                                               |
| docs/web/ansible.md:274          | Writes inventory, vault, `.ssh_key`; cleanup in `after_script`                            |
| docs/web/ansible.md:275-277      | Key copy with mode 0600; final newline added                                              |
| docs/web/ansible.md:278          | `resource_group: production`                                                              |
| docs/web/ansible.md:280-282      | No `become`; host key check; link                                                         |
| docs/web/ansible.md:292-296      | Five CI/CD variables and whether required                                                 |
| docs/web/ansible.md:298          | Fails before connecting on a missing or non-File variable                                 |
| docs/web/ansible.md:304-305      | `DEPLOY_IMAGE_TAG`, `SKIP_MIGRATE` defaults                                               |
| docs/web/ansible.md:307-310      | Manual job and Run pipeline rollback                                                      |
| docs/web/ansible.md:312          | First deploy, reset, nginx stay manual                                                    |
| docs/web/ansible.md:316          | Task order file                                                                           |
| docs/web/ansible.md:320-322      | `preflight`, `files` (0750, 0600), `login` rows                                           |
| docs/web/ansible.md:323-325      | `pull`, `init`, `up_db` rows                                                              |
| docs/web/ansible.md:326-327      | `migrate` and `seed` rows                                                                 |
| docs/web/ansible.md:328-329      | `up_all` and `post` rows (12 tries, 5 s)                                                  |
| docs/web/ansible.md:333          | Migration runs before the new API starts                                                  |
| docs/web/ansible.md:334-336      | `IMAGE_TAG` play environment; `--tags`; `.env.prod` overwritten                           |
| docs/web/ansible.md:340-342      | First deploy command                                                                      |
| docs/web/ansible.md:345          | Creates three volumes, schema, seed, start                                                |
| docs/web/ansible.md:346          | `AiDisclosureDialog` exists and is rendered                                               |
| docs/web/ansible.md:353-359      | Reset command and its steps                                                               |
| docs/web/ansible.md:360-361      | Data destroyed; redeploy flags; new `sa` password                                         |
| docs/web/ansible.md:366          | Rollback command                                                                          |
| docs/web/ansible.md:369-371      | Forward-only; `BlockOnPossibleDataLoss=true`; manual reversal                             |
| docs/web/ansible.md:372          | Compose files come from the checkout and name the images                                  |
| docs/web/ansible.md:376-377      | `--remove-orphans` on the full-stack `up`                                                 |
| docs/web/ansible.md:399-400      | Edit domain file, keep port 5656 aligned                                                  |
| docs/web/ansible.md:406          | Role needs `biergarten_nginx_apply=true`                                                  |
| docs/web/ansible.md:407          | Vhost backup, render, test, reload, restore                                               |
| docs/web/ansible.md:408          | 443 block renders when the certificate exists; rerun after external issue                 |
| docs/web/ansible.md:409          | Certbot off by default; list every domain                                                 |
| docs/web/ansible.md:414          | Rootless daemon troubleshooting                                                           |
| docs/web/ansible.md:415          | `nginx.yml` needs root                                                                    |
| docs/web/ansible.md:417-418      | Error messages for empty setting and missing `image_tag`                                  |
| docs/web/ansible.md:424-426      | Risks: shared host, destructive reset, token location                                     |

### docs/pipeline/index.md

Summary: 172 statements checked; 6 incorrect, 0 stale, 12 partial, 2 unverifiable.

#### Issues

| #   | Location                                 | Statement (short quote)                                                                                                           | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                                                                                               |
| --- | ---------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- | ------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | docs/pipeline/index.md:18-19, :51-54     | "writes straight into the same SQL Server database the rest of the app uses" / "into the same SQL Server database, under schemas" | INCORRECT    | The pipeline writes to a second database (`PIPELINE_DB_NAME`) on the same SQL Server instance. [253] [254] [255] Fix: "into its own database on the same SQL Server instance".                                                                                                                                                                                                 |
| 2   | docs/pipeline/index.md:55, :91, :331     | link `../../web/database/`                                                                                                        | INCORRECT    | This page is served at `<base>/pipeline/`, so `../../web/database/` resolves above the site base `/the-biergarten-app` (also wrong as a repository path). [256] [257] Fix: `../web/database/`.                                                                                                                                                                                 |
| 3   | docs/pipeline/index.md:88-92             | "Before running against a real backend (`--openai`/`--ollama`), the pipeline's own schema needs to be published"                  | PARTIAL      | `--mocked` runs also register `SqlServerExportService` and need the published schema and a connection string. Fix: "Before any run". [258] [259]                                                                                                                                                                                                                               |
| 4   | docs/pipeline/index.md:106               | "(or pass `--prompt-dir`/fixture paths explicitly)"                                                                               | PARTIAL      | No option sets fixture paths; they are fixed in `CuratedDataFilePaths.Default`. [260] [261] Fix: "Run from the project directory."                                                                                                                                                                                                                                             |
| 5   | docs/pipeline/index.md:112-120, :164-165 | "Run from `apps/pipeline/src/Biergarten.Pipeline/`" followed by `dotnet run --project apps/pipeline/src/Biergarten.Pipeline`      | INCORRECT    | The `--project` path is relative to the repository root, so it does not resolve from the project directory. From the root, the relative fixture and prompt paths do not resolve (`dotnet run` keeps the caller's working directory; no `RunWorkingDirectory` or launch settings override it). [262] [263] Fix: `cd` to the project directory and use `dotnet run -- --mocked`. |
| 6   | docs/pipeline/index.md:134               | "`--seed` Seeds every random choice, making the run reproducible"                                                                 | PARTIAL      | The seed drives the orchestrator's `Random` (sampling, briefs, styles, jitter, dates of birth). Model output, account and photo IDs (avatar colour) and passwords are not seeded. [264] [265] [266]                                                                                                                                                                            |
| 7   | docs/pipeline/index.md:136               | "Reasoning models (gpt-5, o-series) reject this flag."                                                                            | UNVERIFIABLE | External API behaviour. The code carries the same note. [267]                                                                                                                                                                                                                                                                                                                  |
| 8   | docs/pipeline/index.md:147-170           | llama.cpp install commands, `llama-server` flags and `--model` placeholder behaviour                                              | UNVERIFIABLE | Third-party software.                                                                                                                                                                                                                                                                                                                                                          |
| 9   | docs/pipeline/index.md:204               | "`ChatClientDataGenerator` or `MockDataGenerator` then writes ... and `GenerationValidation.ValidateBeer` checks them"            | PARTIAL      | Only the chat generator validates. Mock output is returned without `ValidateBeer`. [268] [269]                                                                                                                                                                                                                                                                                 |
| 10  | docs/pipeline/index.md:208-209           | "If name sampling, enrichment, or generation fails for a city, that city is skipped"                                              | PARTIAL      | An enrichment failure skips only the brewery; the city still gets a user (the page says so at :201 and :245). [270]                                                                                                                                                                                                                                                            |
| 11  | docs/pipeline/index.md:212-222           | "These failures stop the run instead" table; a failed validation "still skips only that record"                                   | PARTIAL      | The table omits: every requested beer failed (`InvalidOperationException`, also when all fail validation), no personas, fewer beer styles than `--beers-per-brewery`, and curated-data errors. [271] [272] [273]                                                                                                                                                               |
| 12  | docs/pipeline/index.md:244               | "A cache entry that is missing, corrupt or for another revision is a cache miss: the service logs a warning"                      | PARTIAL      | A missing file is a silent miss with no warning. Only corrupt, unreadable or mismatched entries log. [274]                                                                                                                                                                                                                                                                     |
| 13  | docs/pipeline/index.md:245               | "Throws `EnrichmentException` (with the city name and source URL) when the city has no sources"                                   | PARTIAL      | With no sources the URL is `null`; the message has the city name only. [275]                                                                                                                                                                                                                                                                                                   |
| 14  | docs/pipeline/index.md:246               | "Validates model output ... (`GenerationValidation.ValidateBrewery`/`ValidateUser`)"                                              | PARTIAL      | It also validates beers with `ValidateBeer`. [268]                                                                                                                                                                                                                                                                                                                             |
| 15  | docs/pipeline/index.md:248               | "Shares a single `RateLimitingHandler` ... with `WikipediaEnrichmentService`"                                                     | INCORRECT    | The shared singleton is `RequestThrottle`. A `RateLimitingHandler` is created for each handler chain. [276] [277] Fix: "a single `RequestThrottle`".                                                                                                                                                                                                                           |
| 16  | docs/pipeline/index.md:256-257           | "Each successful run writes a brewery row into `Generated.Brewery` and a user row into `Generated.User`"                          | PARTIAL      | It also writes beers into `Generated.Beer`; the field tables have no beer table. [278]                                                                                                                                                                                                                                                                                         |
| 17  | docs/pipeline/index.md:295-297           | "A request that stops because of a database fault or a cancellation has no `ErrorMessage`. The batch has the error."              | INCORRECT    | On cancellation, `FailGenerationBatchAsync` receives the already cancelled token, so the update does not run and the batch stays `Running`. On a lost connection the update uses the same broken connection and can fail too. [279] [280] [281] This can also be a code defect.                                                                                                |
| 18  | docs/pipeline/index.md:398               | "`Orchestration/` - `PipelineOrchestrator`, `CoordinateJitter`, `UserIdentity`"                                                   | PARTIAL      | The folder also holds `BeerSelectionStrategy`, `BreweryBriefSelector`, `IBreweryOwnerStrategy`, `RoundRobinBreweryOwnerStrategy` and `PipelineResult`. [282]                                                                                                                                                                                                                   |
| 19  | docs/pipeline/index.md:419-421           | "inserts them straight into the app's own domain tables (`Auth.UserAccount`, ... `Beer.BeerPost`)"                                | PARTIAL      | The list omits `Auth.UserCredential`, `Social.UserProfile`, `Media.Photo` and `Social.UserAvatar`. [283]                                                                                                                                                                                                                                                                       |
| 20  | docs/pipeline/index.md:427-428           | "matched by natural key"                                                                                                          | INCORRECT    | Users match by `UserAccountID` and brewery posts by `BreweryPostID`, both assigned by the pipeline, not natural keys. [284] [285] Fix: "matched by the key of each table".                                                                                                                                                                                                     |

#### Verified statements

| Location                 | Statement (short quote)                                                                                                                                                                                                                                                                |
| ------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| :1-12                    | Title, description, tags                                                                                                                                                                                                                                                               |
| :14-18                   | .NET 10 CLI; samples cities from local JSON; Wikipedia enrichment; bilingual brewery text and user profiles; OpenAI, local or mock; own `Generated`/`Reference`/`Metadata` schemas                                                                                                     |
| :21-24                   | AI-data disclaimer and ethics link                                                                                                                                                                                                                                                     |
| :28-45                   | Table of contents anchors                                                                                                                                                                                                                                                              |
| :57-63                   | App areas table (coordinates, country data, bios, email/date of birth)                                                                                                                                                                                                                 |
| :65-71                   | `TransformLoad` loads through `Load.*` in `ApplicationStaging`; check-in, rating, follow loading unbuilt                                                                                                                                                                               |
| :79-86                   | .NET 10 SDK; no model or native toolchain; build command                                                                                                                                                                                                                               |
| :94-102                  | Schema build and `sqlpackage` commands, dacpac path, seed-backup link                                                                                                                                                                                                                  |
| :107-110                 | Listed data files and `prompts/` resolve against the working directory                                                                                                                                                                                                                 |
| :126-133, :135, :137-139 | Flags `--mocked`, `--openai`, `--ollama`, `--model` (default `gpt-4o-mini`), `--base-url`, `--prompt-dir`, `--location-count` (10), `--beers-per-brewery` (3), `--temperature`, `--top-p` range, `--truncate` table list, `--connection-string` fallback order, `--skip-avatar-upload` |
| :141-143                 | Exactly one backend; default endpoints; `--base-url` override                                                                                                                                                                                                                          |
| :158-171                 | `--ollama` with `--base-url` reaches an OpenAI-compatible server; no API key                                                                                                                                                                                                           |
| :177-183                 | Both Dockerfiles: stages, `libfontconfig1`, entrypoint, publish variables                                                                                                                                                                                                              |
| :185-189                 | Compose order, `--mocked --truncate`, `api` waits for loader in dev, CI publishes both images, no GPU                                                                                                                                                                                  |
| :199-203, :205-206       | Stage rows Load, Sample, Enrich, Generate users, Generate breweries, Store, Log                                                                                                                                                                                                        |
| :204                     | Distinct styles; earlier beer names in the request; duplicate-name rule                                                                                                                                                                                                                |
| :209-210                 | Users before breweries inside `RunAsync`                                                                                                                                                                                                                                               |
| :216-219, :221           | Four stop conditions, batch `Failed`, exit code 1                                                                                                                                                                                                                                      |
| :228-233                 | `Program.cs`, orchestrator, curated service, Wikipedia service (URL, cache path), chat generator, mock generator                                                                                                                                                                       |
| :234-238                 | Nominatim service, owner strategy, export service, beer and brewery/user payloads                                                                                                                                                                                                      |
| :244-245                 | Source order, cache overwrite and write-failure behaviour, context shares 6,000 and 2,000, users still generated                                                                                                                                                                       |
| :246-250                 | Three attempts, mock hashes, `null` geocode fallback, memoization, name skip behaviour                                                                                                                                                                                                 |
| :260-282                 | Brewery and user field tables, 5 km jitter, age 19-48, `GenerationRequestID`, `GeneratedAt`, `CityID`                                                                                                                                                                                  |
| :286-294                 | Unique request ID; three `Metadata` tables; SHA-256 `ContentHash`                                                                                                                                                                                                                      |
| :295, :298-303           | Request saved before the call; first message only; `NULL` for mock; truncate keeps prompts; extracts in prompts                                                                                                                                                                        |
| :307-314                 | Consumer data columns                                                                                                                                                                                                                                                                  |
| :320-334                 | Tech stack and code style (100 columns, 4 spaces)                                                                                                                                                                                                                                      |
| :340-356                 | Fixture strategy                                                                                                                                                                                                                                                                       |
| :364-379                 | Repo layout paths; 2,488 cities, 159 countries, 250 in Canada; 4,930 citations; schema validation                                                                                                                                                                                      |
| :389-397                 | Code tour rows except `Orchestration/`                                                                                                                                                                                                                                                 |
| :404-417, :422-425       | Next steps, roadmap links and anchor, synonyms, one transaction                                                                                                                                                                                                                        |
| :427, :434-452           | Idempotent load; beer generation done; colour/aroma, check-ins and ratings not built                                                                                                                                                                                                   |

### docs/pipeline/seed-backup.md

Summary: 92 statements checked; 0 incorrect, 0 stale, 2 partial, 5 unverifiable.

#### Issues

| #   | Location                                | Statement (short quote)                                               | Verdict      | Evidence and fix                                                                                                                                                                               |
| --- | --------------------------------------- | --------------------------------------------------------------------- | ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/seed-backup.md:272-273    | "This replaces the current `pipeline.bak` in your checkout"           | PARTIAL      | The command replaces `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`. In the checkout, `pipeline.bak` is a different, git-ignored file in the `TransformLoad` project. [286] [287] [288] |
| 2   | docs/pipeline/seed-backup.md:305-306    | "open a pull request"                                                 | PARTIAL      | The repository is on GitLab; the object is a merge request. [289]                                                                                                                              |
| 3   | docs/pipeline/seed-backup.md:31, :78-79 | 2 GB container memory; older SQL Server cannot restore a newer backup | UNVERIFIABLE | SQL Server product behaviour.                                                                                                                                                                  |
| 4   | docs/pipeline/seed-backup.md:119        | "output must contain `Successfully published database`"               | UNVERIFIABLE | Text printed by `sqlpackage`.                                                                                                                                                                  |
| 5   | docs/pipeline/seed-backup.md:173-178    | `gpt-6-luna`, paid API calls                                          | UNVERIFIABLE | External model catalogue. The same name is in [290]                                                                                                                                            |
| 6   | docs/pipeline/seed-backup.md:201-202    | "Some models reject `--temperature` and `--top-p`"                    | UNVERIFIABLE | External API behaviour. [267]                                                                                                                                                                  |
| 7   | docs/pipeline/seed-backup.md:326-328    | "before you publish the file outside the private repository"          | UNVERIFIABLE | Repository visibility is a GitLab setting.                                                                                                                                                     |

#### Verified statements

| Location           | Statement (short quote)                                                                          |
| ------------------ | ------------------------------------------------------------------------------------------------ |
| :13-25             | Backup path, production restores it, Production data link, step table and anchors                |
| :32-40             | .NET 10, Git LFS, key or local model or mock; Bash/zsh; port 1435 separate from dev              |
| :46-74             | `seed.env` script, git-ignored, owner-only, no overwrite; `seed_sql` and `sqlcmd` path           |
| :80-103            | Image `2025-CU10-ubuntu-24.04` and Express match production; `docker run`; 2-minute wait         |
| :110-117           | Schema image build and run variables                                                             |
| :121-131           | Logical names `BiergartenPipeline` and `_log` match the restore code; file check; republish note |
| :137-166           | `--truncate` effect; run from project directory; mock command and flags; hidden key input        |
| :180-200, :203-205 | Run commands, `--skip-avatar-upload` safe, no resume, llama.cpp link                             |
| :209-223           | Check query tables and columns                                                                   |
| :227-237           | Three batches, status 3000, `mock` model name, skip behaviour, validation limits, ethics link    |
| :244-270           | Backup, verify, test restore and drop statements                                                 |
| :276-284           | `docker cp`, `chmod`, no load test, roadmap link                                                 |
| :288-304           | Model name location, Git commands, LFS pointer check                                             |
| :313-324           | Schema match, CI job puts backup in image, new IDs warning                                       |
| :326-328           | Backup contains prompts and Wikipedia text; Saved prompts link                                   |
| :332-355           | Stop/start; removal commands and their effect                                                    |
| :362-369           | Problems table                                                                                   |

### docs/pipeline/diagrams/current/activity.md

Summary: 5 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Verified statements

| Location | Statement (short quote)                                                                           |
| -------- | ------------------------------------------------------------------------------------------------- |
| :1-14    | No concurrency; sequential `async`/`await` loops; users complete before breweries; `.mmd` include |

### docs/pipeline/diagrams/current/activity.mmd

Summary: 62 statements checked; 2 incorrect, 0 stale, 3 partial, 0 unverifiable.

#### Issues

| #   | Location                                                          | Statement (short quote)                                                                                         | Verdict   | Evidence and fix                                                                                                                                                                                        |
| --- | ----------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- | --------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/diagrams/current/activity.mmd:66-67                 | Brewery insert exception: "Log warning: export failed (per-record, pipeline continues)"                         | INCORRECT | A database insert error is a `DbException`, which is not skippable: the brewery batch is marked `Failed` and the run ends. [291] [292]                                                                  |
| 2   | docs/pipeline/diagrams/current/activity.mmd:40-43                 | User insert exception: skippable goes to warning; not skippable is "DbException or GenerationEndpointException" | INCORRECT | An insert raises a `DbException`, so it takes the fatal path. `GenerationEndpointException` comes from generation, not from the insert, and this diagram has no fatal edge from generation. [293] [291] |
| 3   | docs/pipeline/diagrams/current/activity.mmd:35-37, :58-60, :77-79 | "Generation successful? no -> ... skipping"                                                                     | PARTIAL   | A `GenerationEndpointException` ends the run for users, breweries and beers. All beers failing also ends the run. [291] [273]                                                                           |
| 4   | docs/pipeline/diagrams/current/activity.mmd:36                    | User post-processing: `BuildEmail`, `GenerateDateOfBirth`                                                       | PARTIAL   | The step also calls `UserIdentity.BuildUsername` and `IUserAccountProvisioner.ProvisionAsync` (IDs, password hash, avatar upload). [294]                                                                |
| 5   | docs/pipeline/diagrams/current/activity.mmd:9                     | Binds `IExportService`, `ICuratedDataService`, ... "based on --mocked / --openai / --ollama"                    | PARTIAL   | Export and curated data are the same for every backend; only enrichment, address and generator change. [258] [295]                                                                                      |

#### Verified statements

| Location            | Statement (short quote)                                                   |
| ------------------- | ------------------------------------------------------------------------- |
| :6-8, :10-11        | Parse, invalid arguments exit 1, orchestrator resolved, `RunAsync`        |
| :13-15              | Initialize, truncate list, beer style export, sampling                    |
| :17-24              | Enrichment loop, cache order, shared limiter, skip brewery only           |
| :22-34              | User batch, curated loads, name sampling, persona, request saved, retries |
| :39, :45-53         | `ProcessUserAsync`, batch completion and failure, brewery batch           |
| :55-57              | Owner strategy, brief, `PrepareBrewery`, context share                    |
| :59, :62-65, :69    | 5 km jitter, geocode and placeholder, brewery export, completion          |
| :74-76, :78, :80-81 | Beer batch size, style selection, `ProcessBeerAsync`, completion          |
| :84-86              | `FinalizeAsync`, summary table, exit 0                                    |

### docs/pipeline/diagrams/current/class.md

Summary: 2 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Verified statements

| Location | Statement (short quote)                                      |
| -------- | ------------------------------------------------------------ |
| :1-8     | Title, "current, synchronous implementation", `.mmd` include |

### docs/pipeline/diagrams/current/class.mmd

Summary: 135 statements checked; 0 incorrect, 0 stale, 2 partial, 0 unverifiable.

#### Issues

| #   | Location                                         | Statement (short quote)                                     | Verdict | Evidence and fix                                                                                                                                          |
| --- | ------------------------------------------------ | ----------------------------------------------------------- | ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/diagrams/current/class.mmd:56-60   | `UserIdentity` members: `BuildEmail`, `GenerateDateOfBirth` | PARTIAL | `BuildUsername(candidate, usedUsernames)` is missing. [296]                                                                                               |
| 2   | docs/pipeline/diagrams/current/class.mmd:362-376 | `PipelineOrchestrator` relationships                        | PARTIAL | No relationship or class for `IUserAccountProvisioner` (listed as a field at :14), `UserAccountProvisioner` or `BeerSelectionStrategy`. [297] [298] [299] |

#### Verified statements

| Location | Statement (short quote)                                                                           |
| -------- | ------------------------------------------------------------------------------------------------- |
| :7-55    | Orchestrator fields, methods and note; `PipelineResult`; owner strategy types; `CoordinateJitter` |
| :62-121  | Curated data, `NameSampler`, enrichment classes, rate limiter classes and notes                   |
| :123-183 | Generator interface and classes, `GenerationValidation`, prompt directory                         |
| :185-235 | Address and export classes and notes                                                              |
| :237-360 | Record classes and their members                                                                  |
| :375-405 | Implementation, dependency and composition edges                                                  |

### docs/pipeline/diagrams/planned/activity.md

Summary: 6 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| #   | Location                                        | Statement (short quote)                                             | Verdict | Evidence and fix                                                                                                            |
| --- | ----------------------------------------------- | ------------------------------------------------------------------- | ------- | --------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/diagrams/planned/activity.md:6-18 | "Each generation phase runs a producer/consumer chain concurrently" | PARTIAL | Planned design in the present tense. The code runs sequential loops. [300] Fix: "will run" or "In the planned design, ...". |

#### Verified statements

| Location          | Statement (short quote)                                                               |
| ----------------- | ------------------------------------------------------------------------------------- |
| :1-4, :13-16, :20 | Title and description; Nominatim and Wikipedia share a throttle today; `.mmd` include |

### docs/pipeline/diagrams/planned/activity.mmd

Summary: 12 current-state statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Verified statements

| Location | Statement (short quote)                                                                                                     |
| -------- | --------------------------------------------------------------------------------------------------------------------------- |
| :7-9     | Parse and invalid-argument path                                                                                             |
| :19, :34 | Loads memoized, mock reads files; `NameSampler` skip rule                                                                   |
| :83-85   | Shared rate budget today; placeholder address, brewery kept                                                                 |
| :114     | Sequential beer batch already runs through `GenerateBeersAsync`, `BeerSelectionStrategy`, `PrepareBeer`, `ProcessBeerAsync` |
| :177     | Self-follow constraint at the database schema level                                                                         |

### docs/pipeline/diagrams/planned/class.md

Summary: 4 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Verified statements

| Location | Statement (short quote)                                                    |
| -------- | -------------------------------------------------------------------------- |
| :1-24    | Title, `.mmd` include, `ILogger<T>` and `Channel<T>` notes, namespace list |

### docs/pipeline/diagrams/planned/class.mmd

Summary: 18 current-state statements checked; 0 incorrect, 1 stale, 3 partial, 0 unverifiable.

#### Issues

| #   | Location                                     | Statement (short quote)                                                           | Verdict | Evidence and fix                                                                                                                                              |
| --- | -------------------------------------------- | --------------------------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/diagrams/planned/class.mmd:369 | "Already implemented ... for GenerateBreweryAsync/GenerateUserAsync"              | STALE   | The methods are now `PrepareBrewery` and `PrepareUser`, which return `GenerationCall<T>`. [301] [302]                                                         |
| 2   | docs/pipeline/diagrams/planned/class.mmd:148 | Names are "sourced from popular-names-by-country-dataset (CC0)"                   | PARTIAL | The loader also merges `wikidata-names-by-country.json`. [303]                                                                                                |
| 3   | docs/pipeline/diagrams/planned/class.mmd:150 | "ContextCompleteness is the one planned addition over today's BreweryRecord(...)" | PARTIAL | The quoted signature is correct, but the diagram also replaces `GenerationRequestId` with `GenerationMetadata` and drops `PostedByUserAccountId`. [304] [305] |
| 4   | docs/pipeline/diagrams/planned/class.mmd:263 | "which Wikipedia sources to read ... [is] hardcoded inline"                       | PARTIAL | The sources are data: each city lists them in `locations.json`. Only sampling is inline. [306]                                                                |

#### Verified statements

| Location       | Statement (short quote)                                                                             |
| -------------- | --------------------------------------------------------------------------------------------------- |
| :149           | Email and date of birth programmatic; password hash, account and avatar fields implemented          |
| :183           | Three-way backend split, one chat generator                                                         |
| :263           | No Policy folder; `BeerSelectionStrategy` and owner strategy in `Orchestration/`                    |
| :283           | Loads memoized; no in-memory substitute                                                             |
| :298           | Pinned revisions returned as `SourceExtract` list                                                   |
| :319-320, :337 | Address services and prompt directory implemented                                                   |
| :369           | Chat generator serves both backends; `PrepareBeer` implemented; check-in and rating not implemented |
| :408           | Implemented export methods; per-call transactions                                                   |

### docs/pipeline/roadmap.md

Summary: 61 statement groups checked; 2 incorrect, 1 stale, 7 partial, 0 unverifiable.

#### Issues

| #   | Location                         | Statement (short quote)                                                                                                 | Verdict   | Evidence and fix                                                                                                                                                                                                                                                                                                                              |
| --- | -------------------------------- | ----------------------------------------------------------------------------------------------------------------------- | --------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/roadmap.md:84-89   | vendored CC0 data ... not filtered to `locations.json`'s countries ... without re-sourcing                              | PARTIAL   | The load methods also merge `wikidata-names-by-country.json`, and its fetch script selects only countries in `locations.json` that the vendored files lack. [303] [307] Fix: add that the Wikidata file fills the gaps for `locations.json` countries, and limit the 'not filtered' claim to the vendored files.                              |
| 2   | docs/pipeline/roadmap.md:99-101  | Policy / strategy layer is 'Entirely absent' ... judgment calls 'hardcoded inline'                                      | STALE     | Two strategy types exist under `Orchestration/`: `IBreweryOwnerStrategy` with `RoundRobinBreweryOwnerStrategy` (injected), and `BeerSelectionStrategy`. [308] [309] [310] [311] [312] Fix: 'Partly built: brewery ownership and beer style selection are strategy types in `Orchestration/`; city sampling and context selection are inline.' |
| 3   | docs/pipeline/roadmap.md:155-157 | writes ... 'straight into the same database the rest of the app's schema lives in'                                      | INCORRECT | The pipeline writes to a separate database, `PIPELINE_DB_NAME`; the load reaches it through cross-database synonyms. Section 10 of the same file says so. [15] [313] Fix: 'every run writes into the pipeline database (`PIPELINE_DB_NAME`), which is separate from the app database.'                                                        |
| 4   | docs/pipeline/roadmap.md:198-201 | user and brewery generation each run as one `foreach` loop 'in `PipelineOrchestrator.RunAsync`'                         | PARTIAL   | Only the enrichment loop is in `RunAsync`. The user and brewery loops are in `GenerateUsersAsync` and `GenerateBreweriesAsync`. The sequential behaviour is correct. [314] [315] [316] Fix: 'in `PipelineOrchestrator`'.                                                                                                                      |
| 5   | docs/pipeline/roadmap.md:232-238 | producer/LLM-worker/SQL-worker loops 'in Phases 0/1a/1b are near-duplicates' (bounded-channel read/write, batch commit) | PARTIAL   | Planned design written in the present tense. The code has no channels, workers or phases; it has three sequential `foreach` loops. The phases exist only in the planned diagram. [317] [318] [319] Fix: 'would be near-duplicates'. The 'No shared `IFilter` abstraction exists' part is correct.                                             |
| 6   | docs/pipeline/roadmap.md:244-249 | `userPool`/`breweryPool`/`beerPool` are mutable lists ... `Task.WhenAll` barrier enforces it                            | PARTIAL   | Planned design written in the present tense. The code has `exportedUsers` and `exportedBreweries` lists, no beer list and no `Task.WhenAll`; ordering comes from sequential `await`. [300] [320] [321] Fix: state it as a property of the planned design.                                                                                     |
| 7   | docs/pipeline/roadmap.md:250-252 | a retried `ProcessBreweryAsync`/`ProcessUserAsync` has no stable key, so a retry 'can insert a duplicate row'           | INCORRECT | Both records carry `GenerationRequestId`, which is unique in both tables, and users also have a unique `UserAccountID`. A second insert of the same record fails on the constraint. [322] [323] [324] Fix: 'the insert is not an upsert, so a retry after a commit fails on the unique `GenerationRequestID` constraint.'                     |
| 8   | docs/pipeline/roadmap.md:261-263 | the run's `Random` 'is not thread-safe for concurrent callers'                                                          | PARTIAL   | True only with `--seed`. Without it the field is `Random.Shared`, which is thread-safe. [264] Fix: 'the seeded instance is not thread-safe'.                                                                                                                                                                                                  |
| 9   | docs/pipeline/roadmap.md:268-270 | `--seed` 'stays a strict reproducibility guarantee only for the fully sequential `--mocked` path'                       | PARTIAL   | `--mocked` output is already not byte-reproducible: account and photo IDs come from `Guid.NewGuid()`, and dates of birth depend on the run date. [325] [326] Fix: 'the seed fixes the sampled choices; IDs, timestamps and dates of birth differ between runs.'                                                                               |
| 10  | docs/pipeline/roadmap.md:305-310 | fixtures that copy to the build output: locations, personas, forenames, surnames, beer-styles                           | PARTIAL   | All five copy, but the list omits `citations.json`, `wikidata-names-by-country.json`, the two schema files and the prompt files, which the run also needs. [327] Fix: add them.                                                                                                                                                               |

#### Verified statements

| Location                              | Statement (short quote)                                                                                       |
| ------------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| docs/pipeline/roadmap.md:13-17        | pipeline generates brewery, user and beer records; check-ins, ratings, follows are the gap                    |
| docs/pipeline/roadmap.md:19-22        | all stages run sequentially with `async`/`await` in `foreach` loops; section 6 reference                      |
| docs/pipeline/roadmap.md:28           | Domain/Models path                                                                                            |
| docs/pipeline/roadmap.md:30-32        | `GenerationRequestId` on the three records, and what it leads to                                              |
| docs/pipeline/roadmap.md:33-38        | `UserRecord` members; `GeneratedUser` fields; identity fields on `SampledName`                                |
| docs/pipeline/roadmap.md:39-43        | `SampledName`, `ForenameEntry`, the two `Load*ByCountry` methods, `NameSampler.Sample` signature              |
| docs/pipeline/roadmap.md:44-47        | `BeerStyle` members; export to `Reference.BeerStyle`; link by style name                                      |
| docs/pipeline/roadmap.md:48-52        | `GeneratedBeer`, `BeerRecord`, `ExportedBrewery` contents                                                     |
| docs/pipeline/roadmap.md:53-59        | `EnrichedCity.Context`, `SourceExtract`, `Citation`; enrichment throws; no `Completeness`; extract truncation |
| docs/pipeline/roadmap.md:60-61        | no check-in, rating or follow types                                                                           |
| docs/pipeline/roadmap.md:62-70        | `BreweryID` kept; `UserID` discarded; `UserAccountId` is the owner key                                        |
| docs/pipeline/roadmap.md:74           | CuratedData path                                                                                              |
| docs/pipeline/roadmap.md:76-82        | `CuratedJsonDataService` memoized `Load*()`; `CuratedDataFilePaths`; `LoadBeerStyles` and copy item           |
| docs/pipeline/roadmap.md:83           | `LoadPersonas()` / `personas.json`                                                                            |
| docs/pipeline/roadmap.md:86           | link to the ethics document for provenance                                                                    |
| docs/pipeline/roadmap.md:90-95        | no in-memory curated data substitute; mocked services list                                                    |
| docs/pipeline/roadmap.md:103-108      | no `ContextStrategy` or `SamplingStrategy`; `SampleCities()` behaviour                                        |
| docs/pipeline/roadmap.md:109-113      | `BeerSelectionStrategy.SelectStyles` behaviour and `--beers-per-brewery`                                      |
| docs/pipeline/roadmap.md:114-117      | no `CheckinDistributionStrategy` or `FollowGenerationStrategy`                                                |
| docs/pipeline/roadmap.md:121-127      | Generation path; one `ChatClientDataGenerator`; `--openai`/`--ollama`; JSON schema response format            |
| docs/pipeline/roadmap.md:128-132      | `MockDataGenerator` FNV hash; three attempts with feedback                                                    |
| docs/pipeline/roadmap.md:133-137      | `ModelName`, three system prompts, `Prepare*` and `GenerationCall`; prompt saved before the call              |
| docs/pipeline/roadmap.md:137-144      | `ValidateBeer` rules and limits                                                                               |
| docs/pipeline/roadmap.md:145-148      | no check-in/rating methods or prompts; the three prompt files                                                 |
| docs/pipeline/roadmap.md:152-154      | Export path; `IExportService`/`SqlServerExportService`; schemas                                               |
| docs/pipeline/roadmap.md:158-163      | one batch per entity type; counts; statuses; `RunGenerationBatchAsync` marks Failed                           |
| docs/pipeline/roadmap.md:164-167      | `GenerationRequest` and `SystemPrompt` rows; SHA-256; `#saved-prompts` anchor                                 |
| docs/pipeline/roadmap.md:168-174      | `ExportBeerStylesAsync`, `ProcessBeerAsync`, constraints, exception, `--truncate`                             |
| docs/pipeline/roadmap.md:175-179      | no check-in/rating/follow export; one transaction per record                                                  |
| docs/pipeline/roadmap.md:180-192      | one `DbConnection`; `ISqlConnectionFactory.CreateConnection()`; `_cityIds`                                    |
| docs/pipeline/roadmap.md:202-208      | one shared `RequestThrottle`, 1 request/s, `rate-limited` client, call counts                                 |
| docs/pipeline/roadmap.md:209-231      | Pipes and Filters description (planned design); existing per-city `try`/`catch`                               |
| docs/pipeline/roadmap.md:232          | no `IFilter<TIn,TOut>` abstraction                                                                            |
| docs/pipeline/roadmap.md:239-243      | `SelectStyles` runs inside the loop in `GenerateBeersAsync`                                                   |
| docs/pipeline/roadmap.md:271-279      | three sequential loops; `#suggested-build-order` anchor                                                       |
| docs/pipeline/roadmap.md:280-284      | `RunGenerationBatchAsync` begin/work/complete-or-fail                                                         |
| docs/pipeline/roadmap.md:288-299      | Enrichment path; pinned revisions; no pre-warming; in-run and file cache; temp file                           |
| docs/pipeline/roadmap.md:303, 309-314 | fixtures reach the test project by reference; beer needs no new fixture; no check-in fixture                  |
| docs/pipeline/roadmap.md:318-326      | `IAddressService`, Nominatim and mock behaviour; one call per brewery; users have only `CityID`               |
| docs/pipeline/roadmap.md:327-331      | geocoding runs inline in the brewery loop                                                                     |
| docs/pipeline/roadmap.md:335-348      | `Load` synonyms, procedures, target tables, SQL techniques, no MediatR                                        |
| docs/pipeline/roadmap.md:350-356      | `TransformLoad` procedure order, one transaction, restore, avatar upload                                      |
| docs/pipeline/roadmap.md:358-363      | compose files, `--mocked --truncate`, `depends_on`                                                            |
| docs/pipeline/roadmap.md:365-379      | seed path (LFS), publish job, `pipeline.bak`, prod migrate and seed compose, UID 10001, no restore project    |
| docs/pipeline/roadmap.md:381-388      | owner assignment, FK, `LoadBreweries` mapping, round robin, failure with no users                             |
| docs/pipeline/roadmap.md:389-393      | planned weighted owner strategy; `FollowGenerationStrategy` cross-reference                                   |
| docs/pipeline/roadmap.md:394-400      | `LoadBeerStyles` and `LoadBeers` behaviour                                                                    |
| docs/pipeline/roadmap.md:401-412      | idempotency and key table                                                                                     |
| docs/pipeline/roadmap.md:413-432      | re-run behaviour, errors, duplicate-beer fallback, application lock                                           |
| docs/pipeline/roadmap.md:433-436      | check-ins, ratings, follows not loaded                                                                        |
| docs/pipeline/roadmap.md:442-456      | build order references; beers done                                                                            |

### docs/pipeline/ethics-and-known-issues.md

Summary: 69 statement groups checked; 2 incorrect, 0 stale, 5 partial, 12 unverifiable.

#### Issues

| #   | Location                                                                    | Statement (short quote)                                                                                                              | Verdict      | Evidence and fix                                                                                                                                                                                                                                                                                                 |
| --- | --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------ | ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | docs/pipeline/ethics-and-known-issues.md:104                                | 2026-08-04: known issues added (hallucinated techniques, low-resource languages); names-by-country dataset (#236)                    | INCORRECT    | Both known-issue sections were in the first ethics document on 2026-04-27 (#212). The names-by-country section entered on 2026-07-01 (#230). #236 reworked the document. [328] [329] [330] Fix: move the two issues to the 04-27 row, add a 07-01 row for the names dataset, and remove or reword the 08-04 row. |
| 2   | docs/pipeline/ethics-and-known-issues.md:83-84                              | `--mocked`: 'output from fixed phrase catalogs, with no network'                                                                     | PARTIAL      | The generator, enrichment and geocoding need no network, but a `--mocked` run still uploads avatars to object storage unless `--skip-avatar-upload` is set. [331] Fix: 'No model; output from fixed phrase catalogs'.                                                                                            |
| 3   | docs/pipeline/ethics-and-known-issues.md:181-182                            | the full dataset is not trimmed, 'so a new country needs no new source'                                                              | PARTIAL      | True only for countries that the 106/75 vendored lists hold. Other countries needed Wikidata, which the next subsection describes. [332] [307] Fix: 'a new country that the lists already cover needs no new source.'                                                                                            |
| 4   | docs/pipeline/ethics-and-known-issues.md:412                                | observations come from Gemma 4 E4B '(documented 2026-08-04)'                                                                         | INCORRECT    | The section and its observations were committed on 2026-04-27. [328] Fix: '(documented 2026-04-27)'.                                                                                                                                                                                                             |
| 5   | docs/pipeline/ethics-and-known-issues.md:808                                | recommended change 'Accept the 3+2 format in the Taiwan postal regex' is in section 'Synthetic coordinates'                          | PARTIAL      | The Synthetic coordinates section does not discuss postal regexes. The finding is in 'Current seed: coordinates and addresses'. [333] [334] Fix: change the Section cell.                                                                                                                                        |
| 6   | docs/pipeline/ethics-and-known-issues.md:971-981                            | 'Each finding has one of these states' (archived seed)                                                                               | PARTIAL      | The table has 7 rows; the archived summary has 13 findings. Description length, city-regex failures, copied local names, negative parallelism, mixed script and duplicate brewery name have no state or only an indirect one. [335] [336] Fix: add the rows, or write 'The main findings have these states'.     |
| 7   | docs/pipeline/ethics-and-known-issues.md:993                                | row 'Negative parallelism, "it's not X, it's Y" pattern': current seed 8                                                             | PARTIAL      | The current 8 are 'rather than' (4), 'not as' (2), 'not for' (1) and 'not just' (1). None is the 'it's not X, it's Y' pattern, so the two cells count different things. [337] [338] Fix: relabel the row 'Negative parallelism' and state the pattern counted for each seed.                                     |
| 8   | docs/pipeline/ethics-and-known-issues.md:102, 114-115, 317-320, 354-355     | Gemma 4 E4B behaviour and the Osaka run                                                                                              | UNVERIFIABLE | Historic model runs. The model file name and Osaka log are in the history.                                                                                                                                                                                                                                       |
| 9   | docs/pipeline/ethics-and-known-issues.md:131-134, 157-158                   | Wikipedia, GeoNames, Wikidata, Chunghwa Post licence terms                                                                           | UNVERIFIABLE | External terms.                                                                                                                                                                                                                                                                                                  |
| 10  | docs/pipeline/ethics-and-known-issues.md:175-177                            | upstream dataset release assets, licence and 2023-07-08 source week                                                                  | UNVERIFIABLE | External project.                                                                                                                                                                                                                                                                                                |
| 11  | docs/pipeline/ethics-and-known-issues.md:219, 223-229 (part)                | Ethiopian naming custom; Wikidata population bias                                                                                    | UNVERIFIABLE | External facts. The gender counts are verified.                                                                                                                                                                                                                                                                  |
| 12  | docs/pipeline/ethics-and-known-issues.md:245-259                            | candidate sources table and attribution terms                                                                                        | UNVERIFIABLE | External pages.                                                                                                                                                                                                                                                                                                  |
| 13  | docs/pipeline/ethics-and-known-issues.md:323-324, 338-339, 356-357, 377-405 | research claims and brewing-science review of the Osaka text                                                                         | UNVERIFIABLE | External literature.                                                                                                                                                                                                                                                                                             |
| 14  | docs/pipeline/ethics-and-known-issues.md:630, 633, 635                      | current backup finish time, record counts, audit date                                                                                | UNVERIFIABLE | Database content; no restore in this audit. LFS oid and model strings in the backup agree. [339]                                                                                                                                                                                                                 |
| 15  | docs/pipeline/ethics-and-known-issues.md:641-747, 772-797                   | current seed counts: summary, spread, names, phrase rules, brewing sample, local text, addresses, postal codes, compliance, rejected | UNVERIFIABLE | Needs SQL on the restored seed. Internal arithmetic agrees; city language lists and the Taiwan regex match `locations.json`; spot strings are in the backup. [340]                                                                                                                                               |
| 16  | docs/pipeline/ethics-and-known-issues.md:749-771                            | drinking-age and alcohol law statements and the affected rows                                                                        | UNVERIFIABLE | External law and database rows.                                                                                                                                                                                                                                                                                  |
| 17  | docs/pipeline/ethics-and-known-issues.md:823, 826                           | archived backup finish time and record counts                                                                                        | UNVERIFIABLE | Database content. [341]                                                                                                                                                                                                                                                                                          |
| 18  | docs/pipeline/ethics-and-known-issues.md:831-967, 988-1009                  | archived seed findings and comparison counts (other than row 993)                                                                    | UNVERIFIABLE | Needs SQL on the restored seed. The comparison agrees with the per-seed sections.                                                                                                                                                                                                                                |
| 19  | docs/pipeline/ethics-and-known-issues.md:1013-1096                          | reference list bibliographic details and access dates                                                                                | UNVERIFIABLE | External sources. The first-added dates checked for [1], [2], [10], [14]-[21] agree with history, except that [10] is 2026-07-01 as written.                                                                                                                                                                     |

#### Verified statements

| Location                                                                     | Statement (short quote)                                                                                                                                 |
| ---------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| docs/pipeline/ethics-and-known-issues.md:8-14                                | scope of the document                                                                                                                                   |
| docs/pipeline/ethics-and-known-issues.md:15-47                               | contents list anchors                                                                                                                                   |
| docs/pipeline/ethics-and-known-issues.md:53-73                               | purpose text: AI-generated fixtures, inputs are prompts and Wikipedia extracts, anchor link                                                             |
| docs/pipeline/ethics-and-known-issues.md:77-83                               | OpenAI-compatible endpoints; `--openai`, `--ollama --base-url`                                                                                          |
| docs/pipeline/ethics-and-known-issues.md:86-93                               | model variance; `#how-to-audit-a-seed`                                                                                                                  |
| docs/pipeline/ethics-and-known-issues.md:101                                 | 2026-04-18, C++ program, llama.cpp, GGUF file, #199                                                                                                     |
| docs/pipeline/ethics-and-known-issues.md:103                                 | 2026-04-27 first ethics sections, #212                                                                                                                  |
| docs/pipeline/ethics-and-known-issues.md:105-106                             | #245 and #646/#651/#652 dates and changes                                                                                                               |
| docs/pipeline/ethics-and-known-issues.md:107-112                             | seed, C++ removal, #802, #807, #828, audit: dates and commit numbers                                                                                    |
| docs/pipeline/ethics-and-known-issues.md:119-129                             | pinned revisions, source order, citation shown in prompt                                                                                                |
| docs/pipeline/ethics-and-known-issues.md:134, 136-139                        | `citations.json` attribution; 85 of 159 countries without an English `Beer in` article                                                                  |
| docs/pipeline/ethics-and-known-issues.md:142-151                             | citation object fields, schema files, field table, 98 cities with published ranges                                                                      |
| docs/pipeline/ethics-and-known-issues.md:153-155                             | `postal_code.method`; codes outside the country format are left out and counted in notes                                                                |
| docs/pipeline/ethics-and-known-issues.md:162-166                             | language codes drive `name_local`/`description_local`                                                                                                   |
| docs/pipeline/ethics-and-known-issues.md:170-180                             | vendored name files, `SampledName`, gender stored in `Generated.User.Gender`, roadmap section 2                                                         |
| docs/pipeline/ethics-and-known-issues.md:181                                 | 106 forename and 75 surname countries                                                                                                                   |
| docs/pipeline/ethics-and-known-issues.md:186-199                             | Wikidata file: 79 countries, 8,438/9,987 names, fields, merge errors, two scripts, 300 names, birthplace codes                                          |
| docs/pipeline/ethics-and-known-issues.md:201-217                             | selection rules and five excluded countries                                                                                                             |
| docs/pipeline/ethics-and-known-issues.md:223-228                             | 5,929 male and 2,509 female; equal chance; independent pair; Chen/Chan/Tan                                                                              |
| docs/pipeline/ethics-and-known-issues.md:233-237                             | `NameSampler`, 16 countries, 119 of 2,488 cities, the country list, skip behaviour                                                                      |
| docs/pipeline/ethics-and-known-issues.md:241-242                             | GeoNames and Wikidata are the sources in use                                                                                                            |
| docs/pipeline/ethics-and-known-issues.md:265-266                             | system prompt tells the model to avoid AI phrasing                                                                                                      |
| docs/pipeline/ethics-and-known-issues.md:275-279                             | prompt folder; table lists each first-parent prompt commit                                                                                              |
| docs/pipeline/ethics-and-known-issues.md:283-299                             | all 17 change-log rows: commits, dates, files, paths, wording claims                                                                                    |
| docs/pipeline/ethics-and-known-issues.md:303-313                             | four-part structure                                                                                                                                     |
| docs/pipeline/ethics-and-known-issues.md:326-330                             | mitigation and open status; no language limit                                                                                                           |
| docs/pipeline/ethics-and-known-issues.md:341-345                             | Wikipedia context; no framing check                                                                                                                     |
| docs/pipeline/ethics-and-known-issues.md:359-365                             | `BREWING METHOD` input (305f5811); no accuracy check                                                                                                    |
| docs/pipeline/ethics-and-known-issues.md:367-375                             | Osaka log excerpt matches the committed text                                                                                                            |
| docs/pipeline/ethics-and-known-issues.md:409-411                             | language codes passed for `description_local`                                                                                                           |
| docs/pipeline/ethics-and-known-issues.md:417-470                             | location example presented as historic output input data                                                                                                |
| docs/pipeline/ethics-and-known-issues.md:472-485                             | cause, three proposals, no `DescriptionLocalConfidence` column                                                                                          |
| docs/pipeline/ethics-and-known-issues.md:493-506                             | 5 km uniform disc, `CoordinateJitter.WithinRange`, users without coordinates, Nominatim/mock behaviour, placeholder, `LogGeocodeMissing`, overview link |
| docs/pipeline/ethics-and-known-issues.md:508-524                             | border and real-building problems; distance-only check; full address stored; open                                                                       |
| docs/pipeline/ethics-and-known-issues.md:528-538                             | ages 19 to 48; validator minimum 19; one range; open                                                                                                    |
| docs/pipeline/ethics-and-known-issues.md:542-551                             | no alcohol-law check; Iraqi cities present                                                                                                              |
| docs/pipeline/ethics-and-known-issues.md:555-563                             | request rows with `ErrorMessage`; skipped cities counted only                                                                                           |
| docs/pipeline/ethics-and-known-issues.md:565-601                             | audit checklist thresholds and fields                                                                                                                   |
| docs/pipeline/ethics-and-known-issues.md:605-617                             | audit scope, subsection structure, links                                                                                                                |
| docs/pipeline/ethics-and-known-issues.md:619-622                             | seed table: paths, models, dates                                                                                                                        |
| docs/pipeline/ethics-and-known-issues.md:630 (path, oid), 631, 632, 634      | current backup path and oid; model; prompt hashes and #828/9fa63f2a; SQL Server 2025 CU10 image                                                         |
| docs/pipeline/ethics-and-known-issues.md:667-672, 719-724                    | language lists and Kolkata/Kalyan lists match `locations.json`                                                                                          |
| docs/pipeline/ethics-and-known-issues.md:745                                 | Taiwan regex and what it accepts                                                                                                                        |
| docs/pipeline/ethics-and-known-issues.md:793-794                             | random 64-character password, Argon2, plaintext not kept                                                                                                |
| docs/pipeline/ethics-and-known-issues.md:800-807, 809                        | recommended changes are not yet in the code; section names                                                                                              |
| docs/pipeline/ethics-and-known-issues.md:813-817                             | #784 original names and the later rename                                                                                                                |
| docs/pipeline/ethics-and-known-issues.md:823 (oid, size), 824, 825, 827, 828 | archived oid and size; model; prompt hashes; no request or system prompt tables                                                                         |
| docs/pipeline/ethics-and-known-issues.md:871-882, 885-886                    | archived prompt forbids the six words, has the old negative-parallelism rule and old opening and brewing-detail instructions                            |
| docs/pipeline/ethics-and-known-issues.md:955                                 | archived prompt had no `NAMES ALREADY USED` input                                                                                                       |
| docs/pipeline/ethics-and-known-issues.md:985-986                             | same user prompt, different brewery and beer prompts                                                                                                    |

## References

[1] A. Po, "global.json" (source file `global.json`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/global.json#L6-10. Accessed: Dec. 28, 2026.  
[2] A. Po, "package-lock.json" (source file `apps/web/package-lock.json`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 7471–7473. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/package-lock.json#L7471-7473. Accessed: Dec. 28, 2026.  
[3] A. Po, "SmtpEmailProvider.cs" (source file `apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 36–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs#L36-49. Accessed: Dec. 28, 2026.  
[4] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 14–15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L14-15. Accessed: Dec. 28, 2026.  
[5] A. Po, "getting-started.md" (source file `docs/web/getting-started.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 179. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/getting-started.md#L179. Accessed: Dec. 28, 2026.  
[6] A. Po, "generate-env.sh" (source file `deploy/compose/generate-env.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 46–48. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/generate-env.sh#L46-48. Accessed: Dec. 28, 2026.  
[7] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 187. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L187. Accessed: Dec. 28, 2026.  
[8] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 57. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L57. Accessed: Dec. 28, 2026.  
[9] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 191. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.test.yaml#L191. Accessed: Dec. 28, 2026.  
[10] A. Po, ".env.example" (source file `deploy/compose/.env.example`), _The Biergarten App_, GitLab repository, commit 9894553d, line 51. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/.env.example#L51. Accessed: Dec. 28, 2026.  
[11] A. Po, "JwtInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 46–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs#L46-49. Accessed: Dec. 28, 2026.  
[12] A. Po, "JwtInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 26–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs#L26-49. Accessed: Dec. 28, 2026.  
[13] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 76. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L76. Accessed: Dec. 28, 2026.  
[14] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 98. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L98. Accessed: Dec. 28, 2026.  
[15] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 125. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L125. Accessed: Dec. 28, 2026.  
[16] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 153. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L153. Accessed: Dec. 28, 2026.  
[17] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 64–72. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs#L64-72. Accessed: Dec. 28, 2026.  
[18] A. Po, "docker-compose.db.yaml" (source file `deploy/compose/docker-compose.db.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 16–17. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.db.yaml#L16-17. Accessed: Dec. 28, 2026.  
[19] A. Po, "PipelineCommand.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 9. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs#L9. Accessed: Dec. 28, 2026.  
[20] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 34. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L34. Accessed: Dec. 28, 2026.  
[21] A. Po, "Program.cs" (source file `apps/api/src/Biergarten.Api/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Program.cs#L15. Accessed: Dec. 28, 2026.  
[22] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 221–231. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.test.yaml#L221-231. Accessed: Dec. 28, 2026.  
[23] A. Po, "generate-env.sh" (source file `deploy/compose/generate-env.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, line 75. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/generate-env.sh#L75. Accessed: Dec. 28, 2026.  
[24] A. Po, "server.js" (source file `apps/web/server.js`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 18–27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/server.js#L18-27. Accessed: Dec. 28, 2026.  
[25] A. Po, "ServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 43–52. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs#L43-52. Accessed: Dec. 28, 2026.  
[26] A. Po, "S3FileStorageProvider.cs" (source file `libs/src/Biergarten.Storage/S3FileStorageProvider.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Storage/S3FileStorageProvider.cs#L49. Accessed: Dec. 28, 2026.  
[27] A. Po, "auth" (directory `docs/web/diagrams/auth`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/diagrams/auth. Accessed: Dec. 28, 2026.  
[28] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 62–83. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L62-83. Accessed: Dec. 28, 2026.  
[29] A. Po, "Emails" (directory `apps/api/src/Biergarten.Api.Features/Emails`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Emails. Accessed: Dec. 28, 2026.  
[30] A. Po, "Locations" (directory `apps/api/src/Biergarten.Api.Features/Locations`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations. Accessed: Dec. 28, 2026.  
[31] A. Po, "AuthController.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 41. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs#L41. Accessed: Dec. 28, 2026.  
[32] A. Po, "AuthController.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 156–161. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs#L156-161. Accessed: Dec. 28, 2026.  
[33] A. Po, "BreweryController.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Controllers/BreweryController.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 213. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Controllers/BreweryController.cs#L213. Accessed: Dec. 28, 2026.  
[34] A. Po, "DeleteBrewery" (directory `apps/api/src/Biergarten.Api.Features/Breweries/Commands/DeleteBrewery`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Commands/DeleteBrewery. Accessed: Dec. 28, 2026.  
[35] A. Po, "Commands" (directory `apps/api/src/Biergarten.Api.Features/Locations/Commands`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations/Commands. Accessed: Dec. 28, 2026.  
[36] A. Po, "SliceBoundaryTests.cs" (source file `apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–28. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs#L20-28. Accessed: Dec. 28, 2026.  
[37] A. Po, "Biergarten.Data.csproj" (source file `libs/src/Biergarten.Data/Biergarten.Data.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 3–13. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Data/Biergarten.Data.csproj#L3-13. Accessed: Dec. 28, 2026.  
[38] A. Po, "Biergarten.Storage.csproj" (source file `libs/src/Biergarten.Storage/Biergarten.Storage.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 7–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Storage/Biergarten.Storage.csproj#L7-12. Accessed: Dec. 28, 2026.  
[39] A. Po, "Biergarten.Security.csproj" (source file `libs/src/Biergarten.Security/Biergarten.Security.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Security/Biergarten.Security.csproj#L3. Accessed: Dec. 28, 2026.  
[40] A. Po, "Biergarten.Api.Features.csproj" (source file `apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 11–16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj#L11-16. Accessed: Dec. 28, 2026.  
[41] A. Po, "Biergarten.Data.csproj" (source file `libs/src/Biergarten.Data/Biergarten.Data.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 3–10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Data/Biergarten.Data.csproj#L3-10. Accessed: Dec. 28, 2026.  
[42] A. Po, "UserAvatar.cs" (source file `apps/api/src/Biergarten.Api.Domain/Entities/UserAvatar.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 9. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Domain/Entities/UserAvatar.cs#L9. Accessed: Dec. 28, 2026.  
[43] A. Po, "UserAvatar.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserAvatar.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–21. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserAvatar.sql#L20-21. Accessed: Dec. 28, 2026.  
[44] A. Po, "Repository" (directory `apps/api/src/Biergarten.Api.Features/Beers/Repository`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository. Accessed: Dec. 28, 2026.  
[45] A. Po, "Repository" (directory `apps/api/src/Biergarten.Api.Features/Locations/Repository`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations/Repository. Accessed: Dec. 28, 2026.  
[46] A. Po, "Repository" (directory `apps/api/src/Biergarten.Api.Features/Users/Repository`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository. Accessed: Dec. 28, 2026.  
[47] A. Po, "IBreweryRatingRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/IBreweryRatingRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 6. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/IBreweryRatingRepository.cs#L6. Accessed: Dec. 28, 2026.  
[48] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 326–386. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L326-386. Accessed: Dec. 28, 2026.  
[49] A. Po, "backend.md" (source file `.claude/rules/backend.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 60–63. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.claude/rules/backend.md#L60-63. Accessed: Dec. 28, 2026.  
[50] A. Po, "Use integer keys for geography tables and drop RowVersion from reference tables (!927)," _The Biergarten App_, GitLab repository, commit a4d07d6e, Dec. 29, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/a4d07d6e60ec85d2269aad9f4fc064a1e9c77c2d  
[51] A. Po, "database.md" (source file `docs/web/database.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 79–82. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/database.md#L79-82. Accessed: Dec. 28, 2026.  
[52] A. Po, "brewery-detail.tsx" (source file `apps/web/app/features/breweries/routes/brewery-detail.tsx`), _The Biergarten App_, GitLab repository, commit 9894553d, line 94. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/features/breweries/routes/brewery-detail.tsx#L94. Accessed: Dec. 28, 2026.  
[53] A. Po, "filler-brewery-detail.ts" (source file `apps/web/app/features/breweries/utils/filler-brewery-detail.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 101–103. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/features/breweries/utils/filler-brewery-detail.ts#L101-103. Accessed: Dec. 28, 2026.  
[54] A. Po, "CommentItem.tsx" (source file `apps/web/app/features/breweries/components/detail/comments/CommentItem.tsx`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 23–25. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/features/breweries/components/detail/comments/CommentItem.tsx#L23-25. Accessed: Dec. 28, 2026.  
[55] A. Po, "IBeerStyleRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/IBeerStyleRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 8–19. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/IBeerStyleRepository.cs#L8-19. Accessed: Dec. 28, 2026.  
[56] A. Po, "LoadBeerStyles.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBeerStyles.sql`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBeerStyles.sql. Accessed: Dec. 28, 2026.  
[57] A. Po, "SqlWriteErrors.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 18–30. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs#L18-30. Accessed: Dec. 28, 2026.  
[58] A. Po, "Biergarten.Api.Features.csproj" (source file `apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–25. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj#L20-25. Accessed: Dec. 28, 2026.  
[59] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs#L20-27. Accessed: Dec. 28, 2026.  
[60] A. Po, "project-references.mmd" (source file `docs/web/diagrams/vertical-slice/project-references.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 26–33. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/diagrams/vertical-slice/project-references.mmd#L26-33. Accessed: Dec. 28, 2026.  
[61] A. Po, "Follows" (directory `apps/api/src/Biergarten.Api.Features/Users/Commands/Follows`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Follows. Accessed: Dec. 28, 2026.  
[62] A. Po, "BeerController.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 213–332. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs#L213-332. Accessed: Dec. 28, 2026.  
[63] A. Po, "UnhandledExceptionLoggingBehavior.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/Behaviors/UnhandledExceptionLoggingBehavior.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 47–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Common/Behaviors/UnhandledExceptionLoggingBehavior.cs#L47-49. Accessed: Dec. 28, 2026.  
[64] A. Po, "SqlWriteErrors.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 18. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs#L18. Accessed: Dec. 28, 2026.  
[65] A. Po, "GetPublicUserProfileByIdHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Queries/GetPublicUserProfileById/GetPublicUserProfileByIdHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Queries/GetPublicUserProfileById/GetPublicUserProfileByIdHandler.cs#L12. Accessed: Dec. 28, 2026.  
[66] A. Po, "SmtpEmailProvider.cs" (source file `apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 1. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs#L1. Accessed: Dec. 28, 2026.  
[67] A. Po, "Biergarten.Api.Features.csproj" (source file `apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 23–24. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj#L23-24. Accessed: Dec. 28, 2026.  
[68] A. Po, "EmailDispatcher.cs" (source file `apps/api/src/Biergarten.Api.Features/Emails/Services/EmailDispatcher.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 34–38. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Emails/Services/EmailDispatcher.cs#L34-38. Accessed: Dec. 28, 2026.  
[69] A. Po, "EmailDispatcher.cs" (source file `apps/api/src/Biergarten.Api.Features/Emails/Services/EmailDispatcher.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 55–59. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Emails/Services/EmailDispatcher.cs#L55-59. Accessed: Dec. 28, 2026.  
[70] A. Po, "routes.ts" (source file `apps/web/app/routes.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, line 11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/routes.ts#L11. Accessed: Dec. 28, 2026.  
[71] A. Po, "routes.ts" (source file `apps/web/app/routes.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, line 22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/routes.ts#L22. Accessed: Dec. 28, 2026.  
[72] A. Po, "user-profile.tsx" (source file `apps/web/app/features/users/routes/user-profile.tsx`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 36–42. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/features/users/routes/user-profile.tsx#L36-42. Accessed: Dec. 28, 2026.  
[73] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 188–201. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L188-201. Accessed: Dec. 28, 2026.  
[74] A. Po, "JwtInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 71–85. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs#L71-85. Accessed: Dec. 28, 2026.  
[75] A. Po, "JwtAuthenticationHandler.cs" (source file `apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 50–55. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs#L50-55. Accessed: Dec. 28, 2026.  
[76] A. Po, "ClaimsPrincipalExtensions.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/ClaimsPrincipalExtensions.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Common/ClaimsPrincipalExtensions.cs#L20-22. Accessed: Dec. 28, 2026.  
[77] A. Po, "JwtAuthenticationHandler.cs" (source file `apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 67–77. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs#L67-77. Accessed: Dec. 28, 2026.  
[78] A. Po, "GlobalException.cs" (source file `apps/api/src/Biergarten.Api/GlobalException.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 60–66. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/GlobalException.cs#L60-66. Accessed: Dec. 28, 2026.  
[79] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 157–161. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L157-161. Accessed: Dec. 28, 2026.  
[80] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 122–123. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L122-123. Accessed: Dec. 28, 2026.  
[81] A. Po, "AuthController.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 137–140. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Controllers/AuthController.cs#L137-140. Accessed: Dec. 28, 2026.  
[82] A. Po, "RefreshTokenValidator.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RefreshToken/RefreshTokenValidator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RefreshToken/RefreshTokenValidator.cs#L10. Accessed: Dec. 28, 2026.  
[83] A. Po, "JwtInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 71–77. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/JwtInfrastructure.cs#L71-77. Accessed: Dec. 28, 2026.  
[84] A. Po, "RefreshTokenRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 29. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs#L29. Accessed: Dec. 28, 2026.  
[85] A. Po, "UserRefreshToken.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 11–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql#L11-12. Accessed: Dec. 28, 2026.  
[86] A. Po, "ITokenInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/ITokenInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 3–8. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenInfrastructure.cs#L3-8. Accessed: Dec. 28, 2026.  
[87] A. Po, "JwtAuthenticationHandler.cs" (source file `apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 4. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Authentication/JwtAuthenticationHandler.cs#L4. Accessed: Dec. 28, 2026.  
[88] A. Po, "RegisterUserHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 56. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs#L56. Accessed: Dec. 28, 2026.  
[89] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 125. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L125. Accessed: Dec. 28, 2026.  
[90] A. Po, "RegisterUserHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 57. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs#L57. Accessed: Dec. 28, 2026.  
[91] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 126. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L126. Accessed: Dec. 28, 2026.  
[92] A. Po, "ResendConfirmationEmailHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/ResendConfirmationEmail/ResendConfirmationEmailHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 36. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/ResendConfirmationEmail/ResendConfirmationEmailHandler.cs#L36. Accessed: Dec. 28, 2026.  
[93] A. Po, "database.md" (source file `docs/web/database.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 348. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/database.md#L348. Accessed: Dec. 28, 2026.  
[94] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 19–34. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L19-34. Accessed: Dec. 28, 2026.  
[95] A. Po, "ITokenInfrastructure.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/ITokenInfrastructure.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 18. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenInfrastructure.cs#L18. Accessed: Dec. 28, 2026.  
[96] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 190–201. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L190-201. Accessed: Dec. 28, 2026.  
[97] A. Po, "UserRefreshToken.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 23–26. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql#L23-26. Accessed: Dec. 28, 2026.  
[98] A. Po, "UserCoverPhoto.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserCoverPhoto.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 19–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserCoverPhoto.sql#L19-22. Accessed: Dec. 28, 2026.  
[99] A. Po, "CreateUserProfileHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/CreateUserProfile/CreateUserProfileHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 4. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/CreateUserProfile/CreateUserProfileHandler.cs#L4. Accessed: Dec. 28, 2026.  
[100] A. Po, "RegisterUserHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs#L54. Accessed: Dec. 28, 2026.  
[101] A. Po, "ITokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 70. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs#L70. Accessed: Dec. 28, 2026.  
[102] A. Po, "RegisterUserHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 58. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/RegisterUser/RegisterUserHandler.cs#L58. Accessed: Dec. 28, 2026.  
[103] A. Po, "UpdatePasswordHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Account/UpdatePassword/UpdatePasswordHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 31–35. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Commands/Account/UpdatePassword/UpdatePasswordHandler.cs#L31-35. Accessed: Dec. 28, 2026.  
[104] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 147–211. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L147-211. Accessed: Dec. 28, 2026.  
[105] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 175–179. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L175-179. Accessed: Dec. 28, 2026.  
[106] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 100–105. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L100-105. Accessed: Dec. 28, 2026.  
[107] A. Po, "BeerRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 58–64. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs#L58-64. Accessed: Dec. 28, 2026.  
[108] A. Po, "schema.dbml" (source file `apps/database/Biergarten.Database.Application/schema.dbml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 93. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/schema.dbml#L93. Accessed: Dec. 28, 2026.  
[109] A. Po, "schema.dbml" (source file `apps/database/Biergarten.Database.Application/schema.dbml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 101. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/schema.dbml#L101. Accessed: Dec. 28, 2026.  
[110] A. Po, "schema.dbml" (source file `apps/database/Biergarten.Database.Application/schema.dbml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 198. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/schema.dbml#L198. Accessed: Dec. 28, 2026.  
[111] A. Po, "UserCredential.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Auth/UserCredential.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 46–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Auth/UserCredential.sql#L46-49. Accessed: Dec. 28, 2026.  
[112] A. Po, "FeaturedBrewery.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Brewery/FeaturedBrewery.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 38–39. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Brewery/FeaturedBrewery.sql#L38-39. Accessed: Dec. 28, 2026.  
[113] A. Po, "UserFollow.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserFollow.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 28–29. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserFollow.sql#L28-29. Accessed: Dec. 28, 2026.  
[114] A. Po, "docker-compose.prod.migrate.yaml" (source file `deploy/compose/docker-compose.prod.migrate.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.migrate.yaml#L22. Accessed: Dec. 28, 2026.  
[115] A. Po, "publish.sh" (source file `apps/database/Biergarten.Database.Application/publish.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, line 14. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/publish.sh#L14. Accessed: Dec. 28, 2026.  
[116] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 245. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L245. Accessed: Dec. 28, 2026.  
[117] A. Po, "UserFollowRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 45. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs#L45. Accessed: Dec. 28, 2026.  
[118] A. Po, "UserProfileRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 226. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs#L226. Accessed: Dec. 28, 2026.  
[119] A. Po, "RefreshTokenRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 91. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs#L91. Accessed: Dec. 28, 2026.  
[120] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 188. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L188. Accessed: Dec. 28, 2026.  
[121] A. Po, "LoadUsers.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 27–62. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql#L27-62. Accessed: Dec. 28, 2026.  
[122] A. Po, "BeerRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 443–452. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs#L443-452. Accessed: Dec. 28, 2026.  
[123] A. Po, "LocationRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 105–107. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs#L105-107. Accessed: Dec. 28, 2026.  
[124] A. Po, "UserProfileRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 30–32. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs#L30-32. Accessed: Dec. 28, 2026.  
[125] A. Po, "RefreshTokenRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 126–128. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs#L126-128. Accessed: Dec. 28, 2026.  
[126] A. Po, "CreateBeerHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Commands/CreateBeer/CreateBeerHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 38–41. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Commands/CreateBeer/CreateBeerHandler.cs#L38-41. Accessed: Dec. 28, 2026.  
[127] A. Po, "CreateBreweryHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery/CreateBreweryHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 44–47. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery/CreateBreweryHandler.cs#L44-47. Accessed: Dec. 28, 2026.  
[128] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 281–285. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L281-285. Accessed: Dec. 28, 2026.  
[129] A. Po, "SqlWriteErrors.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 25–26. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs#L25-26. Accessed: Dec. 28, 2026.  
[130] A. Po, "LocationRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 146–150. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs#L146-150. Accessed: Dec. 28, 2026.  
[131] A. Po, "LocationRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 194–198. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs#L194-198. Accessed: Dec. 28, 2026.  
[132] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 92–109. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L92-109. Accessed: Dec. 28, 2026.  
[133] A. Po, "BeerCommentRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 51–55. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs#L51-55. Accessed: Dec. 28, 2026.  
[134] A. Po, "UserProfile.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–23. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql#L20-23. Accessed: Dec. 28, 2026.  
[135] A. Po, "RefreshTokenRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 73–78. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs#L73-78. Accessed: Dec. 28, 2026.  
[136] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 429–433. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L429-433. Accessed: Dec. 28, 2026.  
[137] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 17–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L17-22. Accessed: Dec. 28, 2026.  
[138] A. Po, "write-design.md" (source file `docs/web/write-design.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 210–213. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/write-design.md#L210-213. Accessed: Dec. 28, 2026.  
[139] A. Po, "UserProfileRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 52–54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs#L52-54. Accessed: Dec. 28, 2026.  
[140] A. Po, "UserProfileRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 86–92. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs#L86-92. Accessed: Dec. 28, 2026.  
[141] A. Po, "UserFollowRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 83–84. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs#L83-84. Accessed: Dec. 28, 2026.  
[142] A. Po, "BeerRatingRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRatingRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 131–138. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRatingRepository.cs#L131-138. Accessed: Dec. 28, 2026.  
[143] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 268–271. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L268-271. Accessed: Dec. 28, 2026.  
[144] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 281–284. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L281-284. Accessed: Dec. 28, 2026.  
[145] A. Po, "BeerPost.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Beer/BeerPost.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 77–79. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Beer/BeerPost.sql#L77-79. Accessed: Dec. 28, 2026.  
[146] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 317. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L317. Accessed: Dec. 28, 2026.  
[147] A. Po, "UserFollow.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserFollow.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 52–54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserFollow.sql#L52-54. Accessed: Dec. 28, 2026.  
[148] A. Po, "BeerCommentRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 49–65. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs#L49-65. Accessed: Dec. 28, 2026.  
[149] A. Po, "UserFollowRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 38–48. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs#L38-48. Accessed: Dec. 28, 2026.  
[150] A. Po, "BeerRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 253–259. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs#L253-259. Accessed: Dec. 28, 2026.  
[151] A. Po, "PublicUserProfile.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/PublicUserProfile.feature`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 91–95. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Features/PublicUserProfile.feature#L91-95. Accessed: Dec. 28, 2026.  
[152] A. Po, "PublicUserProfile.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/PublicUserProfile.feature`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 175–179. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Features/PublicUserProfile.feature#L175-179. Accessed: Dec. 28, 2026.  
[153] A. Po, "UserSteps.cs" (source file `apps/api/tests/Biergarten.Api.Specs/Steps/UserSteps.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 227–264. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Steps/UserSteps.cs#L227-264. Accessed: Dec. 28, 2026.  
[154] A. Po, "BeerRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 171–219. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerRepository.cs#L171-219. Accessed: Dec. 28, 2026.  
[155] A. Po, "BeerCommentRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 121–136. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Beers/Repository/BeerCommentRepository.cs#L121-136. Accessed: Dec. 28, 2026.  
[156] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 358–367. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L358-367. Accessed: Dec. 28, 2026.  
[157] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 545–569. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L545-569. Accessed: Dec. 28, 2026.  
[158] A. Po, "GetFollowingHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Queries/GetFollowing/GetFollowingHandler.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 25–37. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Queries/GetFollowing/GetFollowingHandler.cs#L25-37. Accessed: Dec. 28, 2026.  
[159] A. Po, "social.mmd" (source file `docs/web/diagrams/database-schema/social.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/diagrams/database-schema/social.mmd#L16. Accessed: Dec. 28, 2026.  
[160] A. Po, "UserProfile.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 25–29. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql#L25-29. Accessed: Dec. 28, 2026.  
[161] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 199–200. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L199-200. Accessed: Dec. 28, 2026.  
[162] A. Po, "Dockerfile" (source file `apps/api/src/Biergarten.Api/Dockerfile`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 29–32. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Dockerfile#L29-32. Accessed: Dec. 28, 2026.  
[163] A. Po, "Dockerfile" (source file `apps/api/src/Biergarten.Api/Dockerfile`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 19–20. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Dockerfile#L19-20. Accessed: Dec. 28, 2026.  
[164] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 52. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L52. Accessed: Dec. 28, 2026.  
[165] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 101. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L101. Accessed: Dec. 28, 2026.  
[166] A. Po, "publish.sh" (source file `apps/database/Biergarten.Database.Application/publish.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 5–14. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Application/publish.sh#L5-14. Accessed: Dec. 28, 2026.  
[167] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–30. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.test.yaml#L6-30. Accessed: Dec. 28, 2026.  
[168] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 156–168. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.test.yaml#L156-168. Accessed: Dec. 28, 2026.  
[169] A. Po, "migrate.yml" (source file `deploy/ansible/roles/biergarten/tasks/migrate.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 1–16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/tasks/migrate.yml#L1-16. Accessed: Dec. 28, 2026.  
[170] A. Po, "docker-compose.prod.migrate.yaml" (source file `deploy/compose/docker-compose.prod.migrate.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 8–15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.migrate.yaml#L8-15. Accessed: Dec. 28, 2026.  
[171] A. Po, "deploy.yml" (source file `deploy/ansible/playbooks/deploy.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 8–9. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/playbooks/deploy.yml#L8-9. Accessed: Dec. 28, 2026.  
[172] A. Po, "ansible.md" (source file `docs/web/ansible.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 101–107. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/ansible.md#L101-107. Accessed: Dec. 28, 2026.  
[173] A. Po, "FeaturedBreweryBackgroundService.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 11–14. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs#L11-14. Accessed: Dec. 28, 2026.  
[174] A. Po, "FeaturedBreweryBackgroundService.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 35–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs#L35-49. Accessed: Dec. 28, 2026.  
[175] A. Po, "main.yml" (source file `deploy/ansible/roles/biergarten/tasks/main.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 18–38. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/tasks/main.yml#L18-38. Accessed: Dec. 28, 2026.  
[176] A. Po, "up_db.yml" (source file `deploy/ansible/roles/biergarten/tasks/up_db.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 2–7. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/tasks/up_db.yml#L2-7. Accessed: Dec. 28, 2026.  
[177] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 621. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L621. Accessed: Dec. 28, 2026.  
[178] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 162–166. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L162-166. Accessed: Dec. 28, 2026.  
[179] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 206–208. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L206-208. Accessed: Dec. 28, 2026.  
[180] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 20–25. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L20-25. Accessed: Dec. 28, 2026.  
[181] A. Po, "env.prod.j2" (source file `deploy/ansible/roles/biergarten/templates/env.prod.j2`), _The Biergarten App_, GitLab repository, commit 9894553d, line 2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/templates/env.prod.j2#L2. Accessed: Dec. 28, 2026.  
[182] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 223–231. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L223-231. Accessed: Dec. 28, 2026.  
[183] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 233–237. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.test.yaml#L233-237. Accessed: Dec. 28, 2026.  
[184] A. Po, "docker-compose.db.yaml" (source file `deploy/compose/docker-compose.db.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 51. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.db.yaml#L51. Accessed: Dec. 28, 2026.  
[185] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 131–137. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L131-137. Accessed: Dec. 28, 2026.  
[186] A. Po, "ansible.md" (source file `docs/web/ansible.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 101–103. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/ansible.md#L101-103. Accessed: Dec. 28, 2026.  
[187] A. Po, "compose" (directory `deploy/compose`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose. Accessed: Dec. 28, 2026.  
[188] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 242–253. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L242-253. Accessed: Dec. 28, 2026.  
[189] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 24. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L24. Accessed: Dec. 28, 2026.  
[190] A. Po, "biergarten.conf.j2" (source file `deploy/ansible/roles/biergarten_nginx/templates/biergarten.conf.j2`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 21–39. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten_nginx/templates/biergarten.conf.j2#L21-39. Accessed: Dec. 28, 2026.  
[191] A. Po, "nginx.yml" (source file `deploy/ansible/playbooks/nginx.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 1–13. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/playbooks/nginx.yml#L1-13. Accessed: Dec. 28, 2026.  
[192] A. Po, "Add Ansible deploy and reset playbooks for the VPS (#575)," _The Biergarten App_, GitLab repository, commit 18e948cd, Nov. 08, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/18e948cddebda400747b6c3cbf2dd6e857d6b394  
[193] A. Po, "dev.mmd" (source file `docs/web/diagrams/deployment/dev.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 32. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/diagrams/deployment/dev.mmd#L32. Accessed: Dec. 28, 2026.  
[194] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 175–180. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L175-180. Accessed: Dec. 28, 2026.  
[195] A. Po, "UserAccountProvisioner.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 26. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs#L26. Accessed: Dec. 28, 2026.  
[196] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 202–221. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L202-221. Accessed: Dec. 28, 2026.  
[197] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 191–195. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L191-195. Accessed: Dec. 28, 2026.  
[198] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 116–120. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L116-120. Accessed: Dec. 28, 2026.  
[199] A. Po, "Biergarten.slnx" (source file `Biergarten.slnx`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 30–32. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/Biergarten.slnx#L30-32. Accessed: Dec. 28, 2026.  
[200] A. Po, "tests.yml" (source file `.gitlab/ci/tests.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 94–129. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/tests.yml#L94-129. Accessed: Dec. 28, 2026.  
[201] A. Po, "Dockerfile" (source file `apps/api/tests/Dockerfile`), _The Biergarten App_, GitLab repository, commit 9894553d, line 16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Dockerfile#L16. Accessed: Dec. 28, 2026.  
[202] A. Po, "pipeline-tests.sh" (source file `.gitlab/ci/scripts/pipeline-tests.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 51–53. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/pipeline-tests.sh#L51-53. Accessed: Dec. 28, 2026.  
[203] A. Po, "testing.md" (source file `docs/web/testing.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 96. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/testing.md#L96. Accessed: Dec. 28, 2026.  
[204] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 44–57. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L44-57. Accessed: Dec. 28, 2026.  
[205] A. Po, "package.json" (source file `apps/web/package.json`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 39–73. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/package.json#L39-73. Accessed: Dec. 28, 2026.  
[206] A. Po, "package-lock.json" (source file `apps/web/package-lock.json`), _The Biergarten App_, GitLab repository, commit 9894553d, line 8501. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/package-lock.json#L8501. Accessed: Dec. 28, 2026.  
[207] A. Po, "vite.config.ts" (source file `apps/web/vite.config.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 32–41. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/vite.config.ts#L32-41. Accessed: Dec. 28, 2026.  
[208] A. Po, "playwright.storybook.config.ts" (source file `apps/web/playwright.storybook.config.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–20. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/playwright.storybook.config.ts#L6-20. Accessed: Dec. 28, 2026.  
[209] A. Po, "Dockerfile" (source file `apps/api/tests/Biergarten.Api.Specs/Dockerfile`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Dockerfile. Accessed: Dec. 28, 2026.  
[210] A. Po, "Directory.Build.props" (source file `Directory.Build.props`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 12–26. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/Directory.Build.props#L12-26. Accessed: Dec. 28, 2026.  
[211] A. Po, "cobertura-to-markdown.sh" (source file `.gitlab/ci/scripts/cobertura-to-markdown.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 10–11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/cobertura-to-markdown.sh#L10-11. Accessed: Dec. 28, 2026.  
[212] A. Po, "Directory.Packages.props" (source file `Directory.Packages.props`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/Directory.Packages.props. Accessed: Dec. 28, 2026.  
[213] A. Po, "Registration.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/Registration.feature`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–13. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Features/Registration.feature#L6-13. Accessed: Dec. 28, 2026.  
[214] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 21. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L21. Accessed: Dec. 28, 2026.  
[215] A. Po, "Login.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/Login.feature`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/tests/Biergarten.Api.Specs/Features/Login.feature#L6-12. Accessed: Dec. 28, 2026.  
[216] A. Po, "pipeline-tests.sh" (source file `.gitlab/ci/scripts/pipeline-tests.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 17–54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/pipeline-tests.sh#L17-54. Accessed: Dec. 28, 2026.  
[217] A. Po, ".gitlab-ci.yml" (source file `.gitlab-ci.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab-ci.yml#L12. Accessed: Dec. 28, 2026.  
[218] A. Po, ".gitlab-ci.yml" (source file `.gitlab-ci.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 14. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab-ci.yml#L14. Accessed: Dec. 28, 2026.  
[219] A. Po, "docs.yml" (source file `.gitlab/ci/docs.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 7–15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/docs.yml#L7-15. Accessed: Dec. 28, 2026.  
[220] A. Po, "branch-policy.yml" (source file `.gitlab/ci/branch-policy.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/branch-policy.yml#L3. Accessed: Dec. 28, 2026.  
[221] A. Po, "frontend-tests.sh" (source file `.gitlab/ci/scripts/frontend-tests.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 9–11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/frontend-tests.sh#L9-11. Accessed: Dec. 28, 2026.  
[222] A. Po, "runner-docker-prune.sh" (source file `.gitlab/ci/scripts/runner-docker-prune.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, line 7. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/runner-docker-prune.sh#L7. Accessed: Dec. 28, 2026.  
[223] A. Po, "generate-env.sh" (source file `deploy/compose/generate-env.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, line 54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/generate-env.sh#L54. Accessed: Dec. 28, 2026.  
[224] A. Po, "compose-tests-prepare.sh" (source file `.gitlab/ci/scripts/compose-tests-prepare.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, line 8. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/compose-tests-prepare.sh#L8. Accessed: Dec. 28, 2026.  
[225] A. Po, "branch-policy.yml" (source file `.gitlab/ci/branch-policy.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 1–2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/branch-policy.yml#L1-2. Accessed: Dec. 28, 2026.  
[226] A. Po, "Document how to get the Ansible inventory and vault from the CI variables (!913)," _The Biergarten App_, GitLab repository, commit 276bf6f4, Dec. 20, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/276bf6f40ae3879ec11343ccf6ed5cff9a21f22a  
[227] A. Po, "ansible.md" (source file `docs/web/ansible.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 4. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/ansible.md#L4. Accessed: Dec. 28, 2026.  
[228] A. Po, "inventory.ini.example" (source file `deploy/ansible/inventory.ini.example`), _The Biergarten App_, GitLab repository, commit 9894553d, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/inventory.ini.example#L3. Accessed: Dec. 28, 2026.  
[229] A. Po, ".env.example" (source file `deploy/compose/.env.example`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 84–86. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/.env.example#L84-86. Accessed: Dec. 28, 2026.  
[230] A. Po, "vars.yml" (source file `deploy/ansible/group_vars/webservers/vars.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 25–52. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/group_vars/webservers/vars.yml#L25-52. Accessed: Dec. 28, 2026.  
[231] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 58–60. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L58-60. Accessed: Dec. 28, 2026.  
[232] A. Po, "Rotate the featured brewery daily in a background service (!918)," _The Biergarten App_, GitLab repository, commit b4005f59, Dec. 27, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/b4005f59ee772c2b3c224ff89f1f2b602b8a97c3  
[233] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 84–102. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L84-102. Accessed: Dec. 28, 2026.  
[234] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 114–115. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L114-115. Accessed: Dec. 28, 2026.  
[235] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 139–142. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.prod.yaml#L139-142. Accessed: Dec. 28, 2026.  
[236] A. Po, "preflight.yml" (source file `deploy/ansible/roles/biergarten/tasks/preflight.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 30–40. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/tasks/preflight.yml#L30-40. Accessed: Dec. 28, 2026.  
[237] A. Po, "auth.server.ts" (source file `apps/web/app/features/auth/auth.server.ts`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 57–68. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/web/app/features/auth/auth.server.ts#L57-68. Accessed: Dec. 28, 2026.  
[238] A. Po, "FeaturesUsersServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/DependencyInjection/FeaturesUsersServiceCollectionExtensions.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 33–38. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api.Features/Users/DependencyInjection/FeaturesUsersServiceCollectionExtensions.cs#L33-38. Accessed: Dec. 28, 2026.  
[239] A. Po, "ServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 43–49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs#L43-49. Accessed: Dec. 28, 2026.  
[240] A. Po, "Dockerfile" (source file `apps/api/src/Biergarten.Api/Dockerfile`), _The Biergarten App_, GitLab repository, commit 9894553d, line 5. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/api/src/Biergarten.Api/Dockerfile#L5. Accessed: Dec. 28, 2026.  
[241] A. Po, "Migrate CI/CD and repository config to GitLab (!861)," _The Biergarten App_, GitLab repository, commit c42143bf, Dec. 05, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/c42143bfe3272c210e8af7ec7bdbe6cfda01e4eb  
[242] A. Po, "Name compose services and images after the apps (#769)," _The Biergarten App_, GitLab repository, commit 9855e9da, Nov. 25, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/9855e9dadce3c5d7ef738910a72bcfb39162c663  
[243] A. Po, "main.yml" (source file `deploy/ansible/roles/biergarten_nginx/tasks/main.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 22–34. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten_nginx/tasks/main.yml#L22-34. Accessed: Dec. 28, 2026.  
[244] A. Po, "main.yml" (source file `deploy/ansible/roles/biergarten_nginx/tasks/main.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 46–47. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten_nginx/tasks/main.yml#L46-47. Accessed: Dec. 28, 2026.  
[245] A. Po, "vhost.yml" (source file `deploy/ansible/roles/biergarten_nginx/tasks/vhost.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 17–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten_nginx/tasks/vhost.yml#L17-22. Accessed: Dec. 28, 2026.  
[246] A. Po, "ansible.cfg" (source file `deploy/ansible/ansible.cfg`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 10–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/ansible.cfg#L10-12. Accessed: Dec. 28, 2026.  
[247] A. Po, "preflight.yml" (source file `deploy/ansible/roles/biergarten/tasks/preflight.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 42–44. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/roles/biergarten/tasks/preflight.yml#L42-44. Accessed: Dec. 28, 2026.  
[248] A. Po, "Document how to prepare the deploy host (!880)," _The Biergarten App_, GitLab repository, commit 6e490191, Dec. 12, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/6e490191cc12ef94ef9d3bf869386e2b9c44c92b  
[249] A. Po, "Deploy production as a user without root (!891)," _The Biergarten App_, GitLab repository, commit a5b872f2, Dec. 15, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/a5b872f27c1577e6b3127a3d9a26765d06f56887  
[250] A. Po, "deploy.yml" (source file `.gitlab/ci/deploy.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 9–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/deploy.yml#L9-12. Accessed: Dec. 28, 2026.  
[251] A. Po, "deploy-production.sh" (source file `.gitlab/ci/scripts/deploy-production.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 5–10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/deploy-production.sh#L5-10. Accessed: Dec. 28, 2026.  
[252] A. Po, "nginx.yml" (source file `deploy/ansible/playbooks/nginx.yml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 1–8. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/ansible/playbooks/nginx.yml#L1-8. Accessed: Dec. 28, 2026.  
[253] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 97–99. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L97-99. Accessed: Dec. 28, 2026.  
[254] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 124–126. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/deploy/compose/docker-compose.dev.yaml#L124-126. Accessed: Dec. 28, 2026.  
[255] A. Po, "ConfigurationKeys.cs" (source file `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 42–45. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/libs/src/Biergarten.Configuration/ConfigurationKeys.cs#L42-45. Accessed: Dec. 28, 2026.  
[256] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 15–16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L15-16. Accessed: Dec. 28, 2026.  
[257] A. Po, "astro.config.mjs" (source file `apps/docs/astro.config.mjs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 89. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/docs/astro.config.mjs#L89. Accessed: Dec. 28, 2026.  
[258] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 146–151. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L146-151. Accessed: Dec. 28, 2026.  
[259] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 163–168. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L163-168. Accessed: Dec. 28, 2026.  
[260] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 170–172. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L170-172. Accessed: Dec. 28, 2026.  
[261] A. Po, "PipelineCommand.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 109–126. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs#L109-126. Accessed: Dec. 28, 2026.  
[262] A. Po, "CuratedDataFilePaths.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedDataFilePaths.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 23–47. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedDataFilePaths.cs#L23-47. Accessed: Dec. 28, 2026.  
[263] A. Po, "PipelineCommand.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 165–169. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs#L165-169. Accessed: Dec. 28, 2026.  
[264] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 38–40. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L38-40. Accessed: Dec. 28, 2026.  
[265] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 201–210. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L201-210. Accessed: Dec. 28, 2026.  
[266] A. Po, "UserAccountProvisioner.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 18–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs#L18-22. Accessed: Dec. 28, 2026.  
[267] A. Po, "PipelineCommand.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 72–73. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Cli/PipelineCommand.cs#L72-73. Accessed: Dec. 28, 2026.  
[268] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 56–63. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L56-63. Accessed: Dec. 28, 2026.  
[269] A. Po, "MockDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/MockDataGenerator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 170–174. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/MockDataGenerator.cs#L170-174. Accessed: Dec. 28, 2026.  
[270] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 71–85. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L71-85. Accessed: Dec. 28, 2026.  
[271] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 47–52. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L47-52. Accessed: Dec. 28, 2026.  
[272] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 236–237. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L236-237. Accessed: Dec. 28, 2026.  
[273] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 440–443. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L440-443. Accessed: Dec. 28, 2026.  
[274] A. Po, "WikipediaEnrichmentService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 164–165. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs#L164-165. Accessed: Dec. 28, 2026.  
[275] A. Po, "WikipediaEnrichmentService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 42–43. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs#L42-43. Accessed: Dec. 28, 2026.  
[276] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 192–207. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L192-207. Accessed: Dec. 28, 2026.  
[277] A. Po, "RequestThrottle.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/RequestThrottle.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 7–11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/RequestThrottle.cs#L7-11. Accessed: Dec. 28, 2026.  
[278] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 105–112. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L105-112. Accessed: Dec. 28, 2026.  
[279] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 167–171. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L167-171. Accessed: Dec. 28, 2026.  
[280] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 174–175. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L174-175. Accessed: Dec. 28, 2026.  
[281] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 216–227. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L216-227. Accessed: Dec. 28, 2026.  
[282] A. Po, "Orchestration" (directory `apps/pipeline/src/Biergarten.Pipeline/Orchestration`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration. Accessed: Dec. 28, 2026.  
[283] A. Po, "LoadUsers.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 35–62. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql#L35-62. Accessed: Dec. 28, 2026.  
[284] A. Po, "LoadUsers.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 32–33. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadUsers.sql#L32-33. Accessed: Dec. 28, 2026.  
[285] A. Po, "LoadBreweries.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBreweries.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 24–25. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBreweries.sql#L24-25. Accessed: Dec. 28, 2026.  
[286] A. Po, "seed-backup.md" (source file `docs/pipeline/seed-backup.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 276–279. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/seed-backup.md#L276-279. Accessed: Dec. 28, 2026.  
[287] A. Po, ".gitignore" (source file `.gitignore`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 362–364. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitignore#L362-364. Accessed: Dec. 28, 2026.  
[288] A. Po, "publish-transform-load.sh" (source file `.gitlab/ci/scripts/publish-transform-load.sh`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 8–9. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/ci/scripts/publish-transform-load.sh#L8-9. Accessed: Dec. 28, 2026.  
[289] A. Po, "Default.md" (source file `.gitlab/merge_request_templates/Default.md`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/.gitlab/merge_request_templates/Default.md. Accessed: Dec. 28, 2026.  
[290] A. Po, "docker.md" (source file `docs/web/docker.md`), _The Biergarten App_, GitLab repository, commit 9894553d, line 388. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/web/docker.md#L388. Accessed: Dec. 28, 2026.  
[291] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 207–208. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L207-208. Accessed: Dec. 28, 2026.  
[292] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 354–358. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L354-358. Accessed: Dec. 28, 2026.  
[293] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 222–233. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L222-233. Accessed: Dec. 28, 2026.  
[294] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 267–284. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L267-284. Accessed: Dec. 28, 2026.  
[295] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 163–172. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L163-172. Accessed: Dec. 28, 2026.  
[296] A. Po, "UserIdentity.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/UserIdentity.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 43–54. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/UserIdentity.cs#L43-54. Accessed: Dec. 28, 2026.  
[297] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 24–35. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L24-35. Accessed: Dec. 28, 2026.  
[298] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 403–407. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L403-407. Accessed: Dec. 28, 2026.  
[299] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 180. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L180. Accessed: Dec. 28, 2026.  
[300] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 78–112. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L78-112. Accessed: Dec. 28, 2026.  
[301] A. Po, "IDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/IDataGenerator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 31–35. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/IDataGenerator.cs#L31-35. Accessed: Dec. 28, 2026.  
[302] A. Po, "Save generation prompts in the pipeline database (#822)," _The Biergarten App_, GitLab repository, commit acefe0ca, Dec. 01, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/acefe0ca127b2cedfaa6d21a11a3643abd919d37  
[303] A. Po, "CuratedJsonDataService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 243–247. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs#L243-247. Accessed: Dec. 28, 2026.  
[304] A. Po, "class.mmd" (source file `docs/pipeline/diagrams/planned/class.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 97–102. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/diagrams/planned/class.mmd#L97-102. Accessed: Dec. 28, 2026.  
[305] A. Po, "BreweryRecord.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Breweries/BreweryRecord.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Breweries/BreweryRecord.cs#L6-11. Accessed: Dec. 28, 2026.  
[306] A. Po, "WikipediaEnrichmentService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 46–60. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs#L46-60. Accessed: Dec. 28, 2026.  
[307] A. Po, "fetch-wikidata-names.py" (source file `apps/pipeline/scripts/fetch-wikidata-names.py`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 109–123. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/scripts/fetch-wikidata-names.py#L109-123. Accessed: Dec. 28, 2026.  
[308] A. Po, "IBreweryOwnerStrategy.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/IBreweryOwnerStrategy.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 6. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/IBreweryOwnerStrategy.cs#L6. Accessed: Dec. 28, 2026.  
[309] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 153. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L153. Accessed: Dec. 28, 2026.  
[310] A. Po, "BeerSelectionStrategy.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/BeerSelectionStrategy.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 6–34. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/BeerSelectionStrategy.cs#L6-34. Accessed: Dec. 28, 2026.  
[311] A. Po, "Assign an owner to each brewery in the pipeline (#820)," _The Biergarten App_, GitLab repository, commit a7ac7559, Dec. 01, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/a7ac75590e32f5fee4ef52afeab17642d3d4b94e  
[312] A. Po, "Generate beers per brewery in the pipeline (#732)," _The Biergarten App_, GitLab repository, commit f35e726e, Nov. 22, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/f35e726e7d95f84e9f580d2b07ce0724ccd71132  
[313] A. Po, "StagingBrewery.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Synonyms/Load/StagingBrewery.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, line 1. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.ApplicationStaging/Synonyms/Load/StagingBrewery.sql#L1. Accessed: Dec. 28, 2026.  
[314] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 60–76. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L60-76. Accessed: Dec. 28, 2026.  
[315] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 247. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L247. Accessed: Dec. 28, 2026.  
[316] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 322. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L322. Accessed: Dec. 28, 2026.  
[317] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 228–446. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L228-446. Accessed: Dec. 28, 2026.  
[318] A. Po, "activity.mmd" (source file `docs/pipeline/diagrams/planned/activity.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 23. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/diagrams/planned/activity.mmd#L23. Accessed: Dec. 28, 2026.  
[319] A. Po, "activity.mmd" (source file `docs/pipeline/diagrams/planned/activity.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 62. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/diagrams/planned/activity.mmd#L62. Accessed: Dec. 28, 2026.  
[320] A. Po, "activity.mmd" (source file `docs/pipeline/diagrams/planned/activity.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 57. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/diagrams/planned/activity.mmd#L57. Accessed: Dec. 28, 2026.  
[321] A. Po, "activity.mmd" (source file `docs/pipeline/diagrams/planned/activity.mmd`), _The Biergarten App_, GitLab repository, commit 9894553d, line 150. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/diagrams/planned/activity.mmd#L150. Accessed: Dec. 28, 2026.  
[322] A. Po, "Brewery.sql" (source file `apps/database/Biergarten.Database.Pipeline/Tables/Generated/Brewery.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, line 26. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Pipeline/Tables/Generated/Brewery.sql#L26. Accessed: Dec. 28, 2026.  
[323] A. Po, "User.sql" (source file `apps/database/Biergarten.Database.Pipeline/Tables/Generated/User.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, line 24. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Pipeline/Tables/Generated/User.sql#L24. Accessed: Dec. 28, 2026.  
[324] A. Po, "User.sql" (source file `apps/database/Biergarten.Database.Pipeline/Tables/Generated/User.sql`), _The Biergarten App_, GitLab repository, commit 9894553d, line 27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/database/Biergarten.Database.Pipeline/Tables/Generated/User.sql#L27. Accessed: Dec. 28, 2026.  
[325] A. Po, "UserAccountProvisioner.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 18–19. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/UserAccountProvisioner.cs#L18-19. Accessed: Dec. 28, 2026.  
[326] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, line 243. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L243. Accessed: Dec. 28, 2026.  
[327] A. Po, "Biergarten.Pipeline.csproj" (source file `apps/pipeline/src/Biergarten.Pipeline/Biergarten.Pipeline.csproj`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 29–64. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Biergarten.Pipeline.csproj#L29-64. Accessed: Dec. 28, 2026.  
[328] A. Po, "Add future plans, new design, and ethics document updates to Pipeline (#212)," _The Biergarten App_, GitLab repository, commit e8c5b8a8, Apr. 27, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/e8c5b8a80ca1edcecc363f65ca895e3611f412c1  
[329] A. Po, "Pipeline: Add LLM and mocked user generation to the pipeline (#230)," _The Biergarten App_, GitLab repository, commit b20852bc, Jul. 01, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/b20852bcd440b2eefe2228f52b8e831cffbef22c  
[330] A. Po, "Documentation updates (#236)," _The Biergarten App_, GitLab repository, commit b27b5bdb, Aug. 04, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/b27b5bdb40a1dddf0dcb211c2b7dab8823cb9cf7  
[331] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 175–179. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L175-179. Accessed: Dec. 28, 2026.  
[332] A. Po, "CuratedJsonDataService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 295–305. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs#L295-305. Accessed: Dec. 28, 2026.  
[333] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 491–524. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L491-524. Accessed: Dec. 28, 2026.  
[334] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 744–747. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L744-747. Accessed: Dec. 28, 2026.  
[335] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 838–852. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L838-852. Accessed: Dec. 28, 2026.  
[336] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 973–981. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L973-981. Accessed: Dec. 28, 2026.  
[337] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 687–689. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L687-689. Accessed: Dec. 28, 2026.  
[338] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), _The Biergarten App_, GitLab repository, commit 9894553d, lines 877–879. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/docs/pipeline/ethics-and-known-issues.md#L877-879. Accessed: Dec. 28, 2026.  
[339] A. Po, "Biergarten.Database.Pipeline.bak" (source file `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/seed/Biergarten.Database.Pipeline.bak. Accessed: Dec. 28, 2026.  
[340] A. Po, "locations.json" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/locations.json`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/locations.json. Accessed: Dec. 28, 2026.  
[341] A. Po, "Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak" (source file `apps/pipeline/seed/archive/Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak`), _The Biergarten App_, GitLab repository, commit 9894553d. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/9894553dd0f82a7f1484ae77874c1119b54a1113/apps/pipeline/seed/archive/Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak. Accessed: Dec. 28, 2026.
