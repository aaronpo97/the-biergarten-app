# Documentation audit summary

Commit: `0cfa05d2`. Date: 2026-12-28.
Scope: 63 doc files (about 10,200 lines) in 9 groups. `docs/web/domain-leakage.md` is an addition to the skill's group table (group 02).
Agents: 9 subagents on the `sonnet` alias.

## Problem rows per verdict

| Verdict | Rows |
| --- | --- |
| INCORRECT | 15 |
| STALE | 18 |
| PARTIAL | 70 |
| UNVERIFIABLE | 22 |

## Most serious problems

1. Several docs name projects that do not exist: `Shared.*`, `Shared.*.Tests`, `Features.Tests.Common`, `Biergarten.Api.Features.Tests.Common`, `Biergarten.Api.Features.Users` (README, docker, deployment, testing, architecture).
2. `docs/pipeline/index.md` repo-layout rows use a `Database.Pipeline.Generation` path that does not exist.
3. `docs/pipeline/diagrams/current/*.mmd` and `planned/class.mmd` omit the Beer stage and describe finished work as planned.
4. `docs/web/testing.md` has a dead `dotnet test` command and a coverage table of six removed test projects.
5. `docs/web/domain-leakage.md` counts "eight places"; the code has 13.
6. `docs/web/docker.md` volume-prefix claim (`web_`) is wrong; dev and test use `biergarten-dev` and `biergarten-test`.
7. `docs/pipeline/roadmap.md` lists beer generation and load as future work; both exist.


# Audit 01: intro and setup docs (commit 0cfa05d2)

### README.md

Summary: 70 statements checked; 1 incorrect, 0 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | README.md:131-133 | `libs/ src/ Shared.*, Domain.*, Configuration, Biergarten.Data`; `tests/ Shared.*.Tests` | INCORRECT | `libs/src` holds `Biergarten.Configuration`, `Biergarten.Data`, `Biergarten.Security` and `Biergarten.Storage`. There are no `Shared.*` or `Domain.*` projects. `libs/tests` holds only `Biergarten.Storage.Tests`. [1] Fix: list `Biergarten.Configuration`, `Biergarten.Data`, `Biergarten.Security`, `Biergarten.Storage` and `Biergarten.Storage.Tests`. |
| 2 | README.md:124-125 | `src/: Biergarten.Api (host), Features.* (vertical slices)` | PARTIAL | The API has four projects: `Biergarten.Api`, `Biergarten.Api.Domain`, `Biergarten.Api.EmailTemplates` and one `Biergarten.Api.Features` project. The slices are folders inside it, not `Features.*` projects. [2] Fix: name the four projects. |
| 3 | README.md:126 | `pipeline/ src/: seed-data generator + transform-load; tests/` | PARTIAL | Correct in outline. The names are `Biergarten.Pipeline` and `Biergarten.Pipeline.TransformLoad`. Optional detail, no fix needed. [3] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| README.md:3-11 | Platform features (JWT auth, email confirmation, refresh-token reissue, brewery search, LLM pipeline with OpenAI or a local endpoint) |
| README.md:15-18 | Layout of `apps/api`, `apps/pipeline`, `apps/database`, `libs/`, root `Biergarten.slnx`, `apps/web` |
| README.md:27-38 | All linked doc files exist (`getting-started`, `architecture`, `database`, `docker`, `testing`, `environment-variables`, `token-validation`, `pipeline/index`, `ethics-and-known-issues`) |
| README.md:44-49 | .NET 10, React 19, React Router 8, Mailpit and SeaweedFS in dev compose |
| README.md:53-62 | SQL Server 2025 image, sqlpackage, Vite 7, Tailwind 4, DaisyUI 5, Storybook 10, Leaflet, xUnit, Reqnroll, AwesomeAssertions, Moq, Argon2id, HS256 JWT |
| README.md:66-68 | .NET SDK 10 (`global.json` 10.0.101), Node 22 (Dockerfiles use `node:22-alpine`) |
| README.md:80-91 | Clone, `generate-env.sh .env.dev`, dev compose command; script randomizes secrets; anchor `#generating-an-env-file` exists |
| README.md:95-99 | Ports 3000, 8080 `/swagger`, 8080 `/health`, 8025, 8333 |
| README.md:104-116 | `npm run dev`, `storybook`, `test:storybook`, `test:storybook:playwright` exist in `apps/web/package.json` |
| README.md:121-122, 127-130, 135-139 | `Biergarten.slnx`, `Directory.*.props`, `global.json`, `apps/database` projects, `apps/web`, `apps/docs` Starlight, `docs/web` and `docs/pipeline`, `deploy/compose`, `deploy/ansible` |
| README.md:144-151 | Test env commands and service names `api-specs`, `unit-tests`, `web-tests` |
| README.md:153-158 | One-shot jobs `schema-application`, `schema-pipeline`, `schema-application-staging`, `pipeline`, `pipeline-transform-load` exist in the test compose file |
| README.md:160-165 | `.gitlab/ci/tests.yml` exists; MR path filters; `development` pushes run all suites |
| README.md:171-174 | Variable names exist in code and compose |
| README.md:184-193 | Branch strategy; `docs/web/branching.md` exists |
| README.md:202 | `LICENSE.md` exists |

### docs/index.mdx

Summary: 12 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/index.mdx:14-16 | Links to `web/architecture/`, `web/getting-started/`, `pipeline/` resolve to existing pages |
| docs/index.mdx:22 | Mermaid sources under `diagrams/` (`docs/web/diagrams`, `docs/pipeline/diagrams`) |
| docs/index.mdx:26-32 | `doc-drift` and `doc-audit` skills exist in `.claude/skills/`; CI job `doc-drift-map` exists and runs `doc-drift-map-check.sh` |
| docs/index.mdx:36 | `pipeline/ethics-and-known-issues/` exists |

### docs/web/getting-started.md

Summary: 58 statements checked; 0 incorrect, 1 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/getting-started.md:57 | `Java 8+ if you want to regenerate PlantUML diagrams` | STALE | The repo has no PlantUML sources. Diagrams are Mermaid. The `.puml` files were removed in [4]. No file mentions PlantUML except this line. [5] Fix: delete the prerequisite. |
| 2 | docs/web/getting-started.md:192-196 | `export DB_SERVER="localhost,1433"` for the manual setup | PARTIAL | Valid for a self-run SQL Server. When the repo compose files provide SQL Server, the host port is 1434 (`SQLSERVER_HOST_PORT`, default 1434). [6] Fix: add a note that the compose SQL Server listens on `localhost,1434`. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/getting-started.md:48-50 | Backend in `apps/` and `libs/`, one root `Biergarten.slnx`, frontend in `apps/web` |
| docs/web/getting-started.md:54-56 | .NET SDK 10+, Node 22+, Docker |
| docs/web/getting-started.md:64-79 | Clone URL, `generate-env.sh .env.dev`, generated secrets versus plain copy |
| docs/web/getting-started.md:85-109 | Template values (`DB_SERVER=sqlserver,1433`, `DB_NAME`, `DB_USER=sa`, `PIPELINE_DB_NAME`, `WEBSITE_BASE_URL`, `SMTP_*`, `SEAWEEDFS_*`, `my-bucket`); the script randomizes `DB_PASSWORD`, three token secrets, `SESSION_SECRET`, SeaweedFS key pair. `SMTP_HOST`, `SMTP_PORT`, `SMTP_FROM_EMAIL` have no default; four SeaweedFS values required |
| docs/web/getting-started.md:111-113 | Link to environment-variables and anchor `#generating-an-env-file` exist |
| docs/web/getting-started.md:118-123 | Dev compose command; services SQL Server, schema publish, seeding, API, `web`, Mailpit, SeaweedFS |
| docs/web/getting-started.md:127-133 | Endpoint table: 3000, 8080 `/swagger`, `/health`, 8025, 8333 |
| docs/web/getting-started.md:138-150 | `npm run dev`; `API_BASE_URL` and `SESSION_SECRET` read in `auth.server.ts`; `web` container serves 3000; Vite default 5173 |
| docs/web/getting-started.md:154-159 | `npm run storybook` on port 6006 |
| docs/web/getting-started.md:166-168 | Compose `logs -f`, `down`, `down -v` |
| docs/web/getting-started.md:175-179 | `lint`, `typecheck`, `format:check`, `test:storybook`, `test:storybook:playwright` scripts exist |
| docs/web/getting-started.md:188-189 | API accepts `DB_CONNECTION_STRING` or the four `DB_*` parts; `Biergarten.Pipeline.TransformLoad` reads only the four parts (`TryGetStandardDbConnectionString`) |
| docs/web/getting-started.md:197-204 | Variable names match `ConfigurationKeys` |
| docs/web/getting-started.md:209-211 | Three SQL projects: app schema, `Load` schema (ApplicationStaging), Pipeline schema in a second database |
| docs/web/getting-started.md:215-243 | `microsoft.sqlpackage` tool, project paths, `PipelineDbName` SqlCmd variable, `--mocked --truncate --connection-string` options, TransformLoad project path |
| docs/web/getting-started.md:249 | `apps/api/src/Biergarten.Api/Biergarten.Api.csproj` exists |
| docs/web/getting-started.md:254-256 | Links to architecture, testing, docker exist |

### docs/web/environment-variables.md

Summary: 118 statements checked; 0 incorrect, 0 stale, 4 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/environment-variables.md:26-27 | `keys named as constants in Configuration/ConfigurationKeys.cs` | PARTIAL | The file is `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`. [7] Fix: use the full path. |
| 2 | docs/web/environment-variables.md:163 | `Defined in TokenServiceExpirationHours class` | PARTIAL | The class exists, but the 21-day value is stored as 504 hours. Values match the doc (1 h, 504 h, 0.5 h). Fix: add the full path. [8] |
| 3 | docs/web/environment-variables.md:408-413 | `Docker Compose Mapping` lists four compose files | PARTIAL | `docker-compose.prod.migrate.yaml` and `docker-compose.db.yaml` also read env files (`.env.prod`, `.env.dev`). [9] [10] Fix: add both rows. |
| 4 | docs/web/environment-variables.md:451 | `ASPNETCORE_ENVIRONMENT` `Required: Yes` | PARTIAL | ASP.NET Core defaults to `Production` when the variable is unset; the compose files set it. The code reads it only through `app.Environment`. [11] Fix: write "No (defaults to Production)". |

Additional note (not a verdict): `SQLSERVER_HOST_PORT` (`.env.example:28`, `docker-compose.db.yaml:17`) and `PIPELINE_BAK_RESTORE_PATH` / `PIPELINE_DATA_DIRECTORY` ([12]) are absent from this doc and its reference table. The doc claims to list variables, so these are gaps.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/environment-variables.md:26-30 | `IConfiguration`, `GetKeyOrThrow`, `GetIntKeyOrThrow`, `GetBooleanKeyOrThrow` throw `InvalidOperationException` when missing or unparseable |
| docs/web/environment-variables.md:34-44 | Web service uses `.env.dev` / `.env.test` / `.env.prod` via `env_file:`; `npm run dev` reads the shell |
| docs/web/environment-variables.md:49-66 | `generate-env.sh`: secrets list, `openssl`, `600` permissions, args (default `.env`, `.env.example`), overwrite prompt, SMTP placeholders |
| docs/web/environment-variables.md:77-95 | DB component variables, `DB_TRUST_SERVER_CERTIFICATE` default `True`, `DB_CONNECTION_STRING` checked first, `DefaultSqlConnectionFactory.cs` |
| docs/web/environment-variables.md:103-114 | Token secret variable names and 1 h / 21 d / 30 min lifetimes; `WEBSITE_BASE_URL` used in confirmation emails |
| docs/web/environment-variables.md:116-131 | Secret length advice; script uses `openssl rand -base64 32` |
| docs/web/environment-variables.md:137-155 | Secret generation commands |
| docs/web/environment-variables.md:165-169 | HS256, `JsonWebTokenHandler` |
| docs/web/environment-variables.md:173-187 | Featured-brewery variables, defaults 7 / 5 / Random, cooldown fallback, 5 s doubling retry delay, startup validation ranges 1-30 and 0-5, unknown strategy fails |
| docs/web/environment-variables.md:192-200 | `CLEAR_DATABASE` default `false`; drops and recreates via `CreateNewDatabase` |
| docs/web/environment-variables.md:205-218 | `PIPELINE_DB_NAME` usage across `schema-application-staging`, `schema-pipeline`, `pipeline`, `pipeline-transform-load` (restore path); `database.md#data-seeding` anchor exists |
| docs/web/environment-variables.md:223-233 | `ASPNETCORE_URLS` hardcoded in dev and prod compose; launch profile `http` on `http://localhost:5069` |
| docs/web/environment-variables.md:237-251 | `PerformanceLogging:SlowRequestThresholdMs` 500 in `appsettings.json`, `IOptionsMonitor` |
| docs/web/environment-variables.md:258-267 | `API_BASE_URL=http://api:8080` hardcoded; dev `development` / `3000`, prod `production` / `5656`; only `SESSION_SECRET` from env file |
| docs/web/environment-variables.md:271-300 | Frontend defaults (`http://localhost:8080`, `dev-secret-change-me`, `PORT` 3000, `build/server/index.js`), listed `.server.ts` files, secure cookie by `NODE_ENV` |
| docs/web/environment-variables.md:304-324 | SMTP variables, defaults (`SMTP_USE_SSL` true, `SMTP_FROM_NAME` "The Biergarten"), scoped registration, lazy throw, Mailpit 1025 / 8025 |
| docs/web/environment-variables.md:329-334 | `DATAPROTECTION_KEYS_PATH=/keys` in prod compose, `dataprotection-prod` volume; keys in memory when unset |
| docs/web/environment-variables.md:338-361 | SeaweedFS variables, `S3FileStorageProvider` path, `ForcePathStyle`, `GetPresignedUrl`, public URL default |
| docs/web/environment-variables.md:367-382 | `ACCEPT_EULA`, `MSSQL_PID` hardcoded; `MSSQL_SA_PASSWORD` from `DB_PASSWORD` |
| docs/web/environment-variables.md:388-413 | File layout and compose-to-env mapping rows listed |
| docs/web/environment-variables.md:417-469 | Reference table rows and footnotes |
| docs/web/environment-variables.md:475-485 | Featured-brewery settings validated at startup; other settings lazily |
| docs/web/environment-variables.md:484-485 | No minimum secret length enforced in code |
| docs/web/environment-variables.md:489-494 | Frontend defaults |
| docs/web/environment-variables.md:498-548 | Example files use real variable names |


### docs/web/architecture.md

Summary: about 85 statements checked; 2 incorrect, 0 stale, 14 partial, 1 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/architecture.md:52-54 | "Each feature (`Biergarten.Api.Features.Users`, ...) is a single project" | INCORRECT | All six slices are folders in the one `Biergarten.Api.Features` project. [13] [14] Fix: "Each feature is a folder (and namespace) in the `Biergarten.Api.Features` project." Doc line 270 already says this. |
| 2 | docs/web/architecture.md:275, 308-315 | Paths such as `Biergarten.Api.Features.Users/Repository/IUserListRepository.cs` and `Biergarten.Api.Features.Breweries/Commands/CreateBrewery/` | INCORRECT | No directory has a dotted slice name. The real paths are `apps/api/src/Biergarten.Api.Features/Users/Repository/IUserListRepository.cs` and so on. [15] [16] Fix: write `Biergarten.Api.Features/<Slice>/...`. |
| 3 | docs/web/architecture.md:127 | `ServiceCollectionExtensions.cs` "scanning every `Features.*` assembly ... each slice's controllers" | PARTIAL | There is one Features assembly. The scan list is the `Biergarten.Api` assembly plus the Features assembly. [17] [18] |
| 4 | docs/web/architecture.md:343-345 | "`Program.cs` wires up MediatR/FluentValidation across every `Features.*` assembly" | PARTIAL | `Program.cs` calls `AddValidationAndMediatR()`; the registration is in `ServiceCollectionExtensions`, and it scans two assemblies. [19] |
| 5 | docs/web/architecture.md:134 | API layer "Dependencies: The `Biergarten.Api.Features` project" | PARTIAL | `Biergarten.Api` also references Domain, Data and Configuration. [20] |
| 6 | docs/web/architecture.md:200 | `ResponseBody` is returned by `AuthController`, `BreweryController`, `CityController` | PARTIAL | `BeerController` and `BeerStyleController` also return it. [21] [22] |
| 7 | docs/web/architecture.md:282 | `new GetAllBeersQuery(limit, offset)` | PARTIAL | The action passes a third argument, the optional caller ID. [23] |
| 8 | docs/web/architecture.md:235-251 | Domain entity table | PARTIAL | Table omits `RefreshToken`, `UserCoverPhoto`, `BreweryPostRating` and the value records `CoordinateData`, `DistanceInformation`. [24] |
| 9 | docs/web/architecture.md:174-176 | "Argon2id password hashing lives in `Biergarten.Api.Features/Users/Identity`" | PARTIAL | `Users/Identity/Argon2PasswordHasher` is an adapter. The hashing is in `Argon2Infrastructure` in the `Biergarten.Security` library. [25] [26] |
| 10 | docs/web/architecture.md:159-160 | Emails "invoked only via MediatR commands sent from other slices" | PARTIAL | Emails handles notifications (`INotificationHandler`) that Users publishes; it handles no command from another slice. [27] |
| 11 | docs/web/architecture.md:76 (mermaid S4) | Locations "CityController, Queries, Repository" | PARTIAL | The slice also has a `Commands/` folder (CreateCity, CreateCountry, CreateStateProvince). [28] |
| 12 | docs/web/architecture.md:215-217 | Infrastructure components list only `Biergarten.Data` | PARTIAL | `Biergarten.Storage`, `Biergarten.Security` and `Biergarten.Configuration` are also shared infrastructure libraries that Features references. [29] |
| 13 | docs/web/architecture.md:332-337 | `IUserListRepository` example | PARTIAL | Real methods take a `CancellationToken` and the interface has `GetFollowingAsync`. The example is a simplified sketch. [30] |
| 14 | docs/web/architecture.md:386-388, 406 | `components/` holds Navbar, FormField ...; `stories/` holds "Storybook stories for shared UI and themes" | PARTIAL | Shared UI is under `app/components/ui/` (only `ClientOnly` is at the root of `components/`). `stories/` holds only `Configure.mdx`; stories sit next to components (`../app/**/*.stories.tsx`). [31] [32] |
| 15 | docs/web/architecture.md:580-582 | `BreweryPostLike` "has no repository" | PARTIAL | No repository class exists, but `DapperUserStore` reads and deletes `Brewery.BreweryPostLike` rows during account delete. [33] [34] |
| 16 | docs/web/architecture.md:611-616 | Environments table | PARTIAL | Compose files `docker-compose.db.yaml` and `docker-compose.prod.migrate.yaml` are not listed. [35] [36] |
| 17 | docs/web/architecture.md:29-30 | Link `[diagrams/auth/](diagrams/auth/)` | UNVERIFIABLE | The folder exists, but no index page exists in it. Relative to the rendered page `/web/architecture/` the URL may not resolve in the Astro site. Not checkable without a build. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/architecture.md:11-17 | .NET 10 API, React 19 + React Router 8 in `apps/web` |
| docs/web/architecture.md:23-48 | Links to vertical-slice, deployment, database-schema and the ten auth diagram pages (all exist); `GlobalExceptionFilter` in error handling |
| docs/web/architecture.md:56-60 | Emails and PhotoUpload have no `Controllers/`; Locations exposes `CityController` |
| docs/web/architecture.md:61-113 | Mermaid nodes and edges (Users, Breweries, Emails, Locations, PhotoUpload, Beers; Emails to Users and Users to PhotoUpload edges; Common behaviors; Domain Entities/Exceptions; Data) |
| docs/web/architecture.md:124-130 | `Program.cs`, `GlobalException.cs`, `Authentication/JwtAuthenticationHandler.cs`, Swagger non-Production, health checks |
| docs/web/architecture.md:138-139 | API has no controllers or business logic |
| docs/web/architecture.md:149-155 | Per-slice folder table, `BackgroundServices/`, `Selection/` (keyed strategy), `Dtos/`, `DependencyInjection/` with `AddFeaturesX()`; `FeaturedBreweryBackgroundService` sends `FeatureBreweryCommand` at startup and each UTC midnight |
| docs/web/architecture.md:165-168 | `S3FileStorageProvider` in `Biergarten.Storage`, `S3RetryPolicy`, four attempts, exponential backoff, non-transient errors not retried |
| docs/web/architecture.md:172-183 | Slice dependencies and the two exceptions; Common and EmailTemplates |
| docs/web/architecture.md:188-189 | `UserController.GetAuthenticated` returns `UserAccountDto`; `UserController` returns DTOs unwrapped |
| docs/web/architecture.md:201 | Three behaviors; redaction of `password` and `token` |
| docs/web/architecture.md:242-251 | Entity rows for the listed entities exist |
| docs/web/architecture.md:274-293 | `CreateBreweryCommand`, `GetBreweryByIdQuery`, `ValidationBehavior` location, `CreateBreweryHandler` example |
| docs/web/architecture.md:314-323 | Repository interfaces listed, `PhotoUploadRepository.cs` declares `IPhotoUploadRepository`, `DefaultSqlConnectionFactory`, `DapperRepository` in `Biergarten.Data/Repository.cs`, `CreateConnection()`, `RollbackQuietlyAsync()` |
| docs/web/architecture.md:349-350 | Scoped repositories; singleton `DefaultSqlConnectionFactory`, `S3FileStorageProvider` |
| docs/web/architecture.md:358-372 | Dapper inline SQL, `GET /api/brewery/locations/nearby`, `STDistance(@Origin) <= @RangeInMetres`, `RowVersion` in UPDATE, exceptions mapped by `GlobalExceptionFilter` |
| docs/web/architecture.md:381-423 | Web tree, features folders, `routes.ts`, `root.tsx`, `app.css`, `.storybook/`, `tests/playwright/`, Leaflet, `/breweries` routes, `/users/:id`, cookie session, SSR on |
| docs/web/architecture.md:427-435 | Four Biergarten themes |
| docs/web/architecture.md:443-447 | Auth flow table: `Auth.UserRefreshToken`, SHA-256 refresh hash, one SQL batch rotates, reuse gives 401 |
| docs/web/architecture.md:451-459 | Argon2id: 64MB, 4 iterations, parallelism 2, 16-byte salt, 32-byte hash |
| docs/web/architecture.md:463-478 | HS256, claims `sub`, `unique_name`, `jti`, `iat`, `exp`; `TokenServiceExpirationHours`; `ValidateIssuer`/`ValidateAudience` false; no `Jwt:*` in appsettings |
| docs/web/architecture.md:503-541 | `Microsoft.Build.Sql`, sqlpackage, Schemas/Tables layout, three SQL projects |
| docs/web/architecture.md:547-588 | Data seeding: Load procedures, synonyms, one transaction, avatar re-upload, `FeaturedBrewery` reads and writes, post-deployment strategy rows, repositories for beer comment, like, rating and brewery rating; link anchors `#data-seeding` and roadmap section 10 |
| docs/web/architecture.md:596-607 | Container names in the compose files; SQL Server 2025; `--mocked --truncate`; mailpit not in prod |
| docs/web/architecture.md:622-635 | `MapHealthChecks("/health")` with no checks; healthcheck interval 10s, retries 12, start_period 30s |
| docs/web/architecture.md:641-656 | Test projects `Biergarten.Api.Specs`, `Biergarten.Api.Features.Tests`; links to docker and testing docs |

### docs/web/domain-leakage.md

Summary: about 40 statements checked; 1 incorrect, 1 stale, 0 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/domain-leakage.md:84-98 | "Eight places throw an exception type that is not in `Biergarten.Api.Domain.Exceptions`" | STALE | The featured-brewery work added throw sites: `ArgumentException` at `FeaturedBreweryRepository.cs` lines 32, 121 and 225; `NotSupportedException` at `FeaturedDatesTypeHandler.cs:22`; `InvalidOperationException` at `FeaturedBreweryBackgroundService.cs:95`. [37] [38] [39] [40] [41] [42] [43] Fix: list 13 places and the count "Thirteen". Startup option checks (`FeaturedBrewerySelectionOptions.cs:32,46`, `FeaturedBreweryRotationOptions.cs:34`) also throw `InvalidOperationException`; decide whether config validation is in scope. |
| 2 | docs/web/domain-leakage.md:96 | `BreweryRepository.cs:285` throws `ArgumentException` | INCORRECT | Line 285 is a SQL `THROW 50409`. The `ArgumentException` moved to line 310. [44] [45] [46] Fix: change the line to 310. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/domain-leakage.md:17-22 | Domain namespaces `Entities` and `Exceptions`; `CoordinateData`, `NotFoundException`, `ConflictException` exist; `GlobalExceptionFilter` maps types to status codes |
| docs/web/domain-leakage.md:27-33 | Contract surfaces and examples (`BreweryController.GetById`, `CreateBreweryRequest`, `UpdateBreweryRequest`, `GetBreweryByIdQuery`, `BreweryLocationDto`, `CreateBreweryLocation`) |
| docs/web/domain-leakage.md:43 | `SliceBoundaryTests.Domain_DependsOnNoFeatureOrDataAccessCode` exists |
| docs/web/domain-leakage.md:44-53 | DR2 to DR5 tests do not exist; `Architecture/` folder holds `SliceBoundaryTests` only; `Dtos/*Mapper.cs` files exist |
| docs/web/domain-leakage.md:57-58 | Unmapped exception gives 500 |
| docs/web/domain-leakage.md:60-62 | Source paths exist (`.claude/rules/backend.md` has an Architecture section) |
| docs/web/domain-leakage.md:66-74 | `CoordinateData` at `BreweryPostLocation.cs` line 3; leaks at `BreweryDto.cs:22`, `CreateBreweryCommand.cs:18`, `UpdateBreweryCommand.cs:22`; no other contract names an entity |
| docs/web/domain-leakage.md:76-82 | Two fields `Latitude`, `Longitude`; `SliceBoundaryTests` has three tests (slice-to-slice theory, Common, Domain) |
| docs/web/domain-leakage.md:91-95, 97-98 | Throw sites `CreateBeerHandler.cs:41`, `BeerDtoMapper.cs:21,26,31`, `CreateBreweryHandler.cs:50`, `CoordinateDataTypeHandler.cs:23`, `SmtpEmailProvider.cs:109` |
| docs/web/domain-leakage.md:100-102 | `SetValue` guard for `CoordinateData`, no code binds it |
| docs/web/domain-leakage.md:104-135 | Removal and search procedures; anchors `#domain-rules` and `#how-to-find-leaks` exist |

### docs/web/diagrams/vertical-slice.md

Summary: about 45 statements checked; 0 incorrect, 0 stale, 4 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/diagrams/vertical-slice.md:27-28, 72-74 | Users depends on PhotoUpload "for avatar uploads" | PARTIAL | Users also sends `UploadPhotoCommand` for cover photos. [47] [48] |
| 2 | docs/web/diagrams/vertical-slice.md:55-56 | Emails and PhotoUpload "invoked only via MediatR commands sent from other slices" | PARTIAL | Emails handles published notifications, not commands. [27] |
| 3 | docs/web/diagrams/vertical-slice.md:92-99 | Domain entity list | PARTIAL | List omits `RefreshToken`, `UserCoverPhoto`, `BreweryPostRating`. [24] |
| 4 | docs/web/diagrams/vertical-slice.md:127-128 | Configuration used by "`Biergarten.Data`, `Biergarten.Storage` and the Features project" | PARTIAL | `Biergarten.Api` and the specs and tests projects also reference it. [49] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/diagrams/vertical-slice.md:12-18 | One Features assembly registered; TransformLoad uses `Biergarten.Storage` and runs stored procedures; Database projects wire no slice |
| docs/web/diagrams/vertical-slice.md:26-37 | Slices are folders in one project; two exceptions; `SliceBoundaryTests` in `Architecture/` with NetArchTest; foundation is Common, Domain, Data |
| docs/web/diagrams/vertical-slice.md:45-49 | `Biergarten.Api` wiring list; controllers in Users, Beers, Breweries, Locations; handlers only in PhotoUpload and Emails |
| docs/web/diagrams/vertical-slice.md:53-54 | Users `Commands/Authentication`, `Commands/Account`, `Commands/Profile` |
| docs/web/diagrams/vertical-slice.md:57-61 | Background service, `FeatureBreweryCommand`, `IFeaturedBrewerySelectionStrategy`, `FEATURED_BREWERY_SELECTION_STRATEGY`, `FEATURED_BREWERY_STARTUP_MAX_RETRIES` |
| docs/web/diagrams/vertical-slice.md:62-64 | `CityController`; `Load.LoadGeography` writes `Geolocation.*` with plain SQL |
| docs/web/diagrams/vertical-slice.md:65-69 | `BeerController` `/api/beer`, `/api/brewery/{breweryId}/beers`, newest first, `BeerStyleController` `/api/beer-style` by name; own SQL on `Brewery.BreweryPost`, no Breweries type |
| docs/web/diagrams/vertical-slice.md:75-80 | `UserRegisteredNotification` from `RegisterUserHandler`, `ConfirmationEmailResendRequestedNotification` from `ResendConfirmationEmailHandler`; namespace `Biergarten.Api.Features.Users.Notifications` |
| docs/web/diagrams/vertical-slice.md:82-89 | Common behaviors, `PerformanceLogging:SlowRequestThresholdMs`, `ResponseBody`, 204 endpoints (rating, like, follow), `ClaimsPrincipalExtensions` |
| docs/web/diagrams/vertical-slice.md:100-105 | Exceptions; `Biergarten.Data` in `libs/src` shared with the pipeline |
| docs/web/diagrams/vertical-slice.md:107-124 | Three Database projects, `schema.dbml`, `Load` schema, TransformLoad runs procedures, `new S3FileStorageProvider` |

### docs/web/diagrams/vertical-slice/host-wiring.mmd

Summary: 14 nodes and edges checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| - | - | none | - | - |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| host-wiring.mmd:6-25 | Nodes: API, TransformLoad, Storage, six slices with controller or MediatR-only labels (Users, Beers, Breweries, Locations have controllers; PhotoUpload and Emails do not) |
| host-wiring.mmd:19-24 | API edges: "AddApplicationPart + MediatR scan" to four controller slices; "MediatR scan only" to PhotoUpload and Emails |
| host-wiring.mmd:26-27 | TransformLoad to Storage (project reference, `S3FileStorageProvider`); PhotoUpload to Storage via `IFileStorageProvider` |

Note: node `Schema` ("Biergarten.Database.*") has no edge; it is accurate to the text ("publish their schemas directly").

### docs/web/diagrams/vertical-slice/project-references.mmd

Summary: 12 nodes and edges checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | project-references.mmd:17-18 | Label `UsersSlice == uses UploadPhotoCommand ==> PhotoSlice` | PARTIAL | Correct edge; Users sends the command for avatars and cover photos. The label is accurate; the surrounding prose (see vertical-slice.md issue 1) names only avatars. [47] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| project-references.mmd:6-12 | Six slice nodes in one `Biergarten.Api.Features` project |
| project-references.mmd:14-18 | Foundation nodes `Common`, `Domain`, `Biergarten.Data (libs)` |
| project-references.mmd:20-26 | `EmailTemplates` node; Emails to EmailTemplates edge (used in `EmailDispatcher`); Emails handles both notifications of Users; five slices to Foundation |
| project-references.mmd:27 | `Biergarten.Data` to SQL Server tables via Dapper |


### docs/web/token-validation.md

Summary: 78 statements checked; 1 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/token-validation.md:237 | "All of the following live in `Biergarten.Api.Features.Tests/Users/`." | INCORRECT | The heading covers the unit tests and the BDD section. The three `.feature` files (TokenRefresh, Confirmation, AccessTokenValidation) are in `Biergarten.Api.Specs/Features/`. [50] [51] [52]. Fix: limit the sentence to the unit tests and say that the BDD features live in `Biergarten.Api.Specs/Features/`. |
| 2 | docs/web/token-validation.md:81 | "Reads token secrets from environment variables" | PARTIAL | `TokenService` reads the three secrets from `IConfiguration` by key through `ConfigurationHelpers.GetKeyOrThrow`; the key names are the env var names. [53] [54]. Fix: "Reads token secrets from configuration (the `ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET` and `CONFIRMATION_TOKEN_SECRET` keys)". Low severity. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :14-20 | Three token types; lifetimes 1 hour, 21 days (504 h), 30 minutes |
| :22-26 | Lifetimes come from `TokenServiceExpirationHours`; `ClockSkew` not overridden (default 5 minutes) |
| :32-46 | `ITokenInfrastructure`, `GenerateJwt`, `ValidateJwtAsync`, `JwtInfrastructure`, `JsonWebTokenHandler`, HS256, lifetime/signature validation; links resolve |
| :50-70 | `ITokenService` generation and validation method names and signatures; access-token validation bypasses `ITokenService` and `JwtAuthenticationHandler` calls `ValidateJwtAsync` |
| :72-83 | `ValidatedToken` record fields; `TokenService.cs` link; Sub/UniqueName claims; `UnauthorizedException` on failure |
| :85-89 | Both services registered by `AddFeaturesUsers()`; handler depends on `ITokenInfrastructure` |
| :93-110 | `ConfirmUserHandler` flow (steps 1-5), `UserManager`, `IUserEmailStore.SetEmailConfirmedAsync`, `UpdateAsync`; `DapperUserStore` and tables; database.md anchor `#database-error-handling` exists |
| :112-122 | `ResendConfirmationEmailHandler` flow, notification type, Emails slice, one `Biergarten.Api.Features` project |
| :124-131 | `RefreshTokenHandler` flow, `RefreshTokenAsync`, `LoginPayload` |
| :133-162 | `AuthController` endpoints, `[AllowAnonymous]` placement, class-level `[Authorize(AuthenticationSchemes = "JWT")]`, confirm and resend query params, account-management routes and behaviours (email resets confirmation, password needs current password, delete blocked by dependent records) |
| :166-180 | Three secrets and env var names |
| :182-191 | Validation checks 1-5 including `Auth.UserRefreshToken` hash, unrevoked, unexpired |
| :193-199 | 401 and the exact `HandleChallengeAsync` message |
| :201-233 | Access, refresh and confirmation lifecycle tables; `__session` cookie httpOnly and signed; `X-Refresh-Token` header; rotation; `ConfirmUserHandler` validation |
| :239-272 | Unit test files and the scenarios listed (mocked `ITokenInfrastructure`, atomic rotation, rotation failure, resend no-ops) |
| :276-292 | Feature files and scenarios (refresh, confirmation, access token incl. refresh-as-access mismatch) |
| :296-305 | Rotation and basic reuse rejection implemented; descendant invalidation and logging not implemented (no such code found) |

### docs/web/diagrams/auth/*.md (11 wrapper files)

Summary: 11 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| each `*.md` | `mermaid file=./X.mmd` references: all 11 target `.mmd` files exist |
| error-handling.md:6-10 | `GlobalExceptionFilter` in `Biergarten.Api` applies to every auth endpoint; flows listed match the 11 diagrams |

### docs/web/diagrams/auth/error-handling.mmd

Summary: 9 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| all 9 notes | FluentValidation 400 `{message, errors}` grouped by property; Conflict 409; NotFound 404; Unauthorized 401; Forbidden 403; domain `ValidationException` 400; `SqlException` 503; default 500 |

### docs/web/diagrams/auth/login.mmd

Summary: 24 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | login.mmd:44 | "HasPasswordAsync short-circuits to false (no active credential hydrated) without calling the hasher" | PARTIAL | `UserManager.CheckPasswordAsync` reads the hash through `GetPasswordHashAsync`, and returns a failed result when it is null; `HasPasswordAsync` is not the call used. The null hash comes from `HydrateAsync`. [55]. Fix: name `GetPasswordHashAsync` (a null hash fails without calling the hasher). Based on the ASP.NET Core Identity source (not in the repo). |
| 2 | login.mmd:59-79 | `TokenSvc: GenerateAccessToken(user)` / `GenerateRefreshToken(user)` / `AddAsync(userId, Hash(token))` | PARTIAL | Signatures are `GenerateAccessToken(Guid userId, string username)`, and `AddAsync(RefreshToken)` takes an entity with `UserAccountId` and `Hash`. [56]. Same wording appears in registration.mmd. Low severity. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :21-25 | `POST /api/auth/login`, `LoginCommand`, `LoginValidator` both non-empty, 400 `{message, errors}` |
| :27-40 | `FindByNameAsync` through `DapperUserStore`, SELECT by Username, hydrate active credential and verification |
| :42-43, 56-57 | 401 `UnauthorizedException "Invalid username or password."` for unknown user and bad password |
| :46-52 | Argon2 verify, PHC string, fixed-time compare (`CryptographicOperations.FixedTimeEquals`) |
| :59-84 | Access token, refresh token, `Auth.UserRefreshToken` insert (`UserAccountID`, `Hash`), SHA-256 hash only persisted, returns `UserRefreshTokenID` |
| :88-92 | `LoginPayload(userAccountId, username, refreshToken, accessToken)`, 200 "Logged in successfully." |

### docs/web/diagrams/auth/registration.mmd

Summary: 40 statements checked; 0 incorrect, 0 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | registration.mmd:73 | "Both statements run via Dapper against a single DbTransaction" | PARTIAL | `CreateAsync` runs one SQL batch (`SET XACT_ABORT ON; BEGIN TRAN; ... COMMIT`) in a single Dapper call; there is no .NET `DbTransaction`. The diagram also draws BEGIN/COMMIT as separate calls. [57]. Fix: "Both inserts run in one SQL batch and one transaction". |
| 2 | registration.mmd:52-53, 85-90 | `GenerateAccessToken(user)`, `AddAsync(userId, Hash(token))` | PARTIAL | See login.mmd issue 2. [56] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :23-28 | `POST /api/auth/register`, `RegisterUserCommand`, `RegisterUserValidator` rules (username 3-64 `[a-zA-Z0-9._-]`, email valid and at most 128, password min 8 with upper/lower/digit/special, 19+ years) |
| :30-33 | 400 on validation failure |
| :35-47 | `ToApplicationUser()`, `UserManager.CreateAsync`, Argon2id params (16-byte salt, 64 MB, 4 iterations, parallelism 2 fixed against thread-pool exhaustion, 32-byte hash), PHC string |
| :49-72 | `SetPasswordHashAsync` in-memory when `user.Id` empty; `FindByNameAsync`/`FindByEmailAsync` queries; duplicate-key race guard 2601/2627; INSERT UserAccount with OUTPUT, INSERT UserCredential |
| :74-82 | `ConflictException` for DuplicateUserName/DuplicateEmail, otherwise joined descriptions; 409 |
| :84-96 | `CreateUserProfileCommand(user.Id, "")`, INSERT UserProfile (UserAccountID, Biography), returns id |
| :98-136 | Access token (HS256, 1 h, claims sub/unique_name/iat/jti), refresh token (21 days / 504 h, separate secret, SHA-256 hash persisted), confirmation token (30 min, third secret) |
| :138-166 | `UserRegisteredNotification`, `UserRegisteredNotificationHandler` in Emails slice, `SendRegistrationEmailAsync`, `RenderUserRegisteredEmailAsync`, MailKit `SendAsync`, `SMTP_HOST`/`SMTP_PORT`/`SMTP_USE_SSL` StartTLS, optional credentials, handler catches and logs |
| :168-174 | `RegistrationPayload`, 201 "User registered successfully." |

### docs/web/diagrams/auth/refresh-token.mmd

Summary: 28 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :19-27 | `POST /api/auth/refresh`, `X-Refresh-Token` header, `RefreshTokenValidator` non-empty, anonymous endpoint; 400 on validation failure |
| :29-45 | `RefreshTokenAsync`, `ValidateJwtAsync` with refresh secret, 401 on bad signature or expiry |
| :46-62 | `GetByTokenAsync` query (`Hash`, `RevokedAt IS NULL`, `Expiry > SYSUTCDATETIME()`), 401 message "Refresh token is invalid, expired, or has already been used" |
| :63-81 | `FindByIdAsync`, 401 "User account not found" |
| :82-108 | New JWT pair, `RotateAsync` one batch (HOLDLOCK account lock, UPDATE revoke with conditions, THROW 50401, INSERT, COMMIT), rotation failure to 401 |
| :109-121 | `RefreshTokenResult` to `LoginPayload`, 200 "Token refreshed successfully." |

### docs/web/diagrams/auth/confirm-user.mmd

Summary: 20 statements checked; 1 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | confirm-user.mmd:64 | "Idempotent — skipped (duplicate-key exception swallowed) if a verification row already exists" | INCORRECT | `UpdateAsync` guards the insert with `IF NOT EXISTS (SELECT 1 FROM Auth.UserVerification WITH (UPDLOCK, HOLDLOCK) ...)`; no duplicate-key exception is raised or swallowed for this insert. [58]. Fix: "Idempotent — the INSERT runs only when no verification row exists (checked under UPDLOCK, HOLDLOCK)". |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :17-25 | `POST /api/auth/confirm?token=` requires Bearer access token; `ConfirmUserCommand(token)` |
| :27-40 | `ValidateConfirmationTokenAsync` with confirmation secret; 401 for invalid or expired |
| :42-55 | `FindByIdAsync`, 401 "User account not found" |
| :57-62 | `IUserEmailStore.SetEmailConfirmedAsync` injected into the handler; `UserManager.UpdateAsync` |
| :63 | UPDATE UserAccount with `RowVersion`; INSERT `UserVerification (UserAccountId, VerificationDateTime)` |
| :69-77 | `ConfirmationPayload(user.Id, DateTime.UtcNow)`, 200 "User with ID {id} is confirmed." |

### docs/web/diagrams/auth/resend-confirmation.mmd

Summary: 17 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :19-25 | `POST /api/auth/confirm/resend?userId=` requires Bearer; `ResendConfirmationEmailCommand` |
| :27-47 | `FindByIdAsync`; silent return when not found or already confirmed (`IsEmailConfirmedAsync`) |
| :49-55 | `GenerateConfirmationToken`; `ConfirmationEmailResendRequestedNotification` |
| :56-72 | `ConfirmationEmailResendRequestedNotificationHandler`, `SendResendConfirmationEmailAsync`, Razor templates, `SendAsync`, handler catches and logs |
| :74-77 | Always 200 "confirmation email has been resent" |

### docs/web/diagrams/auth/delete-account.mmd

Summary: 18 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :16-30 | `DELETE /api/auth/account`, `DeleteAccountCommand(GetAuthenticatedUserId())`, `FindByIdAsync`, `NotFoundException` 404 |
| :32-45 | `DeleteAsync` batch: XLOCK/HOLDLOCK on account with RowVersion, 50404/50409, locks on liked/rated breweries and beers, deletes likes, ratings, follows WITH (HOLDLOCK), DELETE UserAccount |
| :46-52 | Cascades for UserCredential, UserVerification, UserProfile, UserAvatar; posts/comments/photos NO ACTION; FK violation 547 rolls back; `AccountHasDependentRecords` |
| :54-66 | `ConflictException` message and 409; other failures 409; 200 "Account deleted successfully." |

### docs/web/diagrams/auth/update-email.mmd

Summary: 14 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :15-24 | `PATCH /api/auth/email`, `UpdateEmailCommand`, `UpdateEmailValidator` (same email rules as registration); 400 |
| :26-42 | `FindByIdAsync`, 404; `SetEmailAsync`, uniqueness check, `EmailConfirmed` reset to false |
| :43-60 | UPDATE with RowVersion, DELETE UserVerification, `ConflictException` "Email address already exists" 409, `UpdateEmailPayload`, 200 |

### docs/web/diagrams/auth/update-password.mmd

Summary: 19 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | update-password.mmd:20 | "UpdatePasswordValidator (same password strength rules as registration)" | PARTIAL | The validator has the registration rules plus `NotEqual(x => x.CurrentPassword)` ("New password must be different from the current password"), and a `CurrentPassword` NotEmpty rule. [59]. Fix: add that the new password must differ from the current one. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :17-23 | `PATCH /api/auth/password`, `UpdatePasswordCommand`; 400 on validation failure |
| :25-38 | `FindByIdAsync`, 404; `ChangePasswordAsync`, Argon2 verify, PasswordMismatch |
| :39-58 | Hash new password, `SetPasswordHashAsync` batch (UPDLOCK/HOLDLOCK, revoke old credential, insert new, 50404 for missing account) |
| :60-75 | 401 "Current password is incorrect", 409 other failure, `UpdatePasswordPayload(user.Id, DateTime.UtcNow)`, 200 |

### docs/web/diagrams/auth/update-profile.mmd

Summary: 12 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :15-22 | `PATCH /api/auth/profile`, `UpdateProfileCommand`, `UpdateProfileValidator` (same name and DateOfBirth rules); 400 |
| :24-50 | `FindByIdAsync`, 404; fields mutated directly then `UserManager.UpdateAsync`; UPDATE with RowVersion |
| :51-62 | 409 on failure; `UpdateProfilePayload`, 200 "Profile updated successfully." |

### docs/web/diagrams/auth/update-username.mmd

Summary: 14 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :15-24 | `PATCH /api/auth/username`, `UpdateUsernameCommand`, `UpdateUsernameValidator` (same format rules); 400 |
| :26-45 | `FindByIdAsync`, 404; `SetUserNameAsync`, `FindByNameAsync` uniqueness check, UPDATE with RowVersion |
| :46-62 | `ConflictException` "Username already exists" 409; `UpdateUsernamePayload`, 200 |


# Audit 04: database docs (commit 0cfa05d2, 2026-12-28)

### docs/web/database.md

Summary: about 120 statements checked; 0 incorrect, 0 stale, 6 partial, 1 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/database.md:70-72 | "A generated DBML copy of the schema ... `schema.dbml`" | PARTIAL | The DBML file lacks 4 tables that the project defines: `UserRefreshToken`, `BreweryPostComment`, `BreweryPostRating`, `BreweryPostLike`. It has 22 of 26 tables. Last commit of the file is 9d4027a8 (featured brewery tables). [60] [61] [62]. Fix: regenerate the DBML, or write that it is a partial copy. |
| 2 | docs/web/database.md:101-102 | `StateProvince` / `Country`: "created on demand by `ILocationRepository.GetStateProvinceIdAsync`/`CreateStateProvinceAsync`" (same for `GetCountryIdAsync`/`CreateCountryAsync`) | PARTIAL | The repository methods and MediatR handlers exist. No code sends `CreateCountryCommand`, `CreateStateProvinceCommand` or the matching queries (no controller, no other caller). Only `Load.LoadGeography` writes these rows, as the `City` row already says. [63] [64]. Fix: write that the handlers exist but no endpoint or job calls them, and that `Load.LoadGeography` writes the rows. |
| 3 | docs/web/database.md:107-119 | Section "Tables defined in the schema but not yet wired to a feature slice": "They have no repository" and the table lists `FeaturedBrewerySelectionStrategy` | PARTIAL | `FeaturedBreweryRepository` reads `Brewery.FeaturedBrewerySelectionStrategy` in `FeatureRandomAsync` and `FeatureManualAsync`, and raises `THROW 50000` when a row is missing. The table is wired to the Breweries slice. The other four rows are correct. [65] [66]. Fix: move it to the "backed by the API" table, or say "no pipeline seed data" only. |
| 4 | docs/web/database.md:103 | `Photo`: "the active avatar's row is also read via `IUserListRepository`'s `Media.Photo` join" | PARTIAL | `UserListRepository` reads the photo through the `Social.ActiveUserAvatar` and `Social.ActiveUserCoverPhoto` views (which join `Media.Photo`), not a direct `Media.Photo` join. [67]. Fix: "through the `ActiveUserAvatar` view". |
| 5 | docs/web/database.md:358 | "Write batches raise `THROW` numbers `50401`-`50409`" | PARTIAL | `SqlWriteErrors` translates only 3 numbers: 50401, 50404, 50409. Other numbers in the range are not used. Batches also raise `THROW 50000` (missing strategy row), which `TryTranslate` does not map, so it reaches the filter as a `SqlException` (503). [68] [69]. Fix: list 50401, 50404 and 50409, and mention 50000. |
| 6 | docs/web/database.md:89 | `UserProfile`: "1:1 with `UserAccount`; holds the user's biography" | PARTIAL | The table also holds a nullable `CityID` (profile location), read through `Geolocation.CityDetail`. [70] [71]. Fix: add the location column. |
| 7 | docs/web/database.md:129-131 | "no production data exists yet" and "fresh database instances are provisioned for both development and testing" | UNVERIFIABLE | Runtime state. The code only shows that the production deploy runs `schema-application` (`deploy/ansible/roles/biergarten/tasks/migrate.yml`) and that `publish.sh` has `CLEAR_DATABASE`. [72] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| database.md:18-26 | Six SQL Server schemas; project at `apps/database/Biergarten.Database.Application/`; `Schemas/` files and `Tables/<Schema>/` files; sqlpackage resolves dependencies |
| database.md:28-54 | Whole tree: 6 schema files, all 26 table files in the right folders, `Scripts/PostDeployment.sql`, 9 views in the right folders |
| database.md:56-63 | Views `CityDetail`, `ActiveUserAvatar`, `ActiveUserCoverPhoto` (ValidTo IS NULL), rating views, `BeerPostLikeCount`, `BreweryPostFeaturedDates` (UTC days up to now); list, get-by-id, featured and update queries read `featuredDates` from the view |
| database.md:65-68 | Schema-qualified table names in code; anchor `#direct-sql-via-dapperadonet` exists in architecture.md |
| database.md:74-79 | `NEWSEQUENTIALID()` GUID keys except `FeaturedBrewerySelectionStrategy` (INT IDENTITY); `RowVersion` on all other tables; `UPDATE ... AND RowVersion = @RowVersion` |
| database.md:85 | `UserAccount`: unique `Username` and `Email`; `DapperUserStore.UpdateAsync`/`DeleteAsync` use `RowVersion`; delete removes beer and brewery like and rating rows, closed rows included |
| database.md:86-88 | `UserCredential` Argon2id, `RevokedAt`, login requires `Expiry > SYSUTCDATETIME()`; `UserRefreshToken` SHA-256 hash, rotated at `/api/auth/refresh`; `UserVerification` written on email confirmation |
| database.md:89-91 | `UserProfile` read and write path; `UserAvatar` filtered unique index and `SaveAvatarAsync`; `UserFollow` unique index, `CK_CannotFollowOwnAccount`, `GetFollowingAsync`, counts, both-direction delete |
| database.md:92-97 | `BeerPost` (ABV 0-67, IBU 0-120, cascade children, 409 handling, `Load.LoadBeers`); `BeerPostRating`, `BeerPostComment` (250 chars, newest first), `BeerPostLike` (`LikeAsync`/`UnlikeAsync`, `BeerPostLikeCount`) |
| database.md:93-94, 98 | `BreweryPost` update/delete (409 while beers reference it, cascade list); `BreweryPostLocation` `GEOGRAPHY` read with `CONVERT(varbinary(max), ...)`; `BreweryPostRating` (`PUT /api/brewery/{id}/rating`, UPDLOCK/HOLDLOCK, filtered unique index, no seed data) |
| database.md:99 | `FeaturedBrewery`: midnight check, default current UTC day, persisted `ValidTo` 23:59:59.999, unique `ValidFrom`, `SET NULL`, `GetFeaturedAsync`, `FeatureRandomAsync` cooldown and oldest-feature fallback, `FeatureManualAsync`, background service uses `RandomSelection`, `ManualSelection` has no caller, no seed data |
| database.md:100, 102-105 | `City` unique `(StateProvinceID, CityName)` and written only by `Load.LoadGeography`; `Country`/`StateProvince` FKs; `Photo` (`IPhotoUploadRepository.CreateAsync`, `UploadPhotoCommand`, `GetPresignedUrl`, seeded avatars); `UserCoverPhoto`; `BeerStyle` (`GET /api/beer-style`, `Load.LoadBeerStyles`, no range columns) |
| database.md:110-119 | `BeerPostPhoto`, `BreweryPostPhoto`, `BreweryPostComment`, `BreweryPostLike` have no repository; account delete removes `BreweryPostLike` rows; `PostDeployment.sql` adds `Manual` and `Random` |
| database.md:121-127 | `schema-application` service exists in the compose files; builds `.sqlproj` to `.dacpac`, publishes with `sqlpackage` |
| database.md:133-138 | Schema changes by editing `.sql` files, no migration history |
| database.md:140-162 | Pipeline database schemas `Generated`/`Reference`/`Metadata`; `Load.*` procs in `ApplicationStaging` through synonyms; geography loaded first; no MediatR; avatars re-uploaded via `S3FileStorageProvider` on restore; no seed data for beer comment, like, rating and brewery rating; anchor `#10-load--etl-generatedreference--app-schema` exists |
| database.md:164-229 | Writes rules, THROW table (50404, 50401, 50409 and the domain exceptions and HTTP codes), `SqlWriteErrors.TryTranslate` path, `UnfollowAsync` idempotent, example SQL matches repository style |
| database.md:231-322 | Creates, cascade children (`BeerCommentRepository`), checks before insert (follow, ratings, like, avatar, cover, brewery delete, confirmation, password change, token rotation, account delete lock order); `DapperUserStore.CreateAsync` handles 2601/2627; all anchors resolve |
| database.md:324-343 | Authorization of writes: `IBeerRepository.GetOwnershipAsync`, `BeerAuthorization.AuthorizeChangeAsync`, 404/403/409 |
| database.md:345-364 | `GlobalExceptionFilter` in `GlobalException.cs` maps the five domain exceptions, FluentValidation `ValidationException` to 400, `SqlException` to 503, other to 500; `DapperUserStore` handles 2601/2627 and 547 with `IsDuplicateKeyViolation`/`IsForeignKeyViolation` |

### docs/web/write-design.md

Summary: about 75 statements checked; 0 incorrect, 0 stale, 1 partial, 1 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/write-design.md:32, 299-329 | D7 "Applies to: Beer rating, remove beer rating, unlike beer"; "each batch that closes an active row reads the clock once ... " | PARTIAL | `SaveAvatarAsync` and `SaveCoverPhotoAsync` also compute `@ChangedAt` with the same rule. The list of D7 writes omits them. [73]. Fix: add avatar and cover photo to D7. |
| 2 | docs/web/write-design.md:282-285, 354-355 | "Optimized locking is off by default in SQL Server 2025"; "`READ_COMMITTED_SNAPSHOT` off" | UNVERIFIABLE | The image is `mssql/server:2025-CU10` and the sqlproj sets no such options, but the default behaviour belongs to the external product and its docs [30]. [74] [75] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| write-design.md:16-20, 22-33 | Link targets and anchors (`../database/#writes`, D1-D8 anchors, `#exception-a-cascade-child-locks-its-parent-first`) resolve |
| write-design.md:35-47 | D1: `SET XACT_ABORT ON`, `BEGIN TRAN`/`COMMIT` in batch text, no `DbTransaction` in write repositories |
| write-design.md:48-63 | D2: `RowVersion = @RowVersion` in WHERE, `50409` on 0 rows |
| write-design.md:64-104 | D3: `IBeerRepository.GetOwnershipAsync`, `BeerAuthorization.AuthorizeChangeAsync` |
| write-design.md:106-159 | D4: insert first, 547 handling, `Media.Photo` example matches `PhotoUploadRepository`; earlier `REPEATABLEREAD` design (commit 46b1653c) |
| write-design.md:161-178 | Cascade child: `BeerCommentRepository.CreateAsync` locks `Beer.BeerPost` with `HOLDLOCK`; 1205 maps to 503 |
| write-design.md:180-193 | D5: cascade list matches the schema (`ON DELETE CASCADE`), user FKs are `NO ACTION`, account delete removes likes, ratings and follows |
| write-design.md:195-261 | D6 table: each method and its locks (`FollowAsync`, both rating repositories, `LikeAsync`, avatar and cover, `BreweryRepository.DeleteAsync`, `DapperUserStore.UpdateAsync`/`SetPasswordHashAsync`/`DeleteAsync` with `XLOCK, HOLDLOCK`, `RotateAsync`); index names `UX_*_ActiveOne`, `UQ_UserFollow_UserAccount_FollowingID`, `AK_UserVerification_UserAccountID` exist |
| write-design.md:299-329 | D7: `CK_BeerPostRating_ValidRange`, `CK_BeerPostLike_ValidRange`, `DATETIME2(3)`, snippet matches `BeerRatingRepository`, `RemoveAsync` and `UnlikeAsync` use the rule, `BreweryRatingRepository` closes at `SYSUTCDATETIME()` |
| write-design.md:331-364 | D8: `GetFeaturedAsync` uses `ISNULL` with the quoted subqueries; `Biergarten.Api.Specs` exists |
| write-design.md:366-470 | References list: external sources, not checked against the code |

### docs/web/diagrams/database-schema.md

Summary: 8 statements checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/diagrams/database-schema.md:6-9 | "Six diagrams, one per SQL Server schema ... Every table ... also has a `RowVersion` ... omitted below for brevity" | PARTIAL | Only `RowVersion` is declared as omitted. The Social diagram also omits the whole `UserCoverPhoto` table and `UserProfile.CityID`. See diagram rows below. [76] [70] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| database-schema.md:6-8 | Six diagrams match the six schemas; `RowVersion` exists on every table except `FeaturedBrewerySelectionStrategy` |
| database-schema.md:10-12 | Link `../database.md#tables-defined-in-the-schema-but-not-yet-wired-to-a-feature-slice` resolves (but see database.md issue 3) |
| database-schema.md:14-16 | Boxes without attributes (for example `Photo` in auth) are cross-schema stubs |
| database-schema.md:20-50 | Six `file=` includes point to existing `.mmd` files |

### docs/web/diagrams/database-schema/auth.mmd

Summary: 28 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| auth.mmd:8-11 | Edges User to Cred, Token (many) and Verify (0..1) |
| auth.mmd:14-20 | Cross-schema edges to Profile, Follow (both directions), Photo, Brewery, Beer, BeerComment |
| auth.mmd:22-31 | `User` columns, types, `PK`/`UK`, `UpdatedAt` nullable |
| auth.mmd:33-49 | `Cred`, `Token` and `Verify` columns (`UserAccountID` FK+UK on Verify; `RevokedAt` nullable) |

### docs/web/diagrams/database-schema/social.mmd

Summary: 18 statements checked; 0 incorrect, 0 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | social.mmd:17-21 | `Profile` has `UserProfileID`, `UserAccountID`, `Biography` | PARTIAL | The table has a fourth column, nullable `CityID` (FK to `Geolocation.City`), and no `Profile` to `City` edge exists in any diagram. [70] [77]. Fix: add `uniqueidentifier CityID FK "nullable"` and an edge `City ||--o{ Profile`. |
| 2 | social.mmd (whole file) | The Social schema diagram | PARTIAL | `Social.UserCoverPhoto` (table with `UserCoverPhotoID`, `UserProfileID`, `PhotoID`, `ValidFrom`, `ValidTo`, filtered unique index) is missing, and there is no cover photo edge to `Photo` in `media.mmd`. [76]. Fix: add a `CoverPhoto` entity that mirrors `Avatar`. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| social.mmd:6-9 | Edges User to Profile, Follow (both), Profile to Avatar |
| social.mmd:12 | `Avatar }o--|| Photo` |
| social.mmd:23-35 | `Follow` columns; `Avatar` columns, `ValidTo` nullable and filtered unique index note matches `UX_UserAvatar_ActiveOne` |

### docs/web/diagrams/database-schema/media.mmd

Summary: 7 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None. (The missing cover photo edge is reported under social.mmd issue 2.)

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| media.mmd:6-12 | Edges User to Photo, Avatar to Photo, Photo to BreweryPhoto and BeerPhoto |
| media.mmd:14-19 | `Photo` columns (`Hyperlink` nullable, `UploadedByID` FK, `UploadedAt`) |

### docs/web/diagrams/database-schema/geolocation.mmd

Summary: 12 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None. (The missing `UserProfile.CityID` edge is reported under social.mmd issue 1.)

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| geolocation.mmd:1-8 | Edges Country to StateProvince to City; City to BreweryLocation |
| geolocation.mmd:10-26 | `Country` (`CountryName` UK, `ISO3166_1` UK, `char`), `StateProvince` (`ISO3166_2` UK, `CountryID` FK), `City` (composite unique `AK_CityStateProvince` on `CityName` + `StateProvinceID`) |

### docs/web/diagrams/database-schema/brewery.mmd

Summary: 40 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| brewery.mmd:7-14 | Edges Brewery to Location (0..1), Photo, Beer, Comment, Rating, Like, FeaturedBrewery (optional, `SET NULL`), Strategy to FeaturedBrewery |
| brewery.mmd:16-22 | Cross-schema edges |
| brewery.mmd:24-85 | All entity columns, types, PK/FK/UK marks and nullable notes for `Brewery`, `BreweryLocation`, `BreweryPhoto`, `BreweryComment`, `BreweryRating`, `BreweryLike`, `FeaturedBrewery` (`ValidFrom` UK, `ValidTo` computed), `FeaturedBrewerySelectionStrategy` (INT PK, `Description` UK); filtered index notes match `UX_BreweryPostRating_ActiveOne` and `UX_BreweryPostLike_ActiveOne` |

### docs/web/diagrams/database-schema/beer.mmd

Summary: 30 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| beer.mmd:7-21 | Edges BeerStyle to Beer; Beer to Photo, Comment, Rating, Like; User and Brewery to Beer; User to Comment, Rating, Like; `BeerPhoto }o--|| Photo` |
| beer.mmd:23-71 | Columns for `BeerStyle`, `Beer`, `BeerComment`, `BeerRating`, `BeerLike`, `BeerPhoto` (composite UK on `BeerPostID` + `PhotoID`); types and nullability match the table files |


### docs/web/docker.md

Summary: 78 statements checked; 2 incorrect, 0 stale, 4 partial, 3 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/docker.md:565-566 | "unlike the `web_`-prefixed volumes of the dev and test stacks" | INCORRECT | Dev and test compose files set a fixed project name, so their volumes are `biergarten-dev_*` and `biergarten-test_*` (`[78]`, `[79]`). The `web_` prefix existed only before commit `[80]`. The doc itself says so at lines 521-522. Fix: write "unlike the `biergarten-dev_`/`biergarten-test_`-prefixed volumes". |
| 2 | docs/web/docker.md:114 | `unit-tests` runs "Biergarten.Api.Features.Tests and all Shared.*.Tests unit test projects" | INCORRECT | No `Shared.*.Tests` project exists. The Dockerfile loops over `apps/api/tests/*.Tests` and `libs/tests/*.Tests` (`[81]`). The only project under `libs/tests` is `Biergarten.Storage.Tests` (`[82]`). Fix: "Biergarten.Api.Features.Tests and Biergarten.Storage.Tests". |
| 3 | docs/web/docker.md:199-207, 223-224 | Each listed service "carries an `image:` reference alongside its `build:` section, so the same compose files either build locally or pull a published image" | PARTIAL | Only the prod files use registry names: `api` and `web` in `docker-compose.prod.yaml` (`[83]`, `[84]`), the schema jobs in migrate, `pipeline-transform-load` in seed. Dev, test and db files use bare names such as `image: schema-pipeline` (`[85]`). `schema-pipeline` and `pipeline` are published (`[86]`) but no prod compose file pulls them. Fix: say that the prod compose files pull the published images, and that `schema-pipeline` and `pipeline` are published but not used in prod. |
| 4 | docs/web/docker.md:496-498 | Testing volumes: only `sqlserverdata-test` | PARTIAL | The test file also declares `seaweedfsdata-test` (`[87]`). `docs/web/diagrams/deployment.md:53` lists both. Fix: add `seaweedfsdata-test`. |
| 5 | docs/web/docker.md:443-453 | Mermaid graph: `E[seaweedfs] --> D[api / tests]` | PARTIAL | `api-specs` and `unit-tests` depend only on `pipeline-transform-load` (`[88]`, `[89]`). `web-tests` has no `depends_on` (`[90]`). Only dev `api` depends on `seaweedfs` (`[91]`). Fix: limit the `E --> D` edge to the dev `api`, and mark `web-tests` as having no dependency. |
| 6 | docs/web/docker.md:727-742 | Final stage `COPY --from=build /app/build .` | PARTIAL | The real API Dockerfile adds a `publish` stage and copies `/app/publish` (`[92]`). The restore-layer statement (`COPY --parents`, `docker/dockerfile:1`) is correct for both Dockerfiles. The block is a simplified template. Fix: add a `publish` stage, or label the block as simplified. |
| 7 | docs/web/docker.md:388 | The committed backup holds LLM content generated with `gpt-6-luna` | UNVERIFIABLE | The `.bak` is a binary SQL Server backup. The model name appears only in docs: `[93]`. No code or config states it. |
| 8 | docs/web/docker.md:193-195 | Docker seeds volume ownership and SELinux labels, so no `chown` or `:z`/`:Z` is needed | UNVERIFIABLE | Depends on Docker daemon behaviour at runtime. The prod compose files use no `:z`/`:Z` options (`[94]`). The API Dockerfile chowns `/keys` so a named volume inherits ownership (`[95]`). |
| 9 | docs/web/docker.md:521-523, 538-540 | An older local dev database sits in `web_sqlserverdata-dev`; `web_seaweedfsdata-dev` "if it exists" | UNVERIFIABLE | Depends on the state of each developer machine. History: `[80]`. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docker.md:17-27 | Service list (SQL Server 2025, app schema publisher via sqlpackage, Load schema publisher, pipeline schema publisher and generator, loader, API, web, test runners) |
| docker.md:29, 391, 398, 639 | Links to deployment diagram, `../../pipeline/seed-backup/`, `ethics-and-known-issues`, `environment-variables` resolve to existing docs |
| docker.md:34-46 | Dev file name, persistent SQL volume, NuGet cache volume, Mailpit, SeaweedFS, `CLEAR_DATABASE=true` on `schema-application` |
| docker.md:42, 150-151 | Swagger not served in Production; `MapOpenApi` and `/health` stay (Program.cs lines 27-35) |
| docker.md:50-61 | Dev service list and ports (1434, 8080/8081, 3000, 8025, 8333/8888/9333/23646); `pipeline` runs `--mocked --truncate` |
| docker.md:66-80 | Start command, access URLs, `SEAWEEDFS_ACCESS_KEY_ID`/`SECRET` in `.env.dev`, down and down -v commands |
| docker.md:91-133 | Test file name, services, testnet, `test-results` mount, `deploy/compose/test-results/api-specs/results.trx`, `Biergarten.Api.Features.Tests.trx` (file-name loop at Dockerfile line 16) |
| docker.md:135-141 | `wait api-specs unit-tests web-tests`; `web-tests` has no database dependency; testing.md anchor `#running-tests-with-docker-recommended` exists |
| docker.md:143-173 | Prod file: restart policies, health checks on `sqlserver`, `api`, `seaweedfs`, `web`; only `web` publishes `127.0.0.1:5656`; `biergarten-prodnet`; separate seed file; service list |
| docker.md:183-191 | External volumes `biergartendata-prod`, `seaweedfsdata-prod`, `dataprotection-prod`; pull and up commands |
| docker.md:199-228 | `publish` matrix has six images; `publish-pipeline-transform-load` is a separate job; LFS `.bak` baked in as `pipeline.bak`; tags `sha-<sha>`, version without `v`, `latest`; `IMAGE_TAG` defaults to `latest`; trigger rules (production branch, `v*` tag) |
| docker.md:230-236 | Registry login command |
| docker.md:238-248 | Ansible: login with vault token, required `image_tag`, both migrations each deploy, init and seed only with `biergarten_init` and `confirm_seed` (roles main.yml, preflight.yml); `../ansible/` link resolves |
| docker.md:250-272 | Migrate file: external `biergarten-prodnet`, `CLEAR_DATABASE=false`, run order, `run` command lines |
| docker.md:274-307 | `restart: unless-stopped` on four services; probes (`sqlcmd SELECT 1`, 30s start period, 12 retries; bash `/dev/tcp` GET `/health`; curl `:8333/status`; wget `:5656/healthz`, served by Express in `apps/web/server.js`); `stop_grace_period: 60s`; `up -d --wait`; lazy per-request DB connections (`CreateConnection`) |
| docker.md:308-336 | Seed: restore `.bak`, avatar upload, `Load.*` procedures in one container; `user: 10001:10001`; shared `biergartendata-prod` at `/var/opt/mssql`; project `biergarten-prod-seed`; external network |
| docker.md:338-382 | First deploy order; reset steps; load procedures run in one transaction and roll back on failure (TransformLoad Program.cs lines 229-252) |
| docker.md:394-404 | `AiDisclosureDialog` path, rendered in `root.tsx` line 85 inside `App`, `useState(defaultOpen)` closes only for the page load |
| docker.md:406-437 | DB-only file, services, `SQLSERVER_HOST_PORT` default 1434, `mail` profile, ports 1025/8025, uses `.env.dev` |
| docker.md:456-464 | Dev `pipeline` and `api` depend on `seaweedfs` with `service_started`; prod `api` waits for healthy `seaweedfs`, `web` waits for healthy `api` |
| docker.md:466-484 | Health check example and `api` dependency block |
| docker.md:490-505 | Dev volumes; prod volumes external |
| docker.md:511-519 | Project names table (`biergarten-dev`, `biergarten-test`, `biergarten`) |
| docker.md:546-551 | Test-results mount |
| docker.md:553-566 (except item 1) | External volumes; `down -v` leaves them |
| docker.md:576-587 | Container name `prod-env-sqlserver`, `/opt/mssql-tools18/bin/sqlcmd`, volume names |
| docker.md:591-605 | Image pin `2025-CU10-ubuntu-24.04` in all compose files; container names `<env>-env-sqlserver` |
| docker.md:609-613 | Networks `devnet`, `testnet`, `prodnet` |
| docker.md:619-636 | Environment variable names in the block exist in compose files |
| docker.md:641-716 | `dev-env-api`, `dev-env-sqlserver` names; compose commands |
| docker.md:720-725 | API and Specs Dockerfiles copy props and csproj files with `COPY --parents`; `# syntax=docker/dockerfile:1` |
| docker.md:746-748 | Resource links |

### docs/web/diagrams/deployment.md

Summary: 22 statements checked; 2 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/diagrams/deployment.md:56 | `unit-tests` runs "(`Biergarten.Api.Features.Tests`, `Biergarten.Api.Features.Tests.Common`, `Biergarten.Storage.Tests`)" | INCORRECT | No `Biergarten.Api.Features.Tests.Common` project exists. `apps/api/tests` holds only `Biergarten.Api.Features.Tests`, `Biergarten.Api.Specs` and the Dockerfile (`[96]`). The loop covers `apps/api/tests/*.Tests` and `libs/tests/*.Tests` (`[81]`). Fix: remove `Biergarten.Api.Features.Tests.Common`. |
| 2 | docs/web/diagrams/deployment.md:53 | `api-specs`, `unit-tests`, and `web-tests` "run ... in parallel once the loader completes" | PARTIAL | `api-specs` and `unit-tests` wait for `pipeline-transform-load`. `web-tests` has no `depends_on` and starts at once (`[90]`). `test.mmd` draws this correctly. Fix: "`web-tests` starts at once; the other two start after the loader completes". |
| 3 | docs/web/diagrams/deployment/test.mmd:9 (shown in deployment.md) | Loader node: "minimal: test.user only" | INCORRECT | The test loader runs the same `Load.*` procedures over the generated mocked data (`pipeline` runs `--mocked --truncate`, `[97]`; loader at `[98]`). Nothing in the pipeline or database code creates `test.user`; the Specs steps provision it (`[99]`). Fix: change the label to "mocked data". |
| 4 | docs/web/diagrams/deployment/test.mmd:11 | `unit-tests`: "Biergarten.Api.Features.Tests + Shared.*.Tests, one container" | INCORRECT | No `Shared.*.Tests` project exists; the lib test project is `Biergarten.Storage.Tests` (`[82]`, `[81]`). Fix: "Biergarten.Api.Features.Tests + Biergarten.Storage.Tests". |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| deployment.md:6-10 | Five diagrams (dev, test, prod, prod topology, db-only); solid arrows are traffic, dashed arrows `depends_on` (`-->>` in Mermaid) |
| deployment.md:12-46 | File names and `file=` includes all exist |
| deployment.md:32-36 | Only `web` publishes a host port (`127.0.0.1:5656`); `api`, `sqlserver`, `seaweedfs` publish none |
| deployment.md:52 | Dev: `devnet` bridge, volumes, startup order (app schema, Load schema, pipeline schema, generator on schema + seaweedfs, loader on Load schema + generator, API on loader) |
| deployment.md:53 (rest) | Test: `CLEAR_DATABASE=true`, `sqlserverdata-test`, `seaweedfsdata-test`, three separate containers |
| deployment.md:54 | Prod: `biergarten-prodnet`, three external volumes, `/keys` for `api`, startup order, migrate and seed as separate jobs |
| deployment.md:55 | DB-only: no `api` or `web`, `mailpit` behind `mail` profile, `SQLSERVER_HOST_PORT` default 1434, includes `seaweedfs` |
| deployment.md:56 (rest) | Dockerfile restores and builds `Biergarten.slnx`; `dotnet test` per project; Moq in use; no database needed for the Features tests |
| deployment.md:57 | `.trx` output |
| dev.mmd | Nodes, `depends_on` edges, ports 1434, 8080 (8081 exposed but the API listens only on 8080), 8025/1025, SMTP via `SMTP_HOST` from the env template, `localhost:8080` |
| db-only.mmd | Nodes, edges, ports 1434, 8025/1025, `mail` profile |
| prod.mmd | Nodes, `seaweedfs healthy` and `api healthy` edges, `:8333`, `:8080`, `127.0.0.1:5656`, migrate/seed note |
| prod-topology.mmd | `prodnet (biergarten-prodnet)`, `web`/`api`/`sqlserver`/`seaweedfs` nodes and edges, `http://api:8080`, `127.0.0.1:5656` |
| test.mmd (other lines) | Schema, staging, pipeline schema, generator, loader edges; `Specs` and `unit-tests` depend on the loader; `web-tests` has no dependency; TRX exports (Specs `results.trx`, one TRX per unit project); `web-tests` writes to `test-results/frontend` |


### docs/web/testing.md

Summary: about 120 statements checked; 4 incorrect, 2 stale, 5 partial, 1 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/testing.md:77 | `dotnet test --project libs/tests/Features.Tests.Common/Features.Tests.Common.csproj` | INCORRECT | `libs/tests/` holds only `Biergarten.Storage.Tests` [82]. No `Features.Tests.Common` project exists. Replace the line with `dotnet test --project libs/tests/Biergarten.Storage.Tests/Biergarten.Storage.Tests.csproj`. |
| 2 | docs/web/testing.md:71-72 | "Shared cross-cutting code (e.g. MediatR pipeline behaviors) has its own test project under `libs/tests/`" | INCORRECT | The behavior tests are in the Features test project, folder `Common/Behaviors` [100]. `libs/tests/` has only the storage tests [82]. Fix: say that the Features test project has a `Common/` folder for the pipeline behaviors, and that `libs/tests/Biergarten.Storage.Tests` covers the storage library. |
| 3 | docs/web/testing.md:238-239 | "`test-results/<Project>.cobertura.xml` for `Biergarten.Api.Features.Tests` and each `Shared.*.Tests` project" | INCORRECT | No `Shared.*.Tests` project exists [101]. The loop runs `apps/api/tests/*.Tests` and `libs/tests/*.Tests`, so the projects are `Biergarten.Api.Features.Tests` and `Biergarten.Storage.Tests` [81]. The files land in `deploy/compose/test-results/`, not a root `test-results/`. Fix: replace `Shared.*.Tests` with `Biergarten.Storage.Tests`. |
| 4 | docs/web/testing.md:269-289 | Baseline table with `Features.Users.Tests`, `Features.Breweries.Tests`, `Features.Emails.Tests`, `Features.Locations.Tests`, `Features.PhotoUpload.Tests`, `Features.Tests.Common`; "will come from the first CI run on `development` after this merges" | STALE | These six projects no longer exist. Slices share `Biergarten.Api.Features.Tests` [102] and `Features.Tests.Common` is gone [82]. The numbers are a one-time measurement and cannot be reproduced. `backend-tests` now writes `coverage.md` on each run [103]. Fix: remove the table or replace it with a current measurement. Remove the "after this merges" sentence. |
| 5 | docs/web/testing.md:194-198 | "Country, state/province, and city get-by-id/get-all queries and their handlers" | PARTIAL | Only cities have get-by-id and get-all queries [104]. Country and state/province have one lookup query each (ISO code to id) [105]. A third city lookup, `GetCity`, also exists [106]. |
| 6 | docs/web/testing.md:331-365 | Specs tree | PARTIAL | The tree has no `Persistence/` folder (`FeaturedBreweryWriteBatchTests.cs`, `UserWriteBatchTests.cs`) [107] and no `Steps/ApiStepsBase.cs` [108]. `Breweries.feature` also covers brewery ratings [109], but the tree comment lists only "create/read/update/delete and count". |
| 7 | docs/web/testing.md:414-446 | Users test tree | PARTIAL | The tree omits `Commands/UpdateLocationHandlerTests.cs` and `Commands/UploadCoverPhotoHandlerTests.cs` [110]. `TestSupport/` holds `UserManagerMockFactory.cs`. |
| 8 | docs/web/testing.md:448-457 | "`Beers/`, `Breweries/`, `Locations/` and `PhotoUpload/` ... follow the same shape: a `Commands/`/`Queries/` folder" | PARTIAL | `Beers/` also has `Controllers/` and `Dtos/`. `Breweries/` also has `BackgroundServices/`, `Repository/` and `Selection/` [111]. `PhotoUpload/` has only `Commands/`. The project also has top-level `Architecture/` and `Common/` folders, which the overview table (testing.md:23) does not list. |
| 9 | docs/web/testing.md:223-225 | "[ ] Beer post operations" under Planned coverage | STALE | Beer create, update, delete, rating, comment and like handler tests exist [112]. The Specs project has `Beers.feature` and `BeerSocial.feature` [113]. Remove the item or name the missing part. |
| 10 | docs/web/testing.md:463-484 | Unit test example (`LoginHandlerTests`) | PARTIAL | `LoginHandler` takes `(UserManager<ApplicationUser>, ITokenService)` [114]. The snippet makes an unused `Mock<IPasswordInfrastructure>`. The real test is in `Users/Queries` and sets up `FindByNameAsync` and `CheckPasswordAsync` [115]. The snippet is illustrative, but the extra mock is misleading. |
| 11 | docs/web/testing.md:17-20 | `docker compose --env-file deploy/compose/.env.test ... up -d` | PARTIAL | `.env.test` is git-ignored and made by `generate-env.sh` [116]. A fresh checkout has no such file, and the doc has no `deploy/compose/generate-env.sh deploy/compose/.env.test` step before the commands. |
| 12 | docs/web/testing.md:277-282 | Coverage percentages (33.0%, 28.5%, ...) | UNVERIFIABLE | These come from a past local run and need a running test stack to reproduce. Covered by issue 4. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| testing.md:22 | Specs: Reqnroll BDD tests against a live, seeded database |
| testing.md:23 | One Features.Tests project, Moq, no real database; the slice folders `Users/ Beers/ Breweries/ Emails/ Locations/ PhotoUpload/` exist |
| testing.md:24-25 | Storybook Vitest project and Storybook Playwright suite exist |
| testing.md:18-38 | `docker-compose.test.yaml`; services `api-specs`, `unit-tests`, `web-tests`, `sqlserver`, `seaweedfs`, `schema-application`, `schema-application-staging`, `schema-pipeline`, `pipeline`, `pipeline-transform-load`; `wait` on three test containers |
| testing.md:42-54 | Results land in `deploy/compose/test-results/`; file names `api-specs/results.trx`, `Biergarten.Api.Features.Tests.trx`, `frontend/vitest-storybook.xml`, `frontend/playwright-storybook.xml` |
| testing.md:57-62, 598, 625 | `down -v` command |
| testing.md:75-76 | Features.Tests commands and the `--filter-namespace "Biergarten.Api.Features.Tests.Users*"` filter |
| testing.md:80 | The `for proj in apps/api/tests/*.Tests/*.csproj libs/tests/*.Tests/*.csproj` loop |
| testing.md:85-86 | No database needed for handler tests |
| testing.md:90-100, 117-128, 577-582 | `npm run test:storybook`, `npm run test:storybook:playwright`, Playwright config starts or reuses Storybook |
| testing.md:104-113 | Specs command and needs (SQL Server, seeded DB, env variables) |
| testing.md:130-147 | `--headed`, `--ui`, `--browser.headless=false` commands; default `headless: true` in `apps/web/vite.config.ts` |
| testing.md:153-167 | Users coverage items, including account deletion, follow handlers and `UserFollow.feature` |
| testing.md:169-175 | Beers coverage items and the `Beers.feature` / `BeerSocial.feature` claims |
| testing.md:177-185 | Breweries coverage; `FeaturedBreweryBackgroundService` tests (logging, midnight schedule, startup retries, error and retry); `FeatureBreweryCommand`, `RandomSelection`, `ManualSelection` exist |
| testing.md:187-192 | Emails coverage (dispatch handlers, `EmailDispatcher`, `SmtpEmailProvider`, `EmailTemplateProvider`) |
| testing.md:194-198 | Create commands for country, state/province, city; city controller test |
| testing.md:200-205 | PhotoUpload handler and validator tests |
| testing.md:207-211 | `S3FileStorageProvider` and `S3RetryPolicy` tests, backoff, non-transient not retried |
| testing.md:213-219 | Frontend UI coverage (stories and Playwright specs for submit button, form field, navbar, themes, toast) |
| testing.md:223, 225 | Password reset and route integration coverage are still not present |
| testing.md:229-236 | `Microsoft.Testing.Extensions.CodeCoverage`, MTP, `global.json`, `--coverage --coverage-output-format cobertura`, `test-results/api-specs/coverage.cobertura.xml` |
| testing.md:249-268 | `backend-tests` job, XSLT 3.0 stylesheet, Saxon-HE from Maven Central with SHA-1 checksum, `coverage.md` artifact, GitLab coverage report, default threshold 50, "(low)" marker, `COVERAGE_THRESHOLD`, script usage |
| testing.md:293-307 | xUnit v3 on four test projects, `OutputType=Exe`, `global.json` MTP runner, `Microsoft.Testing.Extensions.TrxReport` with `--report-trx` flags |
| testing.md:309-327 | Reqnroll, AwesomeAssertions (central version in `Directory.Packages.props`), Moq |
| testing.md:333-365 | The 13 feature files, nine step files, `Registration/SliceRegistrationTests.cs`, three mocks and `TestApiFactory.cs` exist as listed |
| testing.md:398-410 | `SliceBoundaryTests`: NetArchTest.eNhancedEdition, allowed dependencies `Users`->`PhotoUpload` and `Emails`->`Users`, `Common` rule, Domain rule, IL limitation |
| testing.md:489-494 | `/api/auth/login` route |
| testing.md:498-531 | CI job names `backend-tests`, `frontend-tests`, `pipeline-tests`; `rules:changes` paths; all suites run on `development`; no tests on `production`; shared inputs; `resource_group: compose-test-env` on all three jobs; scripts in `.gitlab/ci/scripts/`; no inline shell |
| testing.md:533-542 | `runner-docker-prune.sh` prunes dangling images and 72-hour build cache, also the `biergarten-builder` cache for publish jobs, never volumes; `pipeline-tests` uses `docker rm -v` |
| testing.md:544-565 | `build --with-dependencies`, `up -d`, `wait`, `down -v`; container names `test-env-api-specs`, `test-env-unit-tests`; artifact `deploy/compose/test-results/` with `when: always` |
| testing.md:507, 573, 587 | Links `../branching/#pipelines`, `../../web/docker/`, `#running-tests-with-docker-recommended` resolve |
| testing.md:590-595 | Fixed container names, volumes `sqlserverdata-test` and `seaweedfsdata-test`, compose project `biergarten-test` |
| testing.md:613-618 | Test compose publishes no host ports; dev and db stacks bind host port 1434; `SQLSERVER_HOST_PORT` in `docker-compose.db.yaml` |

### docs/web/branching.md

Summary: about 45 statements checked; 0 incorrect, 0 stale, 0 partial, 12 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/branching.md:16-20 | Merge methods: `development` "Squash, then fast-forward"; `production` "Fast-forward. No squash." | UNVERIFIABLE | These are GitLab project settings. The repo has no file that sets them. History shows squashed subjects `... (!919)` [117]. `branch-policy.sh` enforces "no squash" on release MRs [118]. |
| 2 | docs/web/branching.md:22-23 | "Nobody pushes directly to `development` or `production`." | UNVERIFIABLE | Depends on protected-branch settings in GitLab. |
| 3 | docs/web/branching.md:43-44 | "The project uses the fast-forward merge method." | UNVERIFIABLE | GitLab setting, not in the repo. |
| 4 | docs/web/branching.md:58-59 | "`glab mr create` has no option to turn squash off, and the project turns squash on by default." | UNVERIFIABLE | Depends on the `glab` version and a GitLab setting. No source in the repo. |
| 5 | docs/web/branching.md:110-118 | Settings table: default branch, merge method, squash "Encourage", pipelines must succeed, protected branches (no push, Maintainers merge, no force push) | UNVERIFIABLE | All values are GitLab project settings. The local clone has `origin/HEAD -> origin/development`, which agrees with the default branch. |

(Rows 6-12 are the remaining GitLab-setting claims that depend on the same settings: "Pipelines must succeed ... blocks the merge" (branching.md:99, and `.gitlab/ci/branch-policy.yml:3`), "GitLab has no setting that limits which branch can target another" (branching.md:99), "`production` is always an ancestor of `development`" (branching.md:73-74), "GitLab fast-forwards ... No merge commit" (branching.md:69-71), "After the merge, both branches point to the same commit" (branching.md:71), "The job reads the squash option when the pipeline starts" (branching.md:107), and "A squash makes one new commit on `production` that `development` does not have" (branching.md:62-63). Each is GitLab behaviour or runtime state. The repo cannot confirm them. The job script reads `CI_MERGE_REQUEST_SQUASH_ON_MERGE` at run time [119].)

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| branching.md:12-14 | Two long-lived branches, `development` and `production`; `origin/HEAD` points to `development` |
| branching.md:16-19 | "CI publishes its images" for `production` |
| branching.md:29-37 | Branch from `development` with `git switch -c <area>/<short-name>`; the local branches (`beers/506-1-...`) follow the pattern |
| branching.md:41 | Squash merge gives the subject `<MR title> (!N)` (see `git log`: `... (!919)`) |
| branching.md:52-55 | `glab api -X POST "projects/:id/merge_requests"` with `source_branch`, `target_branch`, `squash=false`, `remove_source_branch=false` |
| branching.md:81-87 | Pipeline events table. MR rules for `format` and `doc-drift-map` run on every MR (`format.yml`); `branch-policy` runs only on MRs into `production` (`branch-policy.yml`); test jobs run on MRs by path and on `development`; `publish` runs on `production` and `v*` tags; `docs-pages` runs on `production` when `apps/docs`, `docs` or the docs CI files change; `deploy-production` is manual on `production` |
| branching.md:86-87 | Image tags `sha-<commit>`, `<version>` and `latest` (`build-and-push.sh`) |
| branching.md:89-91 | No tests run on a push to `production` |
| branching.md:93-95 | Links `../testing/#continuous-integration`, `../docker/#publishing-images-gitlabcipublishyml`, `../ansible/#deploy-from-gitlab-ci` resolve to existing headings |
| branching.md:100-105 | Job `branch-policy` in `.gitlab/ci/branch-policy.yml`; fails when source is not `development`, source is in a fork, or squash is on |


### docs/web/ansible.md

Summary: 118 statements checked; 0 incorrect, 0 stale, 0 partial, 4 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/web/ansible.md:43-64, 379-399 | Host provisioning by `aaronpo97/ansible-project`: `provision/group_vars/webservers.yml`, `provision/deploy-keys/biergarten-deploy.pub`, SSH port 1997, fail2ban, `AllowUsers`, `app_ports`, `deploy-apps/domains/thebiergarten.app.yml` | UNVERIFIABLE | These paths and behaviours are in a separate repository that is not in this checkout. Only the values that this repo shares are checked (port 1997 in `[120]`, upstream `127.0.0.1:5656` in `[121]`, `cert-name ayerble.com` in `[122]`). |
| 2 | docs/web/ansible.md:20-27, 68-119 | Host steps (AlmaLinux 10, SELinux, firewalld, rootless Docker, subuid, `machinectl`, `semanage`) | UNVERIFIABLE | Runtime host behaviour. No file in the repo can confirm it. |
| 3 | docs/web/ansible.md:348 | "Images built before the `/keys` directory was added lack it." | UNVERIFIABLE | Depends on registry image history. The current compose file mounts `dataprotection-prod:/keys` and sets `DATAPROTECTION_KEYS_PATH` ([123], [124]). "Deploy a `sha-` tag built from this change" has no referent ("this change" is undefined). Reword to name the commit or MR. |
| 4 | docs/web/ansible.md:373-375 | Images renamed in #769, tags from before the rename exist only under the old names | UNVERIFIABLE | The rename is confirmed by commit [125] ("Name compose services and images after the apps (#769)"). Registry contents cannot be checked from the repo. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| docs/web/ansible.md:22 | Preflight runs `docker version` and `docker compose version` |
| docs/web/ansible.md:27, 281 | CI uses `StrictHostKeyChecking=yes` with `DEPLOY_SSH_KNOWN_HOSTS` |
| docs/web/ansible.md:40, 292-296 | CI/CD variables `DEPLOY_SSH_PRIVATE_KEY`, `DEPLOY_SSH_KNOWN_HOSTS`, `DEPLOY_INVENTORY`, `DEPLOY_VAULT_YML`, `DEPLOY_VAULT_PASSWORD` (required only when the vault is encrypted) |
| docs/web/ansible.md:24, 154, 193 | `ansible_user` is `biergarten-deploy`, `inventory.ini` copied from `inventory.ini.example`, gitignored |
| docs/web/ansible.md:146-157 | `inventory.ini.example`, `group_vars/webservers/vault.yml.example` exist; `vault_smtp_host` and `vault_seaweedfs_public_url` keys exist in vault example |
| docs/web/ansible.md:161-178 | Files are gitignored (`inventory.ini`, `group_vars/**/vault.yml`, `.ssh_key`); `glab api projects/:id/variables/...` form |
| docs/web/ansible.md:182-186 | Deploys `deploy/compose/docker-compose.prod.yaml`; uses `.gitlab/ci/publish.yml`; docker CLI only, no Python SDK; `ansible.builtin` only; `requirements.yml` has `collections: []`; `ansible.cfg` sets inventory, `roles_path`, pipelining |
| docs/web/ansible.md:190-200 | Layout table: all listed paths exist with the stated purpose; `become` off in `ansible.cfg` |
| docs/web/ansible.md:206-212 | Run-time flags and defaults (`image_tag` no default; `biergarten_init`, `confirm_seed`, `skip_migrate`, `confirm_wipe` default false/required by `reset.yml`) |
| docs/web/ansible.md:216-221 | Role defaults: three flags false, `biergarten_health_url` `http://127.0.0.1:5656/healthz`, `biergarten_wait_timeout` 300, `biergarten_image_tag_pattern` |
| docs/web/ansible.md:225-230 | Group vars: `biergarten_deploy_dir` in the home of the user, three compose files, three volumes, `container_registry` `registry.gitlab.com` |
| docs/web/ansible.md:232-238 | `biergarten_env` rendered into `.env.prod` by `env.prod.j2`; SMTP_HOST and SEAWEEDFS_PUBLIC_URL from vault and preflight fails when empty; `seaweedfs` has no `ports`; link `../environment-variables/` target exists |
| docs/web/ansible.md:240-247 | Vault secret names match `vault.yml.example`; preflight rejects single quotes and newlines |
| docs/web/ansible.md:252-261 | Deploy commands; accepted tags match `build-and-push.sh` (`sha-<sha>` always, `<version>` and `latest` on `v*` tag) and the publish rules (production branch, `v*` tags) |
| docs/web/ansible.md:265-282 | `deploy-production` job in `.gitlab/ci/deploy.yml` (manual on `production`, after `publish`, `sha-<commit>` default, `resource_group: production`, environment `production`); script builds controller from `deploy/ansible/Dockerfile` with pinned `ansible-core`; writes `inventory.ini`, `vault.yml`, `.ssh_key` (mode 600); cleanup in `after_script`; key newline fix; no `become` |
| docs/web/ansible.md:298 | Job fails before connecting when a required variable is missing or not a File (`require_file`) |
| docs/web/ansible.md:302-312 | `DEPLOY_IMAGE_TAG` and `SKIP_MIGRATE` job variables and defaults; first deploy, `reset.yml`, `nginx.yml` are not run by CI |
| docs/web/ansible.md:316-329 | Deploy flow table: step order, tags, `0750` dir, `0600` `.env.prod`, `docker login`, pull for three compose files, volume creation, `up -d --wait sqlserver seaweedfs`, `schema-application` then `schema-application-staging`, `pipeline-transform-load`, full `up -d --wait`, `/healthz` 12 tries at 5 s, `compose ps` |
| docs/web/ansible.md:333-336 | Migration before full stack; `IMAGE_TAG` set once in play `environment`; `.env.prod` overwritten each run |
| docs/web/ansible.md:341-347 | First deploy command; three volumes; `dataprotection-prod` mounted at `/keys` in `api`; `AiDisclosureDialog` exists in the web app |
| docs/web/ansible.md:353-361 | Reset playbook: asserts `confirm_wipe`, `down --remove-orphans` when `.env.prod` exists, force-removes containers on the volumes, `docker volume rm -f` on all three |
| docs/web/ansible.md:366-376 | Rollback command; `BlockOnPossibleDataLoss=true` in the database `publish.sh` files; up task passes `--remove-orphans` |
| docs/web/ansible.md:400 | Port matches `biergarten_health_url` and the `web` service (`127.0.0.1:5656:5656`) |
| docs/web/ansible.md:404-410 | nginx reference role: `biergarten_nginx_apply` guard, `vhost.yml` backup/render/test/reload/restore/remove, `biergarten_nginx_manage_cert` default false, `biergarten_nginx_cert_domains`, cert condition on existing certificate |
| docs/web/ansible.md:414-420 | Troubleshooting messages: `biergarten_env.X is empty`, `image_tag is required`, nginx `become: true`, `run` tasks omit `--no-build` |
| docs/web/ansible.md:424-426 | Risks: nginx playbook is reference only; reset is destructive; token stored by `docker login` |


# Audit group 08: docs/pipeline (index, seed-backup, diagrams)

Commit `0cfa05d2`. Audit date 2026-12-28.

### docs/pipeline/index.md

Summary: about 140 statements checked; 1 incorrect, 2 stale, 4 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/pipeline/index.md:365-373 | Repo layout rows `.../Database.Pipeline.Generation/Infrastructure/CuratedData/Json/locations.json`, `citations.json`, `schemas/*.schema.json`, `personas.json`, `forenames-by-country.json`, `surnames-by-country.json`, `beer-styles.json`, and `.../Infrastructure/Generation/prompts/` | INCORRECT | No `Database.Pipeline.Generation` folder exists. All files are under `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/...` [126] [127]. The `wikidata-names-by-country.json` row at line 371 has the correct full path. Fix: use `.../Infrastructure/...` relative to `apps/pipeline/src/Biergarten.Pipeline/` for each row. |
| 2 | docs/pipeline/index.md:181 | "mirroring `Database.Schema`'s own Dockerfile/`publish.sh` pattern" | STALE | No `Database.Schema` project. The app schema project is `Biergarten.Database.Application` [128]. The Dockerfile comment says "matching the other Database.* Dockerfiles" [129]. Fix: name `Biergarten.Database.Application`. |
| 3 | docs/pipeline/index.md:137 | `--truncate`: "Clear the `Generated`/`Metadata` tables" | PARTIAL | `ClearAsync` also deletes `Reference.City` and keeps `Metadata.SystemPrompt` and `Metadata.GenerationBatchStatus` [130]. Fix: list `Generated.*`, `Metadata.GenerationRequest`/`GenerationBatch`, and `Reference.City`. |
| 4 | docs/pipeline/index.md:200 | Sample: "picking and removing from a shuffled copy of the curated list" | PARTIAL | The copy is not shuffled. Code picks a random index from a copy and removes it [131]. Fix: "picking at random from a copy and removing each pick". |
| 5 | docs/pipeline/index.md:232, 246 | "retries malformed responses up to three times" / "retries up to three times" | PARTIAL | `MaxAttempts = 3` is three attempts in total (two retries) [132]. Line 222 ("after three attempts") is correct. Fix: "up to three attempts". |
| 6 | docs/pipeline/index.md:236 | `SqlServerExportService` "upserts curated styles into `Reference.BeerStyle`" | PARTIAL | SQL is insert-if-missing by `StyleName`; no update [133]. Fix: "inserts missing curated styles". |
| 7 | docs/pipeline/index.md:230 | `CuratedJsonDataService` "takes a `CuratedDataFilePaths` DTO (locations/citations/personas/forenames/surnames/beer-styles paths)" | PARTIAL | The DTO also holds `LocationsSchemaPath`, `CitationsSchemaPath` and `WikidataNamesPath` [134]. Fix: add the three paths. |
| 8 | docs/pipeline/index.md:249 | Memoizes five `Load*()` methods | STALE (minor) | The class also memoizes wikidata names (`_wikidataNames`) [135]. This is an internal helper, so the list stays correct for the public interface. Low priority. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| index.md:14-20, 49-71 | .NET 10; providers OpenAI / OpenAI-compatible / mock; schemas `Generated`/`Reference`/`Metadata`; `Generated.*` loaded by `Biergarten.Pipeline.TransformLoad` via `Load.*` procedures in `Biergarten.Database.ApplicationStaging`; check-in/rating/follow loading unbuilt |
| index.md:79-120 | Build and run commands, project and sqlproj paths, `sqlpackage` publish, working directory and fixture file names, `prompts/` |
| index.md:126-143 | All CLI flags, short `-m`, defaults (`gpt-4o-mini`, `10`, `3`, prompt dir), mutually exclusive backends, endpoints `https://api.openai.com/v1` and `http://localhost:11434/v1`, `OPENAI_API_KEY`, `DB_CONNECTION_STRING` then `DB_SERVER`/`DB_NAME`/`DB_USER`/`DB_PASSWORD` fallback |
| index.md:145-171 | llama-server section (no code claims beyond CLI flags) |
| index.md:177-189 | Pipeline Dockerfile (two stages, ASP.NET 10, `libfontconfig1`, entrypoint), schema Dockerfile and `publish.sh` env vars, service order `schema-pipeline` -> `pipeline` (`--mocked --truncate`) -> `pipeline-transform-load` in dev, test and db compose files, `api` waits for loader in dev, CI publishes both images |
| index.md:199-206 | Pipeline stages: loader files and DTO, `WikipediaEnrichmentService` with `EnrichmentException`, `MockEnrichmentService`, `BreweryBriefSelector` (opening, building detail, ending place, brewing method; every entry once before repeat), `IAddressService.ReverseGeocodeAsync`, `IBreweryOwnerStrategy`, `BeerSelectionStrategy`, `ValidateBeer` with case/trim duplicate check, `SqlServerExportService` batch and request rows, simple console logger |
| index.md:208-222 | Skip-vs-stop behaviour, failure table (`GenerationEndpointException`, `DbException`, `InvalidOperationException`, owner strategy), batch marked `Failed`, exit code 1 |
| index.md:228-238 | Key components: `System.CommandLine` and DI, orchestrator batch `Running` -> `Completed`/`Failed`, `ChatResponseFormat.ForJsonSchema`, FNV hash mock, `NominatimAddressService` (placeholder "Address unavailable", shared limiter), `RoundRobinBreweryOwnerStrategy`, `Metadata` tables, payload descriptions |
| index.md:244-250 | Runtime table: pinned revision URL `https://{lang}.wikipedia.org/w/rest.php/v1/revision/{id}/html`, `.cache/wikipedia/<lang>/<revid>.json` (git-ignored by `*.[Cc]ache`), cache-miss warnings, 6,000 and 2,000 char limits, `"rate-limited"` named client, `NameSampler.Sample()` keyed by ISO 3166-1 |
| index.md:256-282 | Generated output tables: field names, 5 km jitter, `@thebiergarten.app`, age 19-48, `GenerationRequestID`, `GeneratedAt`, `CityID` |
| index.md:286-303 | Saved prompts: `GenerationRequest.UserPrompt`/`ErrorMessage`, batch `SystemPromptID`, SHA-256 `ContentHash` unique, null prompts when mocked, `--truncate` keeps system prompts, request saved before model call |
| index.md:309-314 | Consumer data shape columns exist in `Reference.City` / `Generated.*` |
| index.md:320-334 | Tech stack packages, csharpier 4-space, 100 columns |
| index.md:340-356 | Fixture strategy; mock swaps `IDataGenerator`, `IEnrichmentService`, `IAddressService`; `ICuratedDataService` reads disk |
| index.md:364-379 | 2,488 cities, 159 countries, 250 in Canada, 4,930 citations, schema paths, CC0 name files, `apps/database/...` project paths, TransformLoad, tests project (includes live-database tests), docs paths |
| index.md:387-398 | Code tour paths and file names |
| index.md:413-437 | TransformLoad runs the five `Load.*` procedures in order in one transaction; synonyms `Load.StagingBrewery/User/Beer/City/BeerStyle`; target tables; insert-if-not-exists idempotency; `Load.LoadBeers` |
| Links | `#10-load--etl-generatedreference--app-schema` matches heading in roadmap.md:331; links to ethics-and-known-issues, seed-backup, web/database all resolve |

### docs/pipeline/seed-backup.md

Summary: about 75 statements checked; 0 incorrect, 0 stale, 0 partial, 2 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/pipeline/seed-backup.md:31 | "at least 2 GB of memory for the SQL Server container" | UNVERIFIABLE | Vendor requirement of the SQL Server image; no source in the repo. |
| 2 | docs/pipeline/seed-backup.md:119 | "The output must contain `Successfully published database`" | UNVERIFIABLE | Message text is printed by `sqlpackage` [136]; depends on the external tool version. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :13-15 | Backup path `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`; production restores it; link to `docs/web/docker.md` "Production data" (heading exists, line 384) |
| :39-74 | Port 1435, `seed.env` ignored via `*.env`, env var names |
| :78-90 | Image `mcr.microsoft.com/mssql/server:2025-CU10-ubuntu-24.04`, `MSSQL_PID=Express`, linux/amd64 match docker-compose.prod.yaml |
| :107-131 | Schema Dockerfile path, env vars `DB_SERVER`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`, `CLEAR_DATABASE`; names `BiergartenPipeline` and `BiergartenPipeline_log` match the restore in TransformLoad `Program.cs:114-117` |
| :143-205 | Run directory, flags `--mocked`, `--openai`, `--model`, `--location-count`, `--beers-per-brewery`, `--truncate`, `--skip-avatar-upload`; avatars uploaded on restore; `--temperature`/`--top-p` rejected by reasoning models; link anchor `#running-against-llamacpp-llama-server` |
| :207-237 | Query columns and tables (`Metadata.GenerationBatch`, `GenerationRequest`, `Generated.User/Brewery/Beer`); 3 batches `User`/`Brewery`/`Beer`; status `3000` = Completed; mock model name `mock`; no-name city gets no user |
| :239-284 | Backup and restore commands; `Roadmap §10` anchor |
| :286-328 | `git add`, LFS attributes in `.gitattributes`, CI job `publish-pipeline-transform-load` in `.gitlab/ci/publish.yml` copies the backup into the `pipeline-transform-load` image; saved prompts include Wikipedia text |
| :330-369 | Container, volume, image names consistent with earlier steps; problems table |

### docs/pipeline/diagrams/current/activity.md

Summary: 4 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| activity.md:6-11 | No concurrency; `PipelineOrchestrator.RunAsync()`; sequential `foreach`; users complete before breweries |

### docs/pipeline/diagrams/current/activity.mmd

Summary: about 40 nodes checked; 0 incorrect, 1 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | activity.mmd:68-73 | `CompleteBrewBatch --> Finalize` (no beer stage) | STALE | `RunAsync` runs a `Beer` batch (`GenerateBeersAsync`, `ProcessBeerAsync`) after the brewery batch [137]. Fix: add Begin Beer batch, per-brewery `BeerSelectionStrategy.SelectStyles`, `PrepareBeer`, `ProcessBeerAsync`, Complete batch; the summary table also prints "Beers generated". |
| 2 | activity.mmd:40-41, 37 | `UserExportFail` "Exception during insert -> Log warning ... continue"; `UserGenFail` skips | PARTIAL | `DbException` and `GenerationEndpointException` are not skippable and end the run [138]. Same for brewery nodes. Fix: add a branch to `FailGenerationBatchAsync` -> exit 1 for those exceptions. |
| 3 | activity.mmd:14 | `ExportBeerStylesAsync` "upserts ... by StyleName" | PARTIAL | Insert-if-missing only [133]. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :6-9 | `root.Parse(args)`, invalid args -> exit 1, host builder bindings per backend |
| :11-12 | `InitializeAsync` seeds `GenerationBatchStatus` if missing; `--truncate` clears listed tables and keeps `SystemPrompt` |
| :15-20 | `SampleCities`, default 10, enrichment sources, 1 req/sec limiter shared with Nominatim, mock enrichment, skip brewery on failure, user batch with `sampled.Count` |
| :22-39 | Curated loads memoized, `NameSampler.Sample`, uniform persona, `PrepareUser`, request saved before call, 3 attempts, mock hash output |
| :41-50 | `UserIdentity.BuildEmail`/`GenerateDateOfBirth`, `ProcessUserAsync` city reuse and own transaction, `CompleteGenerationBatchAsync`, `FailGenerationBatchAsync` rethrows |
| :51-72 | Brewery batch with `enriched.Count`, `SelectOwner`, `BreweryBriefSelector.Next()`, equal context share, `CoordinateJitter` 5 km, `ReverseGeocodeAsync` null on failure, mock placeholder address, placeholder `AddressLine1`, `ProcessBreweryAsync`, `FinalizeAsync` logs distinct cities, Spectre summary, return 0 |

### docs/pipeline/diagrams/current/class.md

Summary: 0 statements checked beyond front matter and embed; 0 issues.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| class.md:1-7 | Title and `class.mmd` embed path resolve |

### docs/pipeline/diagrams/current/class.mmd

Summary: about 60 classes/members checked; 0 incorrect, 4 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | class.mmd:27-33 | `PipelineResult` has 5 fields | STALE | Record also has `BeersGenerated` and `BeersSkipped` [139]. |
| 2 | class.mmd:191-218 | `IExportService`/`SqlServerExportService` have no `ProcessBeerAsync` | STALE | [140] [141]. |
| 3 | class.mmd:302-317, 286-292, 319 | `UserRecord` has 6 fields; no `BeerRecord`, `GeneratedBeer` | STALE | `UserRecord` also has `UserAccountId`, `AvatarPhotoId`, `AvatarKey`, `PasswordHash` [142]. `BeerRecord` and `GeneratedBeer` exist [143] [144]. |
| 4 | class.mmd:5-24 | `PipelineOrchestrator` members | STALE | Constructor also takes `IUserAccountProvisioner`; methods `GenerateBeersAsync`, `ResolveAddressAsync`, `IsSkippable` missing [145] [146] [147]. |
| 5 | class.mmd:25 | Note: "GenerateUsersAsync/GenerateBreweriesAsync jitter each brewery's address ... GenerateBreweriesAsync additionally reverse-geocodes" | PARTIAL | Jitter and geocode both happen in `ResolveAddressAsync`, called from `GenerateBreweriesAsync` only [148]. `GenerateUsersAsync` does no jitter. |
| 6 | class.mmd:219, 154-162 | `ResolveCityIdAsync(...) Task~int~`; `GenerationValidation` without `ValidateBeer` | PARTIAL | Returns `Task<(int CityId, CityKey? PendingKey)>` [149]. `ValidateBeer`, `MaxBeerNameLength`, `MaxAbv`, `MaxIbu` exist [150]. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| Interfaces | `IBreweryOwnerStrategy`, `RoundRobinBreweryOwnerStrategy`, `CoordinateJitter`, `UserIdentity.BuildEmail/GenerateDateOfBirth`, `ICuratedDataService` (5 loads), `NameSampler.Sample`, `IEnrichmentService`, `WikipediaEnrichmentService` (`_memory`, `ReadAsync`, `FetchAsync`), `MockEnrichmentService`, `RateLimitingHandler`/`RequestThrottle` (`_gate`) |
| Generators | `IDataGenerator` members, `ChatClientDataGenerator` fields and `GenerateAsync`, `MockDataGenerator.DeterministicHash`, `IPromptDirectory.Load`, `PromptDirectory` (`_directory`, `_cache`) |
| Address/records | `IAddressService`, `NominatimAddressService`, `MockAddressService` placeholder `1 Beispielstrasse`/`10115`, `GenerationCall`, `BreweryBrief`, `BreweryBriefSelector.Next`, `City`, `Citation`, `WikipediaRevision`, `EnrichedCity`, `SourceExtract`, `BreweryRecord`, `GeneratedBrewery`, `GeneratedUser`, `BeerStyle`, relationship edges |
| Notes | `CuratedJsonDataService` note (schema validation, memoization, no in-memory substitute), `WikipediaEnrichmentService` cache path and warnings, shared `rate-limited` client, one transaction per `Process*` call |

### docs/pipeline/diagrams/planned/activity.md

Summary: 3 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| activity.md:6-20 | Planned design text. Current-state clause "sharing one `HttpClient`'s throttle with Wikipedia lookups, as it does today" is correct [151]. |

### docs/pipeline/diagrams/planned/activity.mmd

Summary: 2 current-state items checked; 0 incorrect, 0 stale, 1 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | activity.mmd BeerPhase block ("Phase 1b") | Beer phase, `IBeerSelectionStrategy.SelectStyles`, `GenerateBeerAsync`, `ProcessBeerAsync` shown as planned | PARTIAL | A sequential beer phase exists: `GenerateBeersAsync`, `BeerSelectionStrategy.SelectStyles` (static), `PrepareBeer`, `ProcessBeerAsync` [152]. Only the channel-based concurrency is still planned. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| BG3, UL4, UP | "not the shared one from today"; "each Load* call already memoized; --mocked still reads these files from disk" |

### docs/pipeline/diagrams/planned/class.md

Summary: 3 statements checked; 0 incorrect, 0 stale, 0 partial, 0 unverifiable.

#### Issues

None.

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| class.md:11-22 | No bespoke logging or channel namespace; the nine listed Mermaid namespaces all appear in `class.mmd` (lines 6, 154, 188, 265, 285, 300, 325, 340, 371) |

### docs/pipeline/diagrams/planned/class.mmd

Summary: 12 current-state notes checked; 0 incorrect, 4 stale, 2 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | class.mmd:149 | "PasswordHash is the one planned addition" to `UserRecord` | STALE | `UserRecord` already has `PasswordHash`, `UserAccountId`, `AvatarPhotoId`, `AvatarKey` [142]. |
| 2 | class.mmd:150 | "today's BreweryRecord(Address, Brewery, Metadata)" | STALE | Current record is `BreweryRecord(Address, Brewery, PostedByUserAccountId, GenerationRequestId)` [153]. |
| 3 | class.mmd:298 | "Today it hardcodes a 'brewing' query and a 'beer in {country}' query ... returning a plain string rather than a LocationContext" | STALE | Service reads pinned revisions per `City.Sources` and returns `IReadOnlyList<SourceExtract>` [154]. |
| 4 | class.mmd:369 | "GenerateBeerAsync ... not yet implemented on any backend" | STALE | Beer generation exists as `PrepareBeer` on both `ChatClientDataGenerator` and `MockDataGenerator` [155]. Checkin and rating generation remain unimplemented. |
| 5 | class.mmd:408 | "ProcessBeer/ProcessCheckin/... are the planned additions" | PARTIAL | `ProcessBeerAsync` is implemented [141]. Checkin, rating, follow and batched commits remain planned. |
| 6 | class.mmd:263 | "no Policy-shaped folder exists ... which Wikipedia queries to run, how to sample cities are hardcoded" | PARTIAL | `Orchestration/` holds `BeerSelectionStrategy` and `IBreweryOwnerStrategy`/`RoundRobinBreweryOwnerStrategy` [156]; planned `IBeerSelectionStrategy` is a static class today. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| :148 | `NameSampler.Sample()` is a free function; forename/surname lists keyed by ISO 3166-1; CC0 `popular-names-by-country-dataset` (confirmed in ethics doc line 172) |
| :183 | `GeneratorBackend` Mock/OpenAi/Ollama and one `ChatClientDataGenerator` for both |
| :283 | Five loads memoized; no in-memory substitute for `--mocked` |
| :319-320, 337 | `NominatimAddressService`, `MockAddressService`, `PromptDirectory` implemented; shared 1 req/sec limiter today |
| :369, 408 | Brewery and user generation, `InitializeAsync`, `ExportBeerStylesAsync`, batch begin/complete/fail, `ProcessBreweryAsync`, `ProcessUserAsync`, `FinalizeAsync` implemented; one transaction per call |


## Group 09: roadmap and ethics

### docs/pipeline/roadmap.md

Summary: 118 statements checked; 0 incorrect, 3 stale, 4 partial, 0 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/pipeline/roadmap.md:259-260 | "one `Random _random` instance ... (`Orchestration/PipelineOrchestrator.cs:27-29`)" | STALE | The field is now at lines 38-40. [157] Fix: cite `:38-40`, or drop the line numbers. |
| 2 | docs/pipeline/roadmap.md:13-17 and the front matter `description` (line 3) | "The pipeline generates brewery and user records today"; description "what's left ... beer ... generation" | STALE | The pipeline also generates beers: `GenerateBeersAsync` runs a Beer batch. [158] The roadmap's own sections 1, 4 and 5 mark beers done. Fix: "brewery, user, and beer records"; the description lists check-in, rating, and follow generation. |
| 3 | docs/pipeline/roadmap.md:452-454 | "Extending promotion/ETL (§10) to beers, check-ins, ratings, and follows" | STALE | `Load.LoadBeers` and `Load.LoadBeerStyles` exist and run. [159] [160] Section 10 itself marks beers loaded. Fix: "to check-ins, ratings, and follows". |
| 4 | docs/pipeline/roadmap.md:65-68 | "Nothing captures the database-assigned `UserID` after insert ... `PipelineOrchestrator` discards the result" | PARTIAL | `ProcessUserAsync` returns an int and the orchestrator discards it. [161] But the run keeps each user in `exportedUsers`, with the provisioned `UserAccountId` (a Guid), and the brewery stage uses it as owner. [162] Fix: say that the int `UserID` is discarded and that `UserRecord.UserAccountId` is the key kept. |
| 5 | docs/pipeline/roadmap.md:166 | "`ExportBeerStylesAsync` upserts curated styles" | PARTIAL | The SQL is insert-if-missing. It does not update an existing row. [163] Fix: "inserts styles that are not yet present, keyed by `StyleName`". |
| 6 | docs/pipeline/roadmap.md:237-241 | "`IBeerSelectionStrategy.SelectStyles` runs as a step inside the beer LLM worker" | PARTIAL | No `IBeerSelectionStrategy` interface exists. `BeerSelectionStrategy` is a static class, called from `GenerateBeersAsync` in the sequential loop. There is no LLM worker. [164] [165] Fix: use the real name and say "inside the beer loop". |
| 7 | docs/pipeline/roadmap.md:387-390 and :449-451 | "`ActivityWeightedFollowStrategy` (§6/§9 ...)"; "city/region query decision (§7)" | PARTIAL | Section 6 and section 9 do not mention a follow strategy. Section 3 lists `FollowGenerationStrategy`. The strategy is only in the planned diagrams. Section 7 holds no "city/region query decision". Fix: point to §3 and `diagrams/planned/`, and remove or define the §7 decision. |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| roadmap.md:19-22 | Everything runs sequentially in `async`/`foreach` loops |
| roadmap.md:28-56 | `GenerationRequestId` on user, brewery and beer records; `UserRecord` fields; `GeneratedUser` fields |
| roadmap.md:39-43 | `SampledName`, `ForenameEntry`, `LoadForenamesByCountry`/`LoadSurnamesByCountry`, free function `NameSampler.Sample` |
| roadmap.md:44-52 | `BeerStyle`, `GeneratedBeer`, `BeerRecord`, `ExportedBrewery` fields and roles; styles exported once to `Reference.BeerStyle` |
| roadmap.md:53-56 | `EnrichedCity.Context` holds `SourceExtract` with `Citation`; enrichment throws on unreadable source |
| roadmap.md:57-59 | `PrepareRegionContext` cuts to an equal share of `DefaultMaxTotalContextChars` at a word boundary; no `Completeness` |
| roadmap.md:60-61 | No `GeneratedCheckin`, `GeneratedRating`, `GeneratedFollow` |
| roadmap.md:62-64 | Orchestrator keeps `ExportedBrewery` entries |
| roadmap.md:72-94 | `CuratedJsonDataService`, memoised no-argument loads, `CuratedDataFilePaths`; `beer-styles.json`, `personas.json`; csproj copy items; `--mocked` swaps only `IDataGenerator`, `IEnrichmentService`, `IAddressService` |
| roadmap.md:97-116 | No `Policy`/`Strategy` folder; `GetLocationContextAsync` reads cited revisions; `SampleCities` pick-and-remove loop; `BeerSelectionStrategy.SelectStyles` is uniform, seeded, distinct, with no persona weighting; no check-in or follow strategy |
| roadmap.md:121-146 | `ChatClientDataGenerator` over `IChatClient`, `ForJsonSchema`; `MockDataGenerator` FNV-1a; three attempts with feedback; `ModelName`, system prompts, `Prepare*`/`GenerationCall`; `ValidateBeer` rules (key count, 100-char name, abv 0-67 and 2 decimals, ibu 0-120 whole, style ranges, duplicate name ignoring case and edge spaces); three prompt files; no check-in/rating methods or prompts |
| roadmap.md:152-174 | `IExportService`/`SqlServerExportService`; batch and request tables, statuses, `Failed` on exception; SHA-256 system prompt; `ProcessBeerAsync` FKs, checks, `InvalidOperationException`, `--truncate` reseed; no check-in/rating/follow export |
| roadmap.md:175-190 | One transaction per record; one `DbConnection`; `_cityIds` is a plain `Dictionary`; `ISqlConnectionFactory.CreateConnection()` |
| roadmap.md:196-258, 269-282 | Sequential loops; user batch completes before brewery batch; one `RequestThrottle` at 1 s on the `"rate-limited"` client for Wikipedia and Nominatim; no `IFilter`; `RunGenerationBatchAsync` helper; no idempotent retry key |
| roadmap.md:259-268 | `Random _random` is shared, seeded by `--seed`; `--mocked` is sequential |
| roadmap.md:286-297 | Wikipedia revisions; no pre-warming; in-run `Dictionary<WikipediaRevision, string>`; `.cache/wikipedia/{lang}/{revid}.json`; unique temp file on write |
| roadmap.md:303-312 | Fixture files copied to output; no check-in or rating fixture |
| roadmap.md:318-329 | `IAddressService.ReverseGeocodeAsync(longitude, latitude)`, Nominatim returns null on failure, mock placeholder, called per brewery, `Generated.User` has no coordinates; geocoding is inline |
| roadmap.md:333-377 | `Load` synonyms and five procedures; `PIPELINE_DB_NAME`; no MediatR; TransformLoad restores `pipeline.bak`, re-uploads avatars through `S3FileStorageProvider`, runs the procedures in one transaction; compose services and `--mocked --truncate`; seed path, Git LFS, `publish-pipeline-transform-load`, `git lfs pull`, prod migrate and seed files, UID/GID 10001, `biergartendata-prod` |
| roadmap.md:379-386 | `IBreweryOwnerStrategy`, `RoundRobinBreweryOwnerStrategy`, `PostedByUserAccountID` FK, `LoadBreweries` copies to `PostedByID`; batch fails with no users |
| roadmap.md:392-434 | `LoadBeerStyles`/`LoadBeers` behaviour and error text; idempotency key table; duplicate-beer warning; `sp_getapplock` with immediate failure; user conflict error; no check-in/rating/follow load |
| roadmap.md:164-165, 84, 366, links | Links `../#saved-prompts`, `../seed-backup/`, `../../pipeline/ethics-and-known-issues/`, `#suggested-build-order` resolve |

### docs/pipeline/ethics-and-known-issues.md

Summary: 150 statements checked; 0 incorrect, 1 stale, 1 partial, 5 unverifiable.

#### Issues

| # | Location | Statement (short quote) | Verdict | Evidence and fix |
| --- | --- | --- | --- | --- |
| 1 | docs/pipeline/ethics-and-known-issues.md:177-179 | "keeps the gender of each forename ... so persona and bio generation can use it later" | STALE | The user prompt already sends `## GENDER:` with `name.Gender`, and `USER_GENERATION.md` has a gender input. [166] [167] The gender is also stored in `Generated.User.Gender`. Fix: "the user prompt receives this gender, and it is stored in `Generated.User.Gender`". |
| 2 | docs/pipeline/ethics-and-known-issues.md:107 | Timeline "2026-11-22 First committed seed ... 7857afc8 (#784)" under "Dates come from the repository's Git history" | PARTIAL | Commit 7857afc8 is dated 2026-11-26. 2026-11-22 is the backup finish date. [168] Fix: use 2026-11-26 for the commit, or label the row as the generation date. |
| 3 | docs/pipeline/ethics-and-known-issues.md:630-1009 (Audit results: record counts, brewery IDs, address and postal results, ages, word counts, language-code counts, rejected counts, comparison table) | "149 breweries, 447 beers, 140 users ... 48 of 149 ..." | UNVERIFIABLE | These come from the data inside the LFS `.bak` files. Reading them needs a SQL Server restore, which the brief forbids. [169] Only these were checked: LFS oids and the 8,048,640-byte size match the pointers; the prompt hashes `62b539281fad`, `68e6ec3955fe`, `4c4991e74a1e`, `90b8c9d463bf`, `ce9d4334cc6c` equal the SHA-256 prefixes of the prompt files at e8fd7d60 and 7857afc8; Kolkata and Kalyan carry `["kn","en"]`; the Taiwan regex is `^\d{3}(?:\d{3})?$`; 12 Iraq cities remain in `locations.json`. |
| 4 | docs/pipeline/ethics-and-known-issues.md:245-256, 1016-1096 | Licence evidence table and references 1-32 | UNVERIFIABLE | They rest on external web pages and access dates. The audit makes no network calls. |
| 5 | docs/pipeline/ethics-and-known-issues.md:174-177 | Vendored name files are "unmodified copies" of the sigpwned release assets, "as of the week of 2023-07-08" | UNVERIFIABLE | The upstream release is external. The files exist and hold 106 forename and 75 surname countries. [170] |
| 6 | docs/pipeline/ethics-and-known-issues.md:314-415 (Hallucinated techniques, Osaka log and review), 318-330, 407-415 | Gemma 4 E4B observations; brewing-science and Sicilian/Welsh/Maori claims | UNVERIFIABLE | The model output and the expert judgement are runtime and external. The first commit does name `gemma-4-E4B`. [171] |

#### Verified statements

| Location | Statement (short quote) |
| --- | --- |
| ethics:77-85 | `--openai`, `--ollama --base-url`, `--mocked` options and their meaning |
| ethics:101-113 | Timeline commits and PR numbers: #199, #212, #236, #245 (2026-08-23), #646/#651/#652, #779, #802, #807, #828; C++ removal; gpt-4o-mini archive file name |
| ethics:124-139 | Wikipedia sources per city (pinned `oldid`, IEEE citation); 159 countries; 85 of 159 with no English `Beer in <country>` article |
| ethics:142-158 | `locations.json` citation IDs; `citations.json`; `CuratedJsonDataService` joins; `Json/schemas/`; `location_sources`, `sources`, `postal_code.sources`; 98 cities in Argentina, Brazil, Taiwan, Vietnam; `postal_code.method` example; notes field |
| ethics:170-182 | Name file paths; 106 forename and 75 surname countries; `SampledName`; `NameSampler` |
| ethics:184-229 | Wikidata file: 79 countries, 8,438 forenames, 9,987 surnames, 5,929 M and 2,509 F; merge errors on absent, invalid or duplicate lists; both scripts and their arguments; 300-name limit; birthplace codes AW, CW, GU, HK, MO, NC, PF, PR; rules (2 bearers, 10 names, 3 per gender, excluded surnames); excluded ID, MM, MN, MY, TH |
| ethics:231-237 | 16 of 159 countries and 119 of 2,488 cities lack names (BN BT GD GU ID KH LA LC LS MM MN MO MY SZ TH VU); user generation skips them |
| ethics:263-299 | Prompt directory and files; change-log commits exist with the stated dates and PR numbers; the prompts hold the named inputs, word ranges and blocklist entries |
| ethics:491-524 | `CoordinateJitter.WithinRange` 5 km disc; Nominatim reverse geocoding; `LogGeocodeMissing`; `Address unavailable` with empty `PostalCode`; mock address; `Generated.User` has no coordinates; pipeline overview documents the fallback |
| ethics:526-538 | `UserIdentity.GenerateDateOfBirth` ages 19 to 48; `RegisterUserValidator` minimum age 19 |
| ethics:540-563 | No alcohol-law check; `locations.json` still has Iraq cities; `Metadata.GenerationRequest.ErrorMessage`; skipped cities have no request row and are counted only |
| ethics:475-485 | No allowlist; `Generated.Brewery` has no `DescriptionLocalConfidence` column |
| ethics:565-601 | Audit checklist (emails use `thebiergarten.app`; Argon2 hash; 64-character seed password via `SeedPasswordGenerator`) |
| ethics:632-634, 813-817 | Seed paths, Git LFS oids `8d46a1e2` and `cb901c3a`, 8,048,640 bytes, SQL Server 2025 CU10 image, archived seed added by 7857afc8 as `seed/pipeline.bak`; the rename commit exists |
| ethics:663-672, 719-724, 744-747 | Language lists for Lankaran, Mingachevir, Poti, Lutsk, Ivano-Frankivsk, Dnipro, Hillah, Karbala, Kolkata, Kalyan, Vacoas; Taiwan regex |
| ethics:803-808, anchors and links | Internal anchors and the `../../pipeline/` and `roadmap.md` section 2 references resolve |


## References

[1] A. Po, "Biergarten.slnx" (source file `Biergarten.slnx`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 30–38. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/Biergarten.slnx#L30-38. Accessed: Dec. 28, 2026.  
[2] A. Po, "Biergarten.slnx" (source file `Biergarten.slnx`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 17–22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/Biergarten.slnx#L17-22. Accessed: Dec. 28, 2026.  
[3] A. Po, "Biergarten.slnx" (source file `Biergarten.slnx`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 27–29. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/Biergarten.slnx#L27-29. Accessed: Dec. 28, 2026.  
[4] A. Po, "Refactor documentation and diagrams for web/pipeline. (#272)," *The Biergarten App*, GitLab repository, commit 30317326, Sep. 02, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/30317326ce2387899983a31f61aa2af7327ef88e  
[5] A. Po, "diagrams" (directory `docs/web/diagrams`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/docs/web/diagrams. Accessed: Dec. 28, 2026.  
[6] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 16–17. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.dev.yaml#L16-17. Accessed: Dec. 28, 2026.  
[7] A. Po, "ConfigurationKeys.cs" (source file `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/libs/src/Biergarten.Configuration/ConfigurationKeys.cs. Accessed: Dec. 28, 2026.  
[8] A. Po, "ITokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 35–45. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Services/ITokenService.cs#L35-45. Accessed: Dec. 28, 2026.  
[9] A. Po, "docker-compose.prod.migrate.yaml" (source file `deploy/compose/docker-compose.prod.migrate.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 7. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.migrate.yaml#L7. Accessed: Dec. 28, 2026.  
[10] A. Po, "docker-compose.db.yaml" (source file `deploy/compose/docker-compose.db.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 7. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.db.yaml#L7. Accessed: Dec. 28, 2026.  
[11] A. Po, "Program.cs" (source file `apps/api/src/Biergarten.Api/Program.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 27–30. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/Program.cs#L27-30. Accessed: Dec. 28, 2026.  
[12] A. Po, "ConfigurationKeys.cs" (source file `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 46–47. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/libs/src/Biergarten.Configuration/ConfigurationKeys.cs#L46-47. Accessed: Dec. 28, 2026.  
[13] A. Po, "Biergarten.Api.Features.csproj" (source file `apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj. Accessed: Dec. 28, 2026.  
[14] A. Po, "SliceBoundaryTests.cs" (source file `apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 10–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs#L10-12. Accessed: Dec. 28, 2026.  
[15] A. Po, "Repository" (directory `apps/api/src/Biergarten.Api.Features/Users/Repository`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Repository. Accessed: Dec. 28, 2026.  
[16] A. Po, "CreateBrewery" (directory `apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery. Accessed: Dec. 28, 2026.  
[17] A. Po, "ServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 29–33. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs#L29-33. Accessed: Dec. 28, 2026.  
[18] A. Po, "ServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 40. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs#L40. Accessed: Dec. 28, 2026.  
[19] A. Po, "ServiceCollectionExtensions.cs" (source file `apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 58–72. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/ServiceCollectionExtensions.cs#L58-72. Accessed: Dec. 28, 2026.  
[20] A. Po, "Biergarten.Api.csproj" (source file `apps/api/src/Biergarten.Api/Biergarten.Api.csproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 18–21. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/Biergarten.Api.csproj#L18-21. Accessed: Dec. 28, 2026.  
[21] A. Po, "BeerController.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 224. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs#L224. Accessed: Dec. 28, 2026.  
[22] A. Po, "BeerStyleController.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerStyleController.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerStyleController.cs. Accessed: Dec. 28, 2026.  
[23] A. Po, "BeerController.cs" (source file `apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 75. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Beers/Controllers/BeerController.cs#L75. Accessed: Dec. 28, 2026.  
[24] A. Po, "Entities" (directory `apps/api/src/Biergarten.Api.Domain/Entities`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Domain/Entities. Accessed: Dec. 28, 2026.  
[25] A. Po, "Argon2Infrastructure.cs" (source file `libs/src/Biergarten.Security/Argon2Infrastructure.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/libs/src/Biergarten.Security/Argon2Infrastructure.cs#L12. Accessed: Dec. 28, 2026.  
[26] A. Po, "Argon2PasswordHasher.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/Argon2PasswordHasher.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/Argon2PasswordHasher.cs#L10. Accessed: Dec. 28, 2026.  
[27] A. Po, "UserRegisteredNotificationHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Emails/Notifications/UserRegisteredNotificationHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Emails/Notifications/UserRegisteredNotificationHandler.cs#L15. Accessed: Dec. 28, 2026.  
[28] A. Po, "Commands" (directory `apps/api/src/Biergarten.Api.Features/Locations/Commands`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Locations/Commands. Accessed: Dec. 28, 2026.  
[29] A. Po, "Biergarten.Api.Features.csproj" (source file `apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 18–23. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Biergarten.Api.Features.csproj#L18-23. Accessed: Dec. 28, 2026.  
[30] A. Po, "IUserListRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/IUserListRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 15. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Repository/IUserListRepository.cs#L15. Accessed: Dec. 28, 2026.  
[31] A. Po, "main.ts" (source file `apps/web/.storybook/main.ts`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 4. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/web/.storybook/main.ts#L4. Accessed: Dec. 28, 2026.  
[32] A. Po, "ui" (directory `apps/web/app/components/ui`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/web/app/components/ui. Accessed: Dec. 28, 2026.  
[33] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 290. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L290. Accessed: Dec. 28, 2026.  
[34] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 309. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L309. Accessed: Dec. 28, 2026.  
[35] A. Po, "docker-compose.db.yaml" (source file `deploy/compose/docker-compose.db.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.db.yaml. Accessed: Dec. 28, 2026.  
[36] A. Po, "docker-compose.prod.migrate.yaml" (source file `deploy/compose/docker-compose.prod.migrate.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.migrate.yaml. Accessed: Dec. 28, 2026.  
[37] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 32. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L32. Accessed: Dec. 28, 2026.  
[38] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 121. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L121. Accessed: Dec. 28, 2026.  
[39] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 225. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L225. Accessed: Dec. 28, 2026.  
[40] A. Po, "FeaturedDatesTypeHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedDatesTypeHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 22. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedDatesTypeHandler.cs#L22. Accessed: Dec. 28, 2026.  
[41] A. Po, "FeaturedBreweryBackgroundService.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 95. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs#L95. Accessed: Dec. 28, 2026.  
[42] A. Po, "Add the random and manual featured brewery writes (!916)," *The Biergarten App*, GitLab repository, commit 18e3d8e4, Dec. 24, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/18e3d8e4fbc96405428f35cffeeaa0a9df2a5c2e  
[43] A. Po, "Rotate the featured brewery daily in a background service (!918)," *The Biergarten App*, GitLab repository, commit b4005f59, Dec. 27, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/b4005f59ee772c2b3c224ff89f1f2b602b8a97c3  
[44] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 285. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L285. Accessed: Dec. 28, 2026.  
[45] A. Po, "BreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 310. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs#L310. Accessed: Dec. 28, 2026.  
[46] A. Po, "Write brewery updates, deletes and ratings as single SQL batches (#853)," *The Biergarten App*, GitLab repository, commit b6f2f69c, Dec. 04, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/b6f2f69c3b120453f22d1a730720a9f89d70ea4a  
[47] A. Po, "UploadCoverPhotoHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/UploadCoverPhoto/UploadCoverPhotoHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 24. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/UploadCoverPhoto/UploadCoverPhotoHandler.cs#L24. Accessed: Dec. 28, 2026.  
[48] A. Po, "UploadAvatarHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/UploadAvatar/UploadAvatarHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 19. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Commands/Profile/UploadAvatar/UploadAvatarHandler.cs#L19. Accessed: Dec. 28, 2026.  
[49] A. Po, "Biergarten.Api.csproj" (source file `apps/api/src/Biergarten.Api/Biergarten.Api.csproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 20. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/Biergarten.Api.csproj#L20. Accessed: Dec. 28, 2026.  
[50] A. Po, "TokenRefresh.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/TokenRefresh.feature`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Features/TokenRefresh.feature. Accessed: Dec. 28, 2026.  
[51] A. Po, "Confirmation.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/Confirmation.feature`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Features/Confirmation.feature. Accessed: Dec. 28, 2026.  
[52] A. Po, "AccessTokenValidation.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/AccessTokenValidation.feature`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Features/AccessTokenValidation.feature. Accessed: Dec. 28, 2026.  
[53] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 42–55. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L42-55. Accessed: Dec. 28, 2026.  
[54] A. Po, "ConfigurationKeys.cs" (source file `libs/src/Biergarten.Configuration/ConfigurationKeys.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 5–7. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/libs/src/Biergarten.Configuration/ConfigurationKeys.cs#L5-7. Accessed: Dec. 28, 2026.  
[55] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 463. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L463. Accessed: Dec. 28, 2026.  
[56] A. Po, "TokenService.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 65–76. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Services/TokenService.cs#L65-76. Accessed: Dec. 28, 2026.  
[57] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 87–124. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L87-124. Accessed: Dec. 28, 2026.  
[58] A. Po, "DapperUserStore.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 182–189. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Identity/DapperUserStore.cs#L182-189. Accessed: Dec. 28, 2026.  
[59] A. Po, "UpdatePasswordValidator.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Account/UpdatePassword/UpdatePasswordValidator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 12–30. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Commands/Account/UpdatePassword/UpdatePasswordValidator.cs#L12-30. Accessed: Dec. 28, 2026.  
[60] A. Po, "schema.dbml" (source file `apps/database/Biergarten.Database.Application/schema.dbml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/schema.dbml. Accessed: Dec. 28, 2026.  
[61] A. Po, "UserRefreshToken.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Tables/Auth/UserRefreshToken.sql. Accessed: Dec. 28, 2026.  
[62] A. Po, "BreweryPostRating.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Brewery/BreweryPostRating.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Tables/Brewery/BreweryPostRating.sql. Accessed: Dec. 28, 2026.  
[63] A. Po, "CreateStateProvinceHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Commands/CreateStateProvince/CreateStateProvinceHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Locations/Commands/CreateStateProvince/CreateStateProvinceHandler.cs. Accessed: Dec. 28, 2026.  
[64] A. Po, "LoadGeography.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadGeography.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 7–20. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadGeography.sql#L7-20. Accessed: Dec. 28, 2026.  
[65] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 141. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L141. Accessed: Dec. 28, 2026.  
[66] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 160. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L160. Accessed: Dec. 28, 2026.  
[67] A. Po, "UserListRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserListRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 175–181. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Repository/UserListRepository.cs#L175-181. Accessed: Dec. 28, 2026.  
[68] A. Po, "SqlWriteErrors.cs" (source file `apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 18–27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Common/SqlWriteErrors.cs#L18-27. Accessed: Dec. 28, 2026.  
[69] A. Po, "FeaturedBreweryRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 144. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs#L144. Accessed: Dec. 28, 2026.  
[70] A. Po, "UserProfile.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 10. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql#L10. Accessed: Dec. 28, 2026.  
[71] A. Po, "UserListRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserListRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 153. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Repository/UserListRepository.cs#L153. Accessed: Dec. 28, 2026.  
[72] A. Po, "migrate.yml" (source file `deploy/ansible/roles/biergarten/tasks/migrate.yml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/ansible/roles/biergarten/tasks/migrate.yml. Accessed: Dec. 28, 2026.  
[73] A. Po, "UserProfileRepository.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 150–157. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs#L150-157. Accessed: Dec. 28, 2026.  
[74] A. Po, "docker-compose.db.yaml" (source file `deploy/compose/docker-compose.db.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 8. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.db.yaml#L8. Accessed: Dec. 28, 2026.  
[75] A. Po, "Biergarten.Database.Application.sqlproj" (source file `apps/database/Biergarten.Database.Application/Biergarten.Database.Application.sqlproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Biergarten.Database.Application.sqlproj. Accessed: Dec. 28, 2026.  
[76] A. Po, "UserCoverPhoto.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserCoverPhoto.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Tables/Social/UserCoverPhoto.sql. Accessed: Dec. 28, 2026.  
[77] A. Po, "UserProfile.sql" (source file `apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 26–27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application/Tables/Social/UserProfile.sql#L26-27. Accessed: Dec. 28, 2026.  
[78] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.dev.yaml#L3. Accessed: Dec. 28, 2026.  
[79] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L3. Accessed: Dec. 28, 2026.  
[80] A. Po, "Give each compose file a fixed project name (#773)," *The Biergarten App*, GitLab repository, commit 8f3daac2, Nov. 25, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/8f3daac2d2e696ebc823359b6d35acb0d6dfd967  
[81] A. Po, "Dockerfile" (source file `apps/api/tests/Dockerfile`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Dockerfile#L16. Accessed: Dec. 28, 2026.  
[82] A. Po, "tests" (directory `libs/tests`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/libs/tests. Accessed: Dec. 28, 2026.  
[83] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 34. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.yaml#L34. Accessed: Dec. 28, 2026.  
[84] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 106. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.yaml#L106. Accessed: Dec. 28, 2026.  
[85] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 84. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.dev.yaml#L84. Accessed: Dec. 28, 2026.  
[86] A. Po, "publish.yml" (source file `.gitlab/ci/publish.yml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 32–39. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/.gitlab/ci/publish.yml#L32-39. Accessed: Dec. 28, 2026.  
[87] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 233–237. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L233-237. Accessed: Dec. 28, 2026.  
[88] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 174–176. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L174-176. Accessed: Dec. 28, 2026.  
[89] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 205–207. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L205-207. Accessed: Dec. 28, 2026.  
[90] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 221–231. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L221-231. Accessed: Dec. 28, 2026.  
[91] A. Po, "docker-compose.dev.yaml" (source file `deploy/compose/docker-compose.dev.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 165–166. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.dev.yaml#L165-166. Accessed: Dec. 28, 2026.  
[92] A. Po, "Dockerfile" (source file `apps/api/src/Biergarten.Api/Dockerfile`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 25–31. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/Dockerfile#L25-31. Accessed: Dec. 28, 2026.  
[93] A. Po, "ethics-and-known-issues.md" (source file `docs/pipeline/ethics-and-known-issues.md`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 111. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/docs/pipeline/ethics-and-known-issues.md#L111. Accessed: Dec. 28, 2026.  
[94] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 15–16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.yaml#L15-16. Accessed: Dec. 28, 2026.  
[95] A. Po, "Dockerfile" (source file `apps/api/src/Biergarten.Api/Dockerfile`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 4–5. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api/Dockerfile#L4-5. Accessed: Dec. 28, 2026.  
[96] A. Po, "tests" (directory `apps/api/tests`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests. Accessed: Dec. 28, 2026.  
[97] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 108. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L108. Accessed: Dec. 28, 2026.  
[98] A. Po, "docker-compose.test.yaml" (source file `deploy/compose/docker-compose.test.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 134–154. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.test.yaml#L134-154. Accessed: Dec. 28, 2026.  
[99] A. Po, "AuthSteps.cs" (source file `apps/api/tests/Biergarten.Api.Specs/Steps/AuthSteps.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 74–76. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Steps/AuthSteps.cs#L74-76. Accessed: Dec. 28, 2026.  
[100] A. Po, "Behaviors" (directory `apps/api/tests/Biergarten.Api.Features.Tests/Common/Behaviors`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Common/Behaviors. Accessed: Dec. 28, 2026.  
[101] A. Po, "Biergarten.slnx" (source file `Biergarten.slnx`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 45. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/Biergarten.slnx#L45. Accessed: Dec. 28, 2026.  
[102] A. Po, "Biergarten.Api.Features.Tests.csproj" (source file `apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj. Accessed: Dec. 28, 2026.  
[103] A. Po, "tests.yml" (source file `.gitlab/ci/tests.yml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 50–72. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/.gitlab/ci/tests.yml#L50-72. Accessed: Dec. 28, 2026.  
[104] A. Po, "GetAllCitiesQuery.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Queries/GetAllCities/GetAllCitiesQuery.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Locations/Queries/GetAllCities/GetAllCitiesQuery.cs. Accessed: Dec. 28, 2026.  
[105] A. Po, "GetCountryQuery.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Queries/GetCountry/GetCountryQuery.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 5. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Locations/Queries/GetCountry/GetCountryQuery.cs#L5. Accessed: Dec. 28, 2026.  
[106] A. Po, "GetCityQuery.cs" (source file `apps/api/src/Biergarten.Api.Features/Locations/Queries/GetCity/GetCityQuery.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Locations/Queries/GetCity/GetCityQuery.cs. Accessed: Dec. 28, 2026.  
[107] A. Po, "Persistence" (directory `apps/api/tests/Biergarten.Api.Specs/Persistence`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Persistence. Accessed: Dec. 28, 2026.  
[108] A. Po, "ApiStepsBase.cs" (source file `apps/api/tests/Biergarten.Api.Specs/Steps/ApiStepsBase.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Steps/ApiStepsBase.cs. Accessed: Dec. 28, 2026.  
[109] A. Po, "Breweries.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/Breweries.feature`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 145–198. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Features/Breweries.feature#L145-198. Accessed: Dec. 28, 2026.  
[110] A. Po, "Commands" (directory `apps/api/tests/Biergarten.Api.Features.Tests/Users/Commands`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Users/Commands. Accessed: Dec. 28, 2026.  
[111] A. Po, "Biergarten.Api.Features.Tests" (directory `apps/api/tests/Biergarten.Api.Features.Tests`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests. Accessed: Dec. 28, 2026.  
[112] A. Po, "Commands" (directory `apps/api/tests/Biergarten.Api.Features.Tests/Beers/Commands`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Beers/Commands. Accessed: Dec. 28, 2026.  
[113] A. Po, "Beers.feature" (source file `apps/api/tests/Biergarten.Api.Specs/Features/Beers.feature`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Specs/Features/Beers.feature. Accessed: Dec. 28, 2026.  
[114] A. Po, "LoginHandler.cs" (source file `apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/Login/LoginHandler.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 14. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/src/Biergarten.Api.Features/Users/Commands/Authentication/Login/LoginHandler.cs#L14. Accessed: Dec. 28, 2026.  
[115] A. Po, "LoginHandlerTests.cs" (source file `apps/api/tests/Biergarten.Api.Features.Tests/Users/Queries/LoginHandlerTests.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 27–50. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/api/tests/Biergarten.Api.Features.Tests/Users/Queries/LoginHandlerTests.cs#L27-50. Accessed: Dec. 28, 2026.  
[116] A. Po, "compose-tests-prepare.sh" (source file `.gitlab/ci/scripts/compose-tests-prepare.sh`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 8. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/.gitlab/ci/scripts/compose-tests-prepare.sh#L8. Accessed: Dec. 28, 2026.  
[117] A. Po, "Serve the breweries page from the featured endpoint and show featured dates (!919)," *The Biergarten App*, GitLab repository, commit 0cfa05d2, Dec. 27, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/0cfa05d28118d73578adc1f2b3d68f98e06d3eee  
[118] A. Po, "branch-policy.sh" (source file `.gitlab/ci/scripts/branch-policy.sh`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 16–20. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/.gitlab/ci/scripts/branch-policy.sh#L16-20. Accessed: Dec. 28, 2026.  
[119] A. Po, "branch-policy.sh" (source file `.gitlab/ci/scripts/branch-policy.sh`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/.gitlab/ci/scripts/branch-policy.sh#L16. Accessed: Dec. 28, 2026.  
[120] A. Po, "inventory.ini.example" (source file `deploy/ansible/inventory.ini.example`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 3. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/ansible/inventory.ini.example#L3. Accessed: Dec. 28, 2026.  
[121] A. Po, "main.yml" (source file `deploy/ansible/roles/biergarten_nginx/defaults/main.yml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 6. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/ansible/roles/biergarten_nginx/defaults/main.yml#L6. Accessed: Dec. 28, 2026.  
[122] A. Po, "main.yml" (source file `deploy/ansible/roles/biergarten_nginx/defaults/main.yml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 9. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/ansible/roles/biergarten_nginx/defaults/main.yml#L9. Accessed: Dec. 28, 2026.  
[123] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 49. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.yaml#L49. Accessed: Dec. 28, 2026.  
[124] A. Po, "docker-compose.prod.yaml" (source file `deploy/compose/docker-compose.prod.yaml`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 67. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/deploy/compose/docker-compose.prod.yaml#L67. Accessed: Dec. 28, 2026.  
[125] A. Po, "Name compose services and images after the apps (#769)," *The Biergarten App*, GitLab repository, commit 9855e9da, Nov. 25, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/9855e9dadce3c5d7ef738910a72bcfb39162c663  
[126] A. Po, "Json" (directory `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json. Accessed: Dec. 28, 2026.  
[127] A. Po, "prompts" (directory `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts. Accessed: Dec. 28, 2026.  
[128] A. Po, "Biergarten.Database.Application" (directory `apps/database/Biergarten.Database.Application`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/tree/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Application. Accessed: Dec. 28, 2026.  
[129] A. Po, "Dockerfile" (source file `apps/database/Biergarten.Database.Pipeline/Dockerfile`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 5–6. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Pipeline/Dockerfile#L5-6. Accessed: Dec. 28, 2026.  
[130] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 521–530. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L521-530. Accessed: Dec. 28, 2026.  
[131] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 214–222. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L214-222. Accessed: Dec. 28, 2026.  
[132] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 27. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L27. Accessed: Dec. 28, 2026.  
[133] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 73–77. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L73-77. Accessed: Dec. 28, 2026.  
[134] A. Po, "CuratedDataFilePaths.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedDataFilePaths.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 14–24. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedDataFilePaths.cs#L14-24. Accessed: Dec. 28, 2026.  
[135] A. Po, "CuratedJsonDataService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 25–30. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/CuratedJsonDataService.cs#L25-30. Accessed: Dec. 28, 2026.  
[136] A. Po, "publish.sh" (source file `apps/database/Biergarten.Database.Pipeline/publish.sh`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.Pipeline/publish.sh. Accessed: Dec. 28, 2026.  
[137] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 105–114. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L105-114. Accessed: Dec. 28, 2026.  
[138] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 207–208. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L207-208. Accessed: Dec. 28, 2026.  
[139] A. Po, "PipelineResult.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineResult.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 5–13. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineResult.cs#L5-13. Accessed: Dec. 28, 2026.  
[140] A. Po, "IExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/IExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 74. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/IExportService.cs#L74. Accessed: Dec. 28, 2026.  
[141] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 292. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L292. Accessed: Dec. 28, 2026.  
[142] A. Po, "UserRecord.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Users/UserRecord.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 5–17. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Users/UserRecord.cs#L5-17. Accessed: Dec. 28, 2026.  
[143] A. Po, "BeerRecord.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Beers/BeerRecord.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Beers/BeerRecord.cs. Accessed: Dec. 28, 2026.  
[144] A. Po, "GeneratedBeer.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Beers/GeneratedBeer.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Beers/GeneratedBeer.cs. Accessed: Dec. 28, 2026.  
[145] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 24–36. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L24-36. Accessed: Dec. 28, 2026.  
[146] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 364. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L364. Accessed: Dec. 28, 2026.  
[147] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 391. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L391. Accessed: Dec. 28, 2026.  
[148] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 364–389. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L364-389. Accessed: Dec. 28, 2026.  
[149] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 448. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L448. Accessed: Dec. 28, 2026.  
[150] A. Po, "GenerationValidation.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/GenerationValidation.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 133–151. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/GenerationValidation.cs#L133-151. Accessed: Dec. 28, 2026.  
[151] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Program.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 193–207. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Program.cs#L193-207. Accessed: Dec. 28, 2026.  
[152] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 391–446. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L391-446. Accessed: Dec. 28, 2026.  
[153] A. Po, "BreweryRecord.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Breweries/BreweryRecord.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 6–11. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Breweries/BreweryRecord.cs#L6-11. Accessed: Dec. 28, 2026.  
[154] A. Po, "WikipediaEnrichmentService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 37–63. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/WikipediaEnrichmentService.cs#L37-63. Accessed: Dec. 28, 2026.  
[155] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 51. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L51. Accessed: Dec. 28, 2026.  
[156] A. Po, "IBreweryOwnerStrategy.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/IBreweryOwnerStrategy.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/IBreweryOwnerStrategy.cs. Accessed: Dec. 28, 2026.  
[157] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 38–40. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L38-40. Accessed: Dec. 28, 2026.  
[158] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 78–110. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L78-110. Accessed: Dec. 28, 2026.  
[159] A. Po, "Program.cs" (source file `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 24–31. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs#L24-31. Accessed: Dec. 28, 2026.  
[160] A. Po, "LoadBeers.sql" (source file `apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBeers.sql`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/database/Biergarten.Database.ApplicationStaging/Procedures/Load/LoadBeers.sql. Accessed: Dec. 28, 2026.  
[161] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 260. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L260. Accessed: Dec. 28, 2026.  
[162] A. Po, "UserRecord.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Users/UserRecord.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 12–16. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Domain/Models/Users/UserRecord.cs#L12-16. Accessed: Dec. 28, 2026.  
[163] A. Po, "SqlServerExportService.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 72–77. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/SqlServerExportService.cs#L72-77. Accessed: Dec. 28, 2026.  
[164] A. Po, "BeerSelectionStrategy.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/BeerSelectionStrategy.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 6–12. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/BeerSelectionStrategy.cs#L6-12. Accessed: Dec. 28, 2026.  
[165] A. Po, "PipelineOrchestrator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 403. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Orchestration/PipelineOrchestrator.cs#L403. Accessed: Dec. 28, 2026.  
[166] A. Po, "ChatClientDataGenerator.cs" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, lines 172–178. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/ChatClientDataGenerator.cs#L172-178. Accessed: Dec. 28, 2026.  
[167] A. Po, "USER_GENERATION.md" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts/USER_GENERATION.md`), *The Biergarten App*, GitLab repository, commit 0cfa05d2, line 17. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts/USER_GENERATION.md#L17. Accessed: Dec. 28, 2026.  
[168] A. Po, "Seed production from a Git LFS tracked pipeline.bak (#784)," *The Biergarten App*, GitLab repository, commit 7857afc8, Nov. 26, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/7857afc81aa031f8b391bb6d9634ccef521cd53e  
[169] A. Po, "Biergarten.Database.Pipeline.bak" (source file `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/seed/Biergarten.Database.Pipeline.bak. Accessed: Dec. 28, 2026.  
[170] A. Po, "forenames-by-country.json" (source file `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/forenames-by-country.json`), *The Biergarten App*, GitLab repository, commit 0cfa05d2. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/blob/0cfa05d28118d73578adc1f2b3d68f98e06d3eee/apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/forenames-by-country.json. Accessed: Dec. 28, 2026.  
[171] A. Po, "Create biergarten brewery pipeline project (#199)," *The Biergarten App*, GitLab repository, commit 898cc897, Apr. 18, 2026. [Online]. Available: https://gitlab.com/aaronpo97/the-biergarten-app/-/commit/898cc8971b3d4b6d06ecb98500b568641bbe0b51  
