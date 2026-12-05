---
title: Testing strategy — unit, integration, and Storybook suites
description:
  "Testing strategy and how to run the unit, integration, and Storybook suites."
lastUpdated: 2026-11-03
tags:
  - testing
  - ci
  - xunit-v3
  - reqnroll
  - storybook
---

This document describes the testing strategy and how to run tests for The
Biergarten App.

## Overview

The project uses a multi-layered testing approach across backend and frontend:

| Suite                          | Purpose                                                                                                                                                                                                                                                                                             |
| ------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Biergarten.Api.Specs**                  | BDD integration tests using Reqnroll (Gherkin), run against a live, seeded database                                                                                                                                                                                                                 |
| **Biergarten.Api.Features.Tests** | One unit test project for all backend feature slices, with one folder per slice (`Users/`, `Beers/`, `Breweries/`, `Emails/`, `Locations/`, `PhotoUpload/`), covering each slice's command/query handlers, with dependencies mocked via Moq (no real database required) |
| **Storybook Vitest project**   | Browser-based interaction tests for shared website stories                                                                                                                                                                                                                                          |
| **Storybook Playwright suite** | Browser checks against Storybook-rendered components                                                                                                                                                                                                                                                |

## Running tests with Docker (recommended)

To run all tests, use Docker Compose, which sets up an isolated test
environment:

```bash
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests web-tests
```

This command:

1. Starts a fresh SQL Server instance
2. Publishes the database schema
3. Seeds test data
4. Executes all test suites in parallel, including the frontend's Storybook
   Vitest and Playwright suites (`web-tests`, which needs no database)
5. Exports results to `./test-results/`
6. Returns once all three test containers have exited

`wait` blocks until `api-specs`, `unit-tests`, and `web-tests` have all
stopped, regardless of which one finishes first. Long-running services
(`sqlserver`, `seaweedfs`) and the one-shot `schema-application` /
`schema-application-staging` / `schema-pipeline` /
`pipeline` / `pipeline-transform-load` jobs keep running in
the background alongside them and are torn down separately (see below);
`wait` doesn't touch them.

### View test results

The `./test-results` volume mount in `docker-compose.test.yaml` resolves
relative to that file's own directory, so results land in `deploy/compose/test-results/`,
not a `test-results/` at the repository root:

```bash
# List test result files
ls -la deploy/compose/test-results/

# View specific test results
cat deploy/compose/test-results/api-specs/results.trx
cat deploy/compose/test-results/Features.Tests.trx
cat deploy/compose/test-results/frontend/vitest-storybook.xml
cat deploy/compose/test-results/frontend/playwright-storybook.xml
```

### Clean up

```bash
# Remove test containers and volumes
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

## Running tests locally

You can run individual test projects locally without Docker:

### Feature slice and shared unit tests

One `Biergarten.Api.Features.Tests` project holds the unit tests for every feature slice, one
folder per slice, covering their command/query handlers. Shared cross-cutting code (e.g. MediatR pipeline behaviors) has its
own test project under `libs/tests/`. Run these from the repo root:

```bash
dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj
dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj -- --filter-namespace "Biergarten.Api.Features.Tests.Users*"  # one slice
dotnet test --project libs/tests/Features.Tests.Common/Features.Tests.Common.csproj

# Or run all of them at once via the solution:
for proj in apps/api/tests/*.Tests/*.csproj libs/tests/*.Tests/*.csproj; do dotnet test --project "$proj"; done
```

**Requirements**:

- No database required (handlers are tested with their repository/service
  dependencies mocked via Moq)

### Frontend Storybook tests

```bash
cd apps/web
npm install
npm run test:storybook
```

### Integration tests (Biergarten.Api.Specs)

```bash
# From the repo root
dotnet test --project apps/api/tests/Biergarten.Api.Specs/Biergarten.Api.Specs.csproj
```

**Requirements**:

- SQL Server instance running
- Database migrated and seeded
- Environment variables set (DB connection, JWT secret)

**Purpose**:

- Verifies shared stories such as form fields, submit buttons, navbar states,
  toasts, and the theme gallery
- Runs in browser mode via Vitest and Storybook integration

### Frontend Playwright Storybook tests

```bash
cd apps/web
npm install
npm run test:storybook:playwright
```

**Requirements**:

- Storybook dependencies installed
- Playwright browser dependencies installed
- The command will start or reuse the Storybook server defined in
  `playwright.storybook.config.ts`

### Running Storybook tests with a visible browser

Both of the above run headless by default. To watch the browser while debugging
a failure:

```bash
# Playwright Storybook suite
npx playwright test -c playwright.storybook.config.ts --headed
# or the interactive step-through runner
npx playwright test -c playwright.storybook.config.ts --ui

# Vitest/story play-function suite
npx vitest run --project storybook --browser.headless=false
# or Vitest's own UI (drop `run` for watch mode)
npx vitest --project storybook --browser.headless=false --ui
```

The default (`headless: true`) is set in `apps/web/vite.config.ts`.

## Test coverage

### Current coverage

**Biergarten.Api.Features.Tests/Users**:

- User registration with validation
- User login with JWT token generation
- Email confirmation and confirmation-email resend
- Refresh token exchange
- JWT token generation, validation, and claims handling
- Invalid credentials and 404 error responses (via Biergarten.Api.Specs)
- Account management: username, email, password, and profile updates, and
  account deletion (blocked while dependent posts, comments, or photos exist)
- User get-by-id/get-all queries
- Follow and unfollow, follow status, and the following list (handler tests,
  plus `UserFollow.feature` in Biergarten.Api.Specs, which also covers follow cleanup on
  account deletion)

**Biergarten.Api.Features.Tests/Breweries**:

- Brewery create/update/delete commands and get-by-id/get-all/count queries
- Brewery location queries: all locations, and locations within a given range of
  a coordinate

**Biergarten.Api.Features.Tests/Emails**:

- Registration and resend-confirmation email dispatch handlers
- `EmailDispatcher`: dispatching through the configured email provider
- `SmtpEmailProvider`: sending over SMTP
- `EmailTemplateProvider`: template rendering

**Biergarten.Api.Features.Tests/Locations**:

- Country, state/province, and city create commands and their handlers
- Country, state/province, and city get-by-id/get-all queries and their handlers
- The city controller

**Biergarten.Api.Features.Tests/PhotoUpload**:

- Upload command handler: storage key construction, content type passthrough,
  and photo persistence via the mocked storage provider and repository
- Upload validator: min/max file size bounds, and PNG/JPEG/WebP signature checks
  (including rejection of files with a mismatched or missing signature)

**Biergarten.Storage.Tests**:

- `S3FileStorageProvider` and `S3RetryPolicy`: retrying transient S3 errors with
  exponential backoff, while non-transient errors (for example access denied)
  are not retried

**Frontend UI Coverage**:

- Shared submit button states
- Form field happy path and error presentation
- Navbar guest, authenticated, and mobile behavior
- Theme gallery rendering across Biergarten themes
- Toast interactions and themed notification display

### Planned coverage

- [ ] Password reset functionality
- [ ] Beer post operations
- [ ] Frontend route integration coverage beyond Storybook stories

## Coverage reports

Backend test projects collect line and branch coverage via
`Microsoft.Testing.Extensions.CodeCoverage`, the MTP-native coverage extension,
since these xUnit v3 projects run as standalone `Microsoft.Testing.Platform`
executables (see `global.json`); `coverlet.collector` only works under VSTest.

Each `dotnet test` invocation passes
`--coverage --coverage-output-format cobertura`, so every run now writes a
Cobertura XML report alongside its `.trx` file:

- `test-results/<Project>.cobertura.xml` for `Biergarten.Api.Features.Tests` and each
  `Shared.*.Tests` project
- `test-results/api-specs/coverage.cobertura.xml` for `Biergarten.Api.Specs`

These are uploaded as part of the existing `test-results` CI artifact — no
separate workflow step was needed. Cobertura reports carry per-package and
per-class breakdown natively, so handlers, validators, repositories, and
pipeline behaviours can be assessed separately without extra tooling.

### Markdown coverage report

The `backend-tests` job converts every `*.cobertura.xml` under `test-results/`
into one Markdown report using an XSLT 3.0 stylesheet
(`.github/scripts/cobertura-to-markdown.xsl`, run by Saxon-HE through
`.github/scripts/cobertura-to-markdown.sh`). The report is appended to the
GitHub job summary and uploaded as `coverage.md` in the
`coverage-report-backend` artifact. It contains a summary table per project, a
package breakdown, and the lowest-covered classes; rows below the threshold
(default 50% line coverage) are marked with "(low)".

To render a local report from downloaded artifacts:

```bash
.github/scripts/cobertura-to-markdown.sh path/to/test-results coverage.md
```

Set `COVERAGE_THRESHOLD` to change the flag threshold. Java 11 or later is
required; `cobertura-to-markdown.sh` downloads Saxon-HE from Maven Central and
verifies its checksum.

### Baseline

First local run (DB-independent projects only — `Biergarten.Api.Specs` needs the live
seeded database, so its baseline will come from the first CI run on `main` after
this merges):

| Project                    | Line coverage    | Branch coverage |
| -------------------------- | ---------------- | --------------- |
| Biergarten.Api.Features.Users.Tests       | 33.0% (590/1787) | 34.6% (94/272)  |
| Biergarten.Api.Features.Breweries.Tests   | 28.5% (266/934)  | 27.2% (37/136)  |
| Biergarten.Api.Features.Emails.Tests      | 8.9% (146/1647)  | 6.0% (14/232)   |
| Biergarten.Api.Features.Locations.Tests   | 34.4% (62/180)   | 33.3% (2/6)     |
| Biergarten.Api.Features.PhotoUpload.Tests | 49.8% (136/273)  | 62.5% (35/56)   |
| Biergarten.Api.Features.Tests.Common   | 97.4% (74/76)    | 100% (22/22)    |

The five `Features.*.Tests` rows were measured when each slice had its own test
project. The slices now share `Biergarten.Api.Features.Tests`, so the next run reports one row
for it.

Whether to enforce a threshold against this baseline — and if so, as an absolute
floor or per-PR diff coverage — is a separate decision.

## Testing frameworks and tools

### xUnit v3

- Primary unit testing framework (all seven backend test projects run on
  `xunit.v3`)
- Used for handler and service layer tests
- Supports parallel test execution
- Test projects are self-contained executables (`OutputType=Exe`); each runs
  standalone via `Microsoft.Testing.Platform` rather than through VSTest
- `global.json` pins `dotnet test` to the
  `Microsoft.Testing.Platform` runner, which .NET 10 SDK requires for `xunit.v3`
  projects — see
  [Testing with `dotnet test`](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test)
- TRX output goes through the `Microsoft.Testing.Extensions.TrxReport` extension
  and the `--report-trx`/`--report-trx-filename` flags, not the VSTest
  `--logger` syntax

### Reqnroll (Gherkin/BDD)

- Behavior-driven development framework
- Used for API integration tests
- Human-readable test scenarios in `.feature` files

### AwesomeAssertions

- Expressive assertion library, forked from FluentAssertions after its license
  change
- Makes test assertions more readable
- The version centrally managed in `Directory.Packages.props`; used across all
  active test projects

### Moq

- Mocking framework for .NET
- Used in Service layer tests
- Enables isolated unit testing

## Test structure

### Biergarten.Api.Specs (integration tests)

```
Biergarten.Api.Specs/
├── Features/
│   ├── Registration.feature            # Registration scenarios, including a failing mail server
│   ├── Login.feature                   # Login scenarios
│   ├── Confirmation.feature            # Email confirmation scenarios
│   ├── ResendConfirmation.feature      # Resend-confirmation scenarios, including a failing mail server
│   ├── TokenRefresh.feature            # Refresh token scenarios
│   ├── AccessTokenValidation.feature   # Protected endpoint access scenarios
│   ├── Beers.feature                   # Beer create/read/update/delete, per-brewery list and style list scenarios
│   ├── Breweries.feature               # Brewery create/read/update/delete and count scenarios
│   ├── NotFound.feature                # 404 handling
│   ├── AccountManagement.feature       # Username, email, password, profile updates and account deletion
│   ├── UserFollow.feature              # Follow, unfollow, follow status and the following list
│   └── PublicUserProfile.feature       # Public profile scenarios
├── Steps/
│   ├── AuthSteps.cs                    # Step definitions for the Auth features
│   ├── UserSteps.cs                    # Step definitions for the public profile & user-account features
│   ├── AccountSteps.cs                 # Step definitions for the account management feature
│   ├── EmailSteps.cs                   # Step definitions for email dispatch assertions and mail-server failures
│   ├── FollowSteps.cs                  # Step definitions for the follow feature
│   ├── BeerSteps.cs                    # Step definitions for the Beers feature
│   ├── BrewerySteps.cs                 # Step definitions for the Breweries feature
│   └── ApiGeneralSteps.cs              # Shared/general step definitions
├── Registration/
│   └── SliceRegistrationTests.cs       # Every slice validator and MediatR handler is registered (no database)
├── Mocks/
│   ├── MockEmailDispatcher.cs          # Substitutes Biergarten.Api.Features.Emails' IEmailDispatcher (can be set to fail)
│   ├── MockEmailProvider.cs            # Substitutes Biergarten.Api.Features.Emails' IEmailProvider
│   └── MockFileStorageProvider.cs      # Substitutes Biergarten.Storage's IFileStorageProvider
└── TestApiFactory.cs                   # Test server setup (swaps in the mocks above)
```

**Example Feature**:

```gherkin
Feature: User Registration
  As a user
  I want to register
  So that I can access the platform

Scenario: Successful user registration
  Given I have valid registration details
  When I register a new account
  Then I should receive a JWT token
  And my account should be created
```

### Biergarten.Api.Features.Tests/Architecture

`SliceBoundaryTests` uses NetArchTest (the maintained `NetArchTest.eNhancedEdition`
package) to read the compiled assemblies and fail when:

- a slice uses another slice's types, other than the two allowed dependencies
  (`Users` → `PhotoUpload`, `Emails` → `Users`), which the test lists;
- `Common` uses any slice;
- `Biergarten.Api.Domain` uses feature code, `Biergarten.Data`, Dapper, SqlClient
  or ASP.NET Core.

NetArchTest reads IL, so a reference that exists only in source (for example
inside `nameof`) is not checked.

### Biergarten.Api.Features.Tests/Users

```
Biergarten.Api.Features.Tests/Users/
├── Commands/
│   ├── RegisterUserHandlerTests.cs
│   ├── RegisterUserValidatorTests.cs
│   ├── ConfirmUserHandlerTests.cs
│   ├── ResendConfirmationEmailHandlerTests.cs
│   ├── RefreshTokenHandlerTests.cs
│   ├── RefreshTokenValidatorTests.cs
│   ├── LoginValidatorTests.cs          # tests LoginCommand's validator
│   ├── UpdateUsernameHandlerTests.cs
│   ├── UpdateUsernameValidatorTests.cs
│   ├── UpdateEmailHandlerTests.cs
│   ├── UpdateEmailValidatorTests.cs
│   ├── UpdatePasswordHandlerTests.cs
│   ├── UpdatePasswordValidatorTests.cs
│   ├── UpdateProfileHandlerTests.cs
│   ├── UpdateProfileValidatorTests.cs
│   ├── DeleteAccountHandlerTests.cs
│   ├── FollowUserHandlerTests.cs
│   └── UnfollowUserHandlerTests.cs
├── Queries/
│   ├── LoginHandlerTests.cs            # tests LoginCommand, despite the folder name
│   ├── GetAllUsersHandlerTests.cs
│   ├── GetFollowingHandlerTests.cs
│   ├── GetFollowStatusHandlerTests.cs
│   ├── GetPublicUserProfileByIdHandlerTests.cs
│   └── GetUserByIdHandlerTests.cs
├── Services/
│   ├── TokenServiceRefreshTests.cs
│   └── TokenServiceValidationTests.cs
└── TestSupport/                        # shared test fixtures/helpers
```

`Beers/`, `Breweries/`, `Locations/` and `PhotoUpload/` in `Biergarten.Api.Features.Tests` follow the same
shape: a `Commands/`/`Queries/`
folder with one test file per handler, plus a `*ValidatorTests.cs` file beside
each handler whose command or query has a FluentValidation validator
(`Breweries/` has one of these in `Queries/` as well, for the
nearby-search query). `Emails/` differs: its handlers respond to
MediatR notifications, so those test files live under `Notifications/`, with the
dispatcher and SMTP provider tests in `Services/` and the template provider
tests in `Templates/`. `Locations/` also has a `Controllers/`
folder for the city controller tests.

## Writing tests

### Unit test example (xUnit)

```csharp
public class LoginHandlerTests
{
    [Fact]
    public async Task Handle_WithValidData_ReturnsPayloadWithMatchingUsername()
    {
        // Arrange
        var userManagerMock = UserManagerMockFactory.Create();
        var passwordInfraMock = new Mock<IPasswordInfrastructure>();
        var tokenServiceMock = new Mock<ITokenService>();
        var handler = new LoginHandler(userManagerMock.Object, tokenServiceMock.Object);
        // ...set up mocks for a known user/credential...

        // Act
        var result = await handler.Handle(new LoginCommand("testuser", "password123"), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().NotBeNullOrEmpty();
    }
}
```

### Integration test example (Reqnroll)

```gherkin
Scenario: User login with valid credentials
  Given a registered user with username "testuser"
  When I POST to "/api/auth/login" with valid credentials
  Then the response status should be 200
  And the response should contain a JWT token
```

## Continuous integration

The `.github/workflows/tests.yml` GitHub Actions workflow runs on every push and
pull request to `main`. It runs the same test Docker Compose configuration used
locally, so backend and frontend tests execute in the same containerized
environment in CI as they do on a developer machine.

A `changes` job diffs the pull request against its base branch (pushes to `main`
always take the full-suite path) and sets `backend`/`frontend` outputs based on
which paths changed. Two downstream jobs each run only when their output is
`true`:

- `backend-tests` builds and runs `api-specs` and `unit-tests` (and, as their
  compose dependencies, `schema-application`/`schema-application-staging`/
  `schema-pipeline`/`pipeline`/
  `pipeline-transform-load`), triggered by changes under
  `apps/api/**`, `apps/pipeline/**`, `apps/database/**`, `libs/**` or the root
  .NET build files.
- `web-tests` builds and runs `web-tests`, triggered by changes under
  `apps/web/**`.

Changes to shared inputs - the compose files, `generate-env.sh`, or the
workflow file itself - set both outputs to
`true` regardless of what else changed. A final `tests-passed` job always runs
(even when one or both test jobs were skipped) and fails only if a job that did
run actually failed; this is the job to mark as a required status check in
branch protection, since the individual test jobs may legitimately not run at
all for a given diff.

Each test job builds only the services it needs and waits on just the containers
it started, for example:

```bash
# backend-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml build --with-dependencies api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

Each job inspects the exit code of the test containers it started (for example
`test-env-api-specs` and `test-env-unit-tests` for `backend-tests`) after `wait`
returns and fails if any of them is non-zero. `./test-results/` is uploaded as a
build artifact (`test-results-backend` or `test-results-frontend`) regardless of
outcome.

`up -d` + `wait` keeps container teardown independent of any single container's
exit. In `backend-tests`, the one-shot `schema-application`/
`schema-application-staging`/`schema-pipeline`/
`pipeline`/`pipeline-transform-load` containers exit 0
partway through the run; because `wait` blocks on both test containers, their
early exit doesn't end the run prematurely.

Exit codes:

- `0` - All tests passed
- Non-zero - Test failures occurred

The frontend's Storybook Vitest and Playwright suites run inside the
`web-tests` container (see [Docker Guide](../../web/docker/)), built and
run by the `web-tests` CI job rather than a separate test runner step. To
run them locally without Docker:

```bash
cd apps/web
npm ci
npm run test:storybook
npm run test:storybook:playwright
```

### Running the workflow locally with `act`

[`act`](https://github.com/nektos/act) replays `.github/workflows/*.yml` on your
own machine using Docker, so you can reproduce a CI run (or a fix for one)
without pushing a branch.

**Install** (macOS):

```bash
brew install act
```

**Run the workflow** from the repo root:

```bash
act push \
  -j backend-tests \
  -W .github/workflows/tests.yml \
  -P ubuntu-26.04=catthehacker/ubuntu:act-latest \
  --container-architecture linux/amd64
```

- `-j backend-tests` runs that job plus the `changes` job it depends on (act
  resolves the `needs` chain automatically); swap in `web-tests` to run the
  other one. Omitting `-j` runs every job, with `changes` deciding via its
  outputs whether `backend-tests`/`web-tests` actually execute.
- `-P ubuntu-26.04=catthehacker/ubuntu:act-latest` pins the runner image act
  uses to impersonate `ubuntu-26.04`, which is what every job in this workflow
  declares via `runs-on`. The label has to match exactly: mapping
  `ubuntu-latest` instead leaves `ubuntu-26.04` unmapped, and act's first run
  prompts interactively to choose a default image size, which hangs/fails under
  a non-interactive shell.
- `--container-architecture linux/amd64` is required on Apple Silicon: the
  `sqlserver` service's image is amd64-only, and act needs to know to emulate
  that platform for the whole job container, not just that one service.
- No secrets or `.actrc` are needed: `generate-env.sh` creates its own
  `.env.test` with freshly randomized values, same as in real CI.

**Known act-only limitation**: the "Upload test results" step
(`actions/upload-artifact@v4`) fails locally with
`Unable to get the ACTIONS_RUNTIME_TOKEN env variable`. act doesn't provide a
real Actions artifact backend, so this step, and only this step, is expected to
fail under act even when everything else passes. It works normally on
GitHub-hosted runners.

**Stale local state**: `docker-compose.test.yaml` uses fixed container names and
named volumes (`sqlserverdata-test`, `seaweedfsdata-test`) scoped to the `biergarten-test`
compose project. If a previous local run (via `act` or a manual `docker compose`
invocation) didn't get torn down, its SQL Server volume can persist with an old
`sa` password baked in, while a fresh `.env.test` generates a new one each run,
causing `Login failed for user 'sa'` errors that look like a test bug but are
really a leftover volume. Clear it before re-running:

```bash
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

## Troubleshooting

### Tests failing due to database connection

Ensure SQL Server is running and environment variables are set:

```bash
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml ps
```

### Port conflicts

`docker-compose.test.yaml` doesn't publish any host ports — `sqlserver` and
every other test service are reachable only on the isolated `testnet` network —
so a local port 1433 conflict can't come from this stack. It applies to the
dev/db-only stacks instead (`docker-compose.dev.yaml` and
`docker-compose.db.yaml` bind SQL Server to host port 1434 by default): stop other
SQL Server instances, or set `SQLSERVER_HOST_PORT` for `docker-compose.db.yaml`.

### Stale test data

Clean up test database:

```bash
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

### View container logs

```bash
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml logs <service-name>
```

## Best practices

1. **Isolation**: Each test should be independent and not rely on other tests
2. **Cleanup**: Use fixtures and dispose patterns for resource cleanup
3. **Mocking**: Mock external dependencies in unit tests
4. **Descriptive Names**: Use clear, descriptive test method names
5. **Arrange-Act-Assert**: Follow AAA pattern in unit tests
6. **Given-When-Then**: Follow GWT pattern in BDD scenarios
