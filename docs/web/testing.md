---
title: Testing strategy — unit, integration, and Storybook suites
description: 'Testing strategy and how to run the unit, integration, and Storybook suites.'
lastUpdated: 2026-12-28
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

| Suite                             | Purpose                                                                                                                                                                                                                                                                 |
| --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Biergarten.Api.Specs**          | BDD integration tests using Reqnroll (Gherkin), run against a live, seeded database                                                                                                                                                                                     |
| **Biergarten.Api.Features.Tests** | One unit test project for all backend feature slices, with one folder per slice (`Users/`, `Beers/`, `Breweries/`, `Emails/`, `Locations/`, `PhotoUpload/`), covering each slice's command/query handlers, with dependencies mocked via Moq (no real database required) |
| **Biergarten.Pipeline.Tests**     | Tests for the seed-data pipeline, run by the `pipeline-tests` CI job against its own SQL Server                                                                                                                                                                         |
| **Frontend Vitest unit project**  | Node tests for server-side helpers in the website (`app/**/*.test.ts`)                                                                                                                                                                                                  |
| **Storybook Vitest project**      | Browser-based interaction tests for shared website stories                                                                                                                                                                                                              |
| **Storybook Playwright suite**    | Browser checks against Storybook-rendered components                                                                                                                                                                                                                    |

## Running tests with Docker (recommended)

To run the API, library and web tests, use Docker Compose, which sets up an isolated test
environment.
The `pipeline-tests` CI job runs the pipeline tests separately.

```bash
deploy/compose/generate-env.sh deploy/compose/.env.test   # once per checkout; the file is git-ignored
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests web-tests
```

This command:

1. Starts a fresh SQL Server instance
2. Publishes the database schema
3. Seeds test data
4. Runs `api-specs`, `unit-tests` and `web-tests`. `web-tests` holds the frontend's Storybook
   Vitest and Playwright suites and needs no database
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
cat deploy/compose/test-results/Biergarten.Api.Features.Tests.trx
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
folder per slice, covering their command/query handlers. The `Common/` folder in that project covers the shared MediatR pipeline behaviors.
`libs/tests/Biergarten.Storage.Tests` covers the storage library. Run these from the repo root:

```bash
dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj
dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj -- --filter-namespace "Biergarten.Api.Features.Tests.Users*"  # one slice
dotnet test --project libs/tests/Biergarten.Storage.Tests/Biergarten.Storage.Tests.csproj

# Or run all of them with one loop:
for proj in apps/api/tests/*.Tests/*.csproj libs/tests/*.Tests/*.csproj; do dotnet test --project "$proj"; done
```

**Requirements**:

- No database required (handlers are tested with their repository/service
  dependencies mocked via Moq)

### Frontend unit tests

```bash
cd apps/web
npm install
npm run test:unit
```

**Purpose**:

- Verifies server-side helpers, such as the error messages of the auth API requests
- Runs `app/**/*.test.ts` files in Vitest's Node environment

### Frontend Storybook tests

```bash
cd apps/web
npm install
npm run test:storybook
```

**Purpose**:

- Verifies shared stories such as form fields, submit buttons, navbar states,
  toasts, and the theme gallery
- Runs in browser mode via Vitest and Storybook integration

### Integration tests (Biergarten.Api.Specs)

```bash
# From the repo root
dotnet test --project apps/api/tests/Biergarten.Api.Specs/Biergarten.Api.Specs.csproj
```

**Requirements**:

- SQL Server instance running
- Database migrated and seeded
- Environment variables set: the DB connection, `ACCESS_TOKEN_SECRET`, `REFRESH_TOKEN_SECRET`
  and `CONFIRMATION_TOKEN_SECRET`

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

The Playwright and Vitest Storybook suites run headless by default. To watch the browser while
debugging a failure:

```bash
# Playwright Storybook suite
npx playwright test -c playwright.storybook.config.ts --headed
# or the interactive step-through runner
npx playwright test -c playwright.storybook.config.ts --ui

# Vitest/story play-function suite
npx vitest run --project storybook --browser.headless=false
# or Vitest's own UI (watch mode; first install @vitest/ui at the same version as vitest)
npx vitest --project storybook --browser.headless=false --ui
```

`apps/web/vite.config.ts` sets `headless: true` for the Vitest suite.
The Playwright suite uses the Playwright default, which is headless.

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
  account deletion (removes the account's likes and ratings; blocked while dependent
  posts, comments, or photos exist)
- User get-by-id/get-all queries
- Follow and unfollow, follow status, and the following list (handler tests,
  plus `UserFollow.feature` in Biergarten.Api.Specs, which also covers follow cleanup on
  account deletion)

**Biergarten.Api.Features.Tests/Beers**:

- Beer create/update/delete commands, get-by-id/get-all/per-brewery queries and the style list
- Beer rating, rating removal, comment, like and unlike handlers, with their validators
- `Beers.feature` and `BeerSocial.feature` in Biergarten.Api.Specs, which also cover the stored
  rating, comment and like rows, and the rating and like aggregates that each beer read returns
  to signed-in and anonymous callers

**Biergarten.Api.Features.Tests/Breweries**:

- Brewery create/update/delete commands and get-by-id/get-all/count/featured queries
- Brewery location queries: all locations, and locations within a given range of
  a coordinate
- `FeaturedBreweryBackgroundService`: the logged brewery post or cause, the
  midnight schedule, the startup retries, and the error log and retry after a
  failed run
- `FeatureBreweryCommand`, `RandomSelection` and `ManualSelection`
- `FeaturedBrewery.feature` in Biergarten.Api.Specs, which covers the featured brewery read
  through `GET /api/brewery/featured`

**Biergarten.Api.Features.Tests/Emails**:

- Registration and resend-confirmation email dispatch handlers
- `EmailDispatcher`: dispatching through the configured email provider
- `SmtpEmailProvider`: sending over SMTP
- `EmailTemplateProvider`: template rendering

**Biergarten.Api.Features.Tests/Locations**:

- Country, state/province, and city create commands and their handlers
- City get-by-id, get-all and lookup queries, and the country and state/province lookup queries (ISO code to ID), with their handlers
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
- [ ] Frontend route integration coverage beyond Storybook stories

## Coverage reports

Backend test projects collect line and branch coverage via
`Microsoft.Testing.Extensions.CodeCoverage`, the MTP-native coverage extension,
since these xUnit v3 projects run as standalone `Microsoft.Testing.Platform`
executables (see `global.json`); `coverlet.collector` only works under VSTest.

Each `dotnet test` invocation passes
`--coverage --coverage-output-format cobertura`, so every container and CI run writes a
Cobertura XML report alongside its `.trx` file:

- `test-results/<Project>.cobertura.xml` for `Biergarten.Api.Features.Tests` and
  `Biergarten.Storage.Tests`
- `test-results/api-specs/coverage.cobertura.xml` for `Biergarten.Api.Specs`

These are uploaded as part of the existing `test-results` CI artifact — no
separate workflow step was needed. Cobertura reports carry per-package and
per-class breakdown natively, so handlers, validators, repositories, and
pipeline behaviours can be assessed separately without extra tooling.

### Markdown coverage report

The `backend-tests` job converts every `*.cobertura.xml` under `test-results/`
into one Markdown report using an XSLT 3.0 stylesheet
(`.gitlab/ci/scripts/cobertura-to-markdown.xsl`, run by Saxon-HE through
`.gitlab/ci/scripts/cobertura-to-markdown.sh`). The report is kept as
`coverage.md` in the `backend-tests` job artifacts. GitLab also reads the
Cobertura files as a coverage report and shows line coverage in the merge
request diff. It contains a summary table per project, a
package breakdown, and the lowest-covered classes; rows below the threshold
(default 50% line coverage) are marked with "(low)".

To render a local report from downloaded artifacts:

```bash
.gitlab/ci/scripts/cobertura-to-markdown.sh path/to/test-results coverage.md
```

Set `COVERAGE_THRESHOLD` to change the flag threshold. Java 11 or later is
required; `cobertura-to-markdown.sh` downloads Saxon-HE from Maven Central and
verifies its checksum.

Whether to enforce a coverage threshold, as an absolute floor or as per-PR diff
coverage, is a separate decision.

## Testing frameworks and tools

### xUnit v3

- Primary unit testing framework (all four backend test projects run on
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
│   ├── BeerSocial.feature              # Beer ratings, comments, likes and the aggregates on beer reads
│   ├── Breweries.feature               # Brewery create/read/update/delete, count and rating scenarios
│   ├── FeaturedBrewery.feature         # Featured brewery read scenarios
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
│   ├── BeerSocialSteps.cs              # Step definitions for the Beer Social feature
│   ├── BrewerySteps.cs                 # Step definitions for the Breweries feature
│   ├── FeaturedBrewerySteps.cs         # Step definitions for the Featured Brewery feature
│   ├── ApiStepsBase.cs                 # Base class for the step definitions
│   └── ApiGeneralSteps.cs              # Shared/general step definitions
├── Persistence/
│   ├── FeaturedBreweryWriteBatchTests.cs   # Featured brewery write batches against the database
│   └── UserWriteBatchTests.cs              # User write batches against the database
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
As a new user
I want to register an account
So that I can log in and access authenticated routes

Scenario: Successful registration with valid details
    Given the API is running
    When I submit a registration request with values:
        | Username | FirstName | LastName | Email               | DateOfBirth | Password   |
        | newuser  | New       | User     | newuser@example.com | 1990-01-01  | Password1! |
    Then the response has HTTP status 201
    And the response JSON should have "message" equal "User registered successfully."
    And the response JSON should have an access token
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

`ContractBoundaryTests` uses reflection and fails when a public contract names a
domain entity. `ExceptionBoundaryTests` reads the source files of `apps/api/src`
and fails when the code creates an exception that is not a domain exception. See
[Domain rules](../domain-leakage/).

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
│   ├── UpdateLocationHandlerTests.cs
│   ├── UploadCoverPhotoHandlerTests.cs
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
└── TestSupport/                        # shared test fixtures/helpers (UserManagerMockFactory.cs)
```

`Beers/`, `Breweries/`, `Locations/` and `PhotoUpload/` in `Biergarten.Api.Features.Tests` follow the same
shape: a `Commands/`/`Queries/`
(`PhotoUpload/` has only `Commands/`) folder with one test file per handler, plus a `*ValidatorTests.cs` file beside
each handler whose command or query has a FluentValidation validator
(`Breweries/` has one of these in `Queries/` as well, for the
nearby-search query). `Emails/` differs: its handlers respond to
MediatR notifications, so those test files live under `Notifications/`, with the
dispatcher and SMTP provider tests in `Services/` and the template provider
tests in `Templates/`. `Locations/` and `Beers/` also have a `Controllers/`
folder for the controller tests, and `Beers/` also has `Dtos/`.
`Breweries/` also has `BackgroundServices/`, `Repository/` and `Selection/`.
The project root also has `Architecture/` (slice boundary tests) and `Common/` (shared behavior tests).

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
Scenario: Successful login with valid credentials
    Given the API is running
    And I have an existing account
    When I submit a login request with a username and password
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Logged in successfully."
    And the response JSON should have an access token
```

## Continuous integration

GitLab CI/CD (`.gitlab-ci.yml`, with the jobs in `.gitlab/ci/`) runs the test
jobs on every push to `development` and in every merge request. The backend and frontend jobs use
the same test Docker Compose configuration as local runs, so their tests
execute in the same containerized environment in CI as on a developer machine.
`pipeline-tests` starts its own SQL Server with `docker run`.

In a merge request, each test job has `rules:changes`, which compares the
branch with the target branch. A job runs only when its paths change. On
`development`, every test job runs. A push to `production` runs no tests, because the
same commit already passed on `development`. See
[Branch strategy](../branching/#pipelines) for all pipeline events.

- `backend-tests` builds and runs `api-specs` and `unit-tests` (and, as their
  compose dependencies, `schema-application`/`schema-application-staging`/
  `schema-pipeline`/`pipeline`/
  `pipeline-transform-load`), triggered by changes under
  `apps/api/**`, `apps/pipeline/**`, `apps/database/**`, `libs/**` or the root
  .NET build files.
- `frontend-tests` builds and runs `web-tests`, triggered by changes under
  `apps/web/**`.
- `pipeline-tests` runs the pipeline tests against a SQL Server container that
  the job starts, triggered by changes under `apps/pipeline/**`, the pipeline
  database projects, or the shared libraries that the pipeline uses.

Changes to shared inputs (the compose files, `generate-env.sh`, `.gitlab-ci.yml`
or `.gitlab/ci/tests.yml`) start all the test jobs. A change to a job's script in
`.gitlab/ci/scripts/` starts that job. The YAML files hold no inline shell: each
job step calls one script in `.gitlab/ci/scripts/`. A failed job fails the
pipeline, so no separate gate job is needed. **Pipelines must succeed** is on, so a failed
pipeline blocks the merge.

The two compose jobs and `pipeline-tests` share `resource_group: compose-test-env`.
The compose stack uses fixed container names.
`backend-tests` and `pipeline-tests` each start a SQL Server.
Two SQL Servers that start at the same time can use up the runner host's resources.
GitLab runs these jobs one at a time.

After each test job and each `publish` job, `.gitlab/ci/scripts/runner-docker-prune.sh` removes
the Docker data that the builds leave on the runner host:

- Dangling images, which each new build of a test image makes from the earlier build.
- Build cache that no build used in the last 72 hours. The `publish` jobs also prune the cache of
  the `biergarten-builder` buildx builder.

The runner host also runs production, so the script never prunes volumes or tagged images.
`pipeline-tests` removes its SQL Server container with `docker rm -v`, which also removes the
anonymous volumes of that container.

Each compose job builds only the services it needs and waits on just the
containers it started, for example:

```bash
# backend-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml build --with-dependencies api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

Each job inspects the exit code of the test containers it started (for example
`test-env-api-specs` and `test-env-unit-tests` for `backend-tests`) after `wait`
returns and fails if any of them is non-zero. `deploy/compose/test-results/` is
kept as a job artifact regardless of outcome.

`up -d` + `wait` keeps container teardown independent of any single container's
exit. In `backend-tests`, the one-shot `schema-application`/
`schema-application-staging`/`schema-pipeline`/
`pipeline`/`pipeline-transform-load` containers exit 0
partway through the run; because `wait` blocks on both test containers, their
early exit doesn't end the run prematurely.

Exit codes:

- `0` - All tests passed
- Non-zero - Test failures occurred

The frontend's unit, Storybook Vitest and Playwright suites run inside the
`web-tests` container (see [Docker Guide](../../web/docker/)), built and
run by the `frontend-tests` CI job rather than a separate test runner step. To
run them locally without Docker:

```bash
cd apps/web
npm ci
npm run test:unit
npm run test:storybook
npm run test:storybook:playwright
```

### Reproducing a CI run locally

The compose jobs run the commands above on the runner host, so the commands in
[Running tests with Docker](#running-tests-with-docker-recommended) reproduce a
CI run on your own machine.

**Stale local state**: `docker-compose.test.yaml` uses fixed container names and
named volumes (`sqlserverdata-test`, `seaweedfsdata-test`) scoped to the `biergarten-test`
compose project. If a previous local run didn't get torn down, its SQL Server volume can persist with an old
`sa` password baked in, while a newly generated `.env.test` has a new password,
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
