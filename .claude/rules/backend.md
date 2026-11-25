---
paths:
  - "apps/api/**"
  - "apps/pipeline/**"
  - "libs/**"
---

# Backend (`apps/api/`, `libs/`)

_Read more: [Architecture — Backend](apps/docs/src/content/docs/web/architecture.md#backend-architecture) ·
[Vertical-slice diagrams](apps/docs/src/content/docs/web/diagrams/vertical-slice.md) ·
[JWT token validation](apps/docs/src/content/docs/web/token-validation.md) ·
[Getting started — Backend](apps/docs/src/content/docs/web/getting-started.md#backend)_

## Commands

```bash
dotnet test --project apps/api/tests/Features.Tests/Features.Tests.csproj -- --filter-namespace "Features.Tests.Breweries*"  # one slice
for proj in apps/api/tests/*.Tests libs/tests/*.Tests; do dotnet test --project "$proj"; done  # all units
dotnet test --project apps/api/tests/API.Specs/API.Specs.csproj  # integration; needs live seeded SQL + env
dotnet tool restore && dotnet csharpier format --config-path .csharpierrc.json .
```

- The solution is `Biergarten.slnx` (XML `.slnx`, not `.sln`).
- `Directory.Build.props` sets `net10.0`, Nullable and ImplicitUsings for every `.csproj`. It
  also marks projects named `*.Tests` and `API.Specs` as test projects and adds their shared test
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

Vertical-slice: one `Features` project (`apps/api/src/Features/`) holds one folder per
capability (`Breweries/`, `Emails/`, `Locations/`, `PhotoUpload/`, `Users/`). Each folder owns
its MediatR commands/queries/handlers, FluentValidation validators, Dapper repository, and DTOs
end to end. Namespaces follow the folders (`Features.Breweries...`).

- `API.Core` is a thin host only. Controllers and business logic belong in a slice.
- No slice uses another slice's types, with exactly two exceptions: `Features.Users` →
  `Features.PhotoUpload` (avatar uploads) and `Features.Emails` → `Features.Users` (notification
  handlers). All slices share one project, so the compiler does not enforce this; keep it in
  review. `Features.Emails` and `Features.PhotoUpload` have no `Controllers/`; other slices
  reach them via MediatR/DI.
- One folder per operation under `Commands/<Op>/` or `Queries/<Op>/`: the record, its
  `IRequestHandler`, and (for commands) a validator. Controllers bind straight to the
  Command/Query, except authenticated routes that need the caller's id injected from the JWT.
- Queries return a dedicated `Dto`, never a domain entity. `UserController.GetAuthenticated` is the
  sole exception.
- Repositories are raw Dapper/ADO.NET SQL, one per slice, on `DapperRepository`. Optimistic
  concurrency goes through `UPDATE ... WHERE ... AND RowVersion = @RowVersion`.
- Repositories throw `Biergarten.Api.Domain.Exceptions` types directly and `API.Core/GlobalException.cs` maps type
  to status (`ConflictException` 409, `NotFoundException` 404, `SqlException` 503, and so on). A
  plain `ArgumentException` is unmapped and surfaces as 500.
- `Features/Common/` holds `ResponseBody`, the claims helpers and the MediatR pipeline behaviors,
  including
  `UnhandledExceptionLoggingBehavior`, which redacts properties named `password`/`token`.
- There is no beers slice yet. `BeerPost` and `BeerStyle` exist only as entities and tables.

## Testing

_Read more: [Testing — Test structure](apps/docs/src/content/docs/web/testing.md#test-structure)_

- One unit test project, `Features.Tests`, with one folder per slice that mirrors the slice's
  `Commands/`/`Queries/`
  folders with one file per handler plus a `*ValidatorTests.cs` beside any handler whose
  command/query has a validator. Mock with Moq; no database. `Features.Tests/Emails/` puts its
  notification handlers under `Notifications/`.
- `API.Specs` holds Reqnroll (Gherkin) integration tests against a live seeded database, with email
  and file storage mocked via `TestApiFactory`.
- Assertions use AwesomeAssertions (a FluentAssertions fork).
