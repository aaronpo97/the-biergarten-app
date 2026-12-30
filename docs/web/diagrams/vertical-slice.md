---
title: 'The Biergarten App — Vertical Slice Architecture'
description: "Host-wiring and slice-dependency diagrams for the backend's vertical feature slices."
---

Two diagrams, split by concern: which host wires up which slice at startup, and
which slices and shared projects each slice actually uses. Mixing DI wiring and
compile-time references in one graph is what made the old diagram unreadable.

## Host wiring

`Biergarten.Api` registers the one `Biergarten.Api.Features` assembly for controllers, validators
and MediatR handlers — there's no shared bootstrap. `Biergarten.Pipeline.TransformLoad`
isn't a second MediatR host: it uses `Biergarten.Storage` directly to re-upload
avatars when restoring from a backup, and otherwise runs the `Load.*`
stored procedures over a plain SQL connection. The
`Biergarten.Database.*` projects don't wire up any slice either; they publish
their schemas directly.

```mermaid file=./vertical-slice/host-wiring.mmd

```

## Slice dependencies

All slices are folders in one `Biergarten.Api.Features` project, so a slice-to-slice
dependency is a type that one slice uses from another, not a project
reference. Thick arrows show the two that exist: `Biergarten.Api.Features.Users` on `Biergarten.Api.Features.PhotoUpload` for avatar
and cover photo uploads, and `Biergarten.Api.Features.Emails` on `Biergarten.Api.Features.Users` for the registration and
resend-confirmation notifications. `SliceBoundaryTests` (NetArchTest, in
`Biergarten.Api.Features.Tests/Architecture/`) fails the build when a slice uses
any other slice, or when `Common` or the domain depend on a slice; the two
exceptions are listed in the test. Every DB-backed slice uses the
`Common/` folder of the `Biergarten.Api.Features` project and the shared
`Biergarten.Data` library. All of them except `Locations` also use the
`Biergarten.Api.Domain` project. The diagram draws these three as one foundation
group. See the notes for the contents of each.

```mermaid file=./vertical-slice/project-references.mmd

```

## Notes

- **Biergarten.Api**: Program.cs wiring only
  - MediatR, FluentValidation and `AddApplicationPart` for the one `Biergarten.Api.Features` assembly
  - OpenAPI document, Swagger UI (non-Production only), health checks, JWT auth middleware, global exception filter
  - Controllers live in `Users/`, `Beers/`, `Breweries/` and `Locations/`;
    `PhotoUpload/` and `Emails/` have MediatR handlers only

- **Feature slices** (folders in the `Biergarten.Api.Features` project): each owns the parts that it needs: controller,
  commands/queries + handlers, validators and Dapper repository
  - `Biergarten.Api.Features.Users` covers auth (`Commands/Authentication`), account management
    (`Commands/Account`), profile/avatar (`Commands/Profile`) and follows (`Commands/Follows`)
  - `Biergarten.Api.Features.PhotoUpload` has no controller — invoked
    only via MediatR commands sent from other slices
  - `Biergarten.Api.Features.Emails` has no controller — it handles MediatR
    notifications that the Users slice publishes
  - `Biergarten.Api.Features.Breweries` also has `BreweryTypeController` (`/api/brewery-type`), which
    lists the brewery types, and `FeaturedBreweryBackgroundService`, a hosted
    service that sends `FeatureBreweryCommand` at startup and at each UTC midnight; the handler calls
    `IFeaturedBrewerySelectionStrategy` (the keyed strategy that `FEATURED_BREWERY_SELECTION_STRATEGY` names)
    and returns the featured post, or the cause if it features no post; a failed startup run is retried up to
    `FEATURED_BREWERY_STARTUP_MAX_RETRIES` times
  - `Biergarten.Api.Features.Locations` exposes `CityController`, which `Biergarten.Api` references
    and registers; `Geolocation.*` rows are also written directly by
    `Load.LoadGeography` (plain SQL, no MediatR, no `ILocationRepository` call)
  - `Biergarten.Api.Features.Beers` exposes `BeerController` (`/api/beer`): create, update and delete a
    beer post (only its poster can change or delete it), read one by ID, and list beer posts newest first, for
    all breweries or for one brewery (`/api/brewery/{breweryId}/beers`). It also rates, comments on and
    likes beer posts.
    `BeerStyleController` (`/api/beer-style`) lists beer styles by name. It reads
    `Brewery.BreweryPost` with its own SQL and uses no type from `Biergarten.Api.Features.Breweries`

- **The exceptions to slice isolation**:
  - `Biergarten.Api.Features.Users` uses types from `Biergarten.Api.Features.PhotoUpload`
    - sends its `UploadPhotoCommand` via MediatR from `UploadAvatarHandler` and the cover photo handler
    - the command type lives in the target slice itself
  - `Biergarten.Api.Features.Emails` uses types from `Biergarten.Api.Features.Users`
    - handles `UserRegisteredNotification` (published from
      `RegisterUserHandler`) and `ConfirmationEmailResendRequestedNotification`
      (published from `ResendConfirmationEmailHandler`)
    - both notification types live in `Biergarten.Api.Features.Users`
      (`Biergarten.Api.Features.Users.Notifications`)

- **`Biergarten.Api.Features/Common/`** (namespace `Biergarten.Api.Features.Common`):
  - `ValidationBehavior`, `PerformanceLoggingBehavior` (MediatR pipeline; the
    latter logs a warning for requests slower than
    `PerformanceLogging:SlowRequestThresholdMs`)
  - `UnhandledExceptionLoggingBehavior` (logs and rethrows, with `password` and `token` values redacted)
  - `SqlWriteErrors`, which maps the `THROW` numbers of a write batch to domain exceptions
  - `ResponseBody`, the response envelope that most controllers return
    (`UserController` returns DTOs directly, and the rating, like and follow
    endpoints return `204 No Content`)
  - `ClaimsPrincipalExtensions`, which reads the caller's user ID from the JWT

- **Biergarten.Api.Domain** (`apps/api/src`, used only by the API):
  - `Entities/`:
    - `UserAccount`, `UserCredential`, `UserVerification`, `UserProfile`,
      `UserAvatar`, `UserCoverPhoto`, `RefreshToken`
    - `BreweryPost`, `BreweryPostLocation`, `BreweryPostRating`
    - `FeaturedBrewery`, `FeaturedBrewerySelectionStrategy`
    - `City`, `StateProvince`, `Country`
    - `BeerPost`, `BeerStyle`, `Photo` (the `Biergarten.Api.Features.Beers`
      repositories read and write `BeerPost`, and read `BeerStyle`)
  - `Exceptions/`: `ConflictException`, `NotFoundException` and the other types
    that `GlobalExceptionFilter` maps to HTTP status codes

- **Biergarten.Data** (`libs/src`, shared with the pipeline): the connection-factory project
  - each slice's own repository issues inline SQL via Dapper against it
  - Replaces the old `Infrastructure.Sql` project

- **Biergarten.Database.\***: three SQL Database Projects
  - `Biergarten.Database.Application`: the app's own schema — `schema.dbml` +
    declarative `.sql` files, one per schema object, built into a `.dacpac`
    and published with `sqlpackage`
  - `Biergarten.Database.Pipeline`: the pipeline's own `Generated`/`Reference`/
    `Metadata` schema, in a separate database
  - `Biergarten.Database.ApplicationStaging`: the `Load` schema — cross-database
    synonyms into the pipeline database, plus the stored procedures that load
    its rows into `Biergarten.Database.Application`'s tables
  - distinct from `Biergarten.Pipeline.TransformLoad`, which runs those load
    procedures; neither calls into any slice's DI extensions or MediatR

- **Biergarten.Pipeline.TransformLoad**:
  - connects directly to the app database and runs the `Load.*` stored procedures — no
    MediatR, no `Features.*` repository, no DI registration for any slice
  - the one exception is avatar re-upload during a backup restore, which
    directly `new`s `Biergarten.Storage.S3FileStorageProvider`
    (a project reference to the shared storage library, not to a slice)

- **Omitted from the diagram**:
  - `Biergarten.Configuration` (the shared configuration-key library that
    `Biergarten.Data`, `Biergarten.Storage`, the `Biergarten.Api` host, the `Biergarten.Api.Features` project and the test projects use)
  - it is a plumbing-level dependency of nearly everything above, and drawing
    it would just add a second copy of the same fan-in
