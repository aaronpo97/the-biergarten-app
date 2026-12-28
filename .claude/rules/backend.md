---
paths:
    - 'apps/api/**'
    - 'apps/pipeline/**'
    - 'libs/**'
---

# Backend (`apps/api/`, `libs/`)

_Read more: [Architecture — Backend](docs/web/architecture.md#backend-architecture) ·
[Vertical-slice diagrams](docs/web/diagrams/vertical-slice.md) ·
[JWT token validation](docs/web/token-validation.md) ·
[Getting started — Backend](docs/web/getting-started.md#backend)_

## Commands

```bash
dotnet test --project apps/api/tests/Biergarten.Api.Features.Tests/Biergarten.Api.Features.Tests.csproj -- --filter-namespace "Biergarten.Api.Features.Tests.Breweries*"  # one slice
for proj in apps/api/tests/*.Tests/*.csproj libs/tests/*.Tests/*.csproj; do dotnet test --project "$proj"; done  # all units
dotnet test --project apps/api/tests/Biergarten.Api.Specs/Biergarten.Api.Specs.csproj  # integration; needs live seeded SQL + env
dotnet tool restore && dotnet csharpier format --config-path .csharpierrc.json .
```

- The solution is `Biergarten.slnx` (XML `.slnx`, not `.sln`).
- `Directory.Build.props` sets `net10.0`, Nullable and ImplicitUsings for every `.csproj`. It
  also marks projects named `*.Tests` and `Biergarten.Api.Specs` as test projects and adds their shared test
  packages (xUnit v3, AwesomeAssertions, Moq for `*.Tests`). A csproj lists only what is specific
  to it.
- NuGet versions are centrally managed in `Directory.Packages.props`: add a `<PackageVersion>`
  there and reference it with a bare `<PackageReference Include="..." />`. Transitive pinning is
  deliberately off.
- `global.json` pins `dotnet test` to `Microsoft.Testing.Platform`, required for xUnit v3 on
  .NET 10. Use `--report-trx` / `--report-trx-filename` and
  `--coverage --coverage-output-format cobertura`; VSTest-style flags and `coverlet.collector` do
  not work here.
- C# style is csharpier, 4-space indent, 100 columns (`.csharpierrc.json`).

## Architecture

Vertical-slice: one `Biergarten.Api.Features` project (`apps/api/src/Biergarten.Api.Features/`) holds one folder per
capability (`Beers/`, `Breweries/`, `Emails/`, `Locations/`, `PhotoUpload/`, `Users/`). Each folder owns
its MediatR commands/queries/handlers, FluentValidation validators, Dapper repository, and DTOs
end to end. Namespaces follow the folders (`Biergarten.Api.Features.Breweries...`).

- `Biergarten.Api` is a thin host only. Controllers and business logic belong in a slice.
- No slice uses another slice's types, with exactly two exceptions: `Biergarten.Api.Features.Users` →
  `Biergarten.Api.Features.PhotoUpload` (avatar uploads) and `Biergarten.Api.Features.Emails` → `Biergarten.Api.Features.Users` (notification
  handlers). All slices share one project, so `apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs`
  enforces this with NetArchTest. A new exception goes in its `AllowedDependencies` list. `Biergarten.Api.Features.Emails` and `Biergarten.Api.Features.PhotoUpload` have no `Controllers/`; other slices
  reach them via MediatR/DI.
- One folder per operation under `Commands/<Op>/` or `Queries/<Op>/`: the record, its
  `IRequestHandler`, and (for commands) a validator. Controllers bind a request body straight
  to its Command, except authenticated routes that need the caller's id injected from the JWT.
  Query-string and route values bind to explicit action parameters, and the action builds the
  Query record.
- Queries return a dedicated `Dto`, never a domain entity.
- Repositories are raw Dapper/ADO.NET SQL, one per slice, on `DapperRepository`. Optimistic
  concurrency goes through `UPDATE ... WHERE ... AND RowVersion = @RowVersion`.
- Every write is one SQL batch and follows `docs/web/database.md`, section "Writes".
  A create inserts first and translates error 547; it takes no lock.
  A write that checks for an existing row before it inserts reads it `WITH (UPDLOCK, HOLDLOCK)`
  and locks a cascade parent first; D6 in `docs/web/write-design.md` gives the parent lock mode.
- Repositories throw `Biergarten.Api.Domain.Exceptions` types directly and `Biergarten.Api/GlobalException.cs` maps type
  to status (`ConflictException` 409, `NotFoundException` 404, `SqlException` 503, and so on). A
  plain `ArgumentException` is unmapped and surfaces as 500.
- `Biergarten.Api.Features/Common/` holds `ResponseBody`, the claims helpers and the MediatR pipeline behaviors,
  including
  `UnhandledExceptionLoggingBehavior`, which redacts properties named `password`/`token`.

## Domain rules

_Read more: [Domain rules and current leaks](docs/web/domain-leakage.md)_

| Rule | Statement                                                                               |
| ---- | --------------------------------------------------------------------------------------- |
| DR1  | The domain does not depend on feature code, data-access code or ASP.NET Core.           |
| DR2  | No public contract names a `Biergarten.Api.Domain.Entities` type, also in nested types. |
| DR3  | A query returns a dedicated DTO, never a domain entity.                                 |
| DR4  | Each slice maps between entities and DTOs in its mapper or its handler.                 |
| DR5  | Backend code reports a failure with a `Biergarten.Api.Domain.Exceptions` type.          |

- Public contracts are controller signatures, `[FromBody]` requests, commands, queries, DTOs and
  their nested types.
- `SliceBoundaryTests` enforces DR1. Architecture tests for DR2 to DR5 are planned.
- Known DR2 leak: the domain record `CoordinateData` is in `BreweryLocationDto`,
  `CreateBreweryLocation` and `UpdateBreweryLocation`. Do not add a new leak.
- If you change one of these contracts, ask the user whether to replace `CoordinateData` with a
  contract record.

## Testing

_Read more: [Testing — Test structure](docs/web/testing.md#test-structure)_

- One unit test project, `Biergarten.Api.Features.Tests`, with one folder per slice that mirrors the slice's
  `Commands/`/`Queries/`
  folders with one file per handler plus a `*ValidatorTests.cs` beside any handler whose
  command/query has a validator. Mock with Moq; no database. `Biergarten.Api.Features.Tests/Emails/` puts its
  notification handlers under `Notifications/`.
- `Biergarten.Api.Specs` holds Reqnroll (Gherkin) integration tests against a live seeded database, with email
  and file storage mocked via `TestApiFactory`.
- Assertions use AwesomeAssertions (a FluentAssertions fork).
