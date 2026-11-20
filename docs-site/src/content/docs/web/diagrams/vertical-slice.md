---
title: "The Biergarten App — Vertical Slice Architecture"
description: "Host-wiring and project-reference diagrams for the backend's vertical feature slices."
---

Two diagrams, split by concern: which host wires up which slice at startup, and
which projects each slice actually compiles against. Mixing DI wiring and
compile-time references in one graph is what made the old diagram unreadable.

## Host wiring

`API.Core` decides for itself which `Features.*` assemblies to register —
there's no shared bootstrap. `Database.Pipeline.TransformLoad` isn't a second
MediatR host: it takes one direct project reference, to
`Features.PhotoUpload`, to re-upload avatars when restoring from a backup,
and otherwise just runs a stored procedure over a plain SQL connection. The
`Database.Schema.*` projects don't wire up any slice either; they publish
their schemas directly.

```mermaid file=./vertical-slice/host-wiring.mmd

```

## Project reference dependencies

Solid arrows are compile-time project references — every slice-to-slice
dependency is one now that the email MediatR contract has moved off
`Shared.Application`: `Features.Users` on `Features.PhotoUpload` for avatar
uploads, and `Features.Emails` on `Features.Users` for the registration and
resend-confirmation notifications. Every DB-backed slice depends on the same
three foundation projects (`Shared.Contracts`, `Domain.Entities`,
`Database.Connection`) — drawn as one box instead of fifteen separate arrows;
see the notes for what else each of those foundation projects pulls in.

```mermaid file=./vertical-slice/project-references.mmd

```

## Notes

- **API.Core**: Program.cs wiring only
  - MediatR + `AddApplicationPart` per HTTP-exposed `Features.*` assembly
  - OpenAPI document, Swagger UI (non-Production only), health checks, JWT auth middleware, global exception filter
  - `Features.Users`, `Features.Breweries` and `Features.Locations` get
    `AddApplicationPart` (controllers)
  - `Features.PhotoUpload` and `Features.Emails` scanned for MediatR handlers
    only
  - `Features.Beers` not referenced by `API.Core` at all (scaffolded, no code
    yet)

- **Feature slices**: each owns its own controller (where present),
  commands/queries + handlers, validators, and Dapper repository
  - `Features.Users` covers auth (`Commands/Authentication`), account management
    (`Commands/Account`), and profile/avatar (`Commands/Profile`)
  - `Features.Emails` and `Features.PhotoUpload` have no controller — invoked
    only via MediatR commands sent from other slices
  - `Features.Locations` exposes `CityController`, which `API.Core` references
    and registers; `Geolocation.*` rows are also written directly by
    `Load.LoadGeography` (plain SQL, no MediatR, no `ILocationRepository` call)
  - `Features.Beers` is scaffolded (project + references only, no source files
    yet)

- **The exceptions to slice isolation**:
  - `Features.Users` takes a direct project reference to `Features.PhotoUpload`
    - sends its `UploadPhotoCommand` via MediatR from `UploadAvatarHandler`
    - the command type lives in the target slice itself
  - `Features.Emails` takes a direct project reference to `Features.Users`
    - handles `UserRegisteredNotification` (published from
      `RegisterUserHandler`) and `ConfirmationEmailResendRequestedNotification`
      (published from `ResendConfirmationEmailHandler`)
    - both notification types live in `Features.Users`
      (`Features.Users.Notifications`)

- **Shared.Application**:
  - `ValidationBehavior`, `PerformanceLoggingBehavior` (MediatR pipeline; the
    latter logs a warning for requests slower than
    `PerformanceLogging:SlowRequestThresholdMs`)
  - Every slice (including `Features.Emails`) references it for the pipeline
    behavior alone

- **Domain.Entities**:
  - `UserAccount`, `UserCredential`, `UserVerification`, `UserProfile`,
    `UserAvatar`
  - `BreweryPost`, `BreweryPostLocation`
  - `City`, `StateProvince`, `Country`
  - `BeerPost`, `BeerStyle`, `Photo` (schema tables exist for
    `BeerPost`/`BeerStyle`; no repository yet since `Features.Beers` has no
    code)

- **Database.Connection**: the shared connection-factory project
  - each slice's own repository issues inline SQL via Dapper against it
  - Replaces the old `Infrastructure.Sql` project

- **Database.Schema.\***: three SQL Database Projects
  - `Database.Schema.Application`: the app's own schema — `schema.dbml` +
    declarative `.sql` files, one per schema object, built into a `.dacpac`
    and published with `sqlpackage`
  - `Database.Schema.Generation`: the pipeline's own `Generated`/`Reference`/
    `Metadata` schema, in a separate database
  - `Database.Schema.ApplicationStaging`: the `Load` schema — cross-database
    synonyms into the pipeline database, plus the stored procedures that load
    its rows into `Database.Schema.Application`'s tables
  - distinct from `Database.Pipeline.TransformLoad`, which runs those load
    procedures; neither calls into any slice's DI extensions or MediatR

- **Database.Pipeline.TransformLoad**:
  - connects directly to the app database and runs `EXEC Load.LoadAll` — no
    MediatR, no `Features.*` repository, no DI registration for any slice
  - the one exception is avatar re-upload during a backup restore, which
    directly `new`s `Features.PhotoUpload.Services.S3FileStorageProvider`
    (a project reference, not DI)

- **Omitted from the diagram**:
  - `Domain.Exceptions` (referenced by nearly every project directly, including
    all of `Shared.Contracts` and each feature slice)
  - `Configuration` (the shared options-binding project referenced by
    `Database.Connection`, `Features.PhotoUpload`, and `Features.Emails`
    directly)
  - both are plumbing-level dependencies of nearly everything above, and drawing
    them would just add a second copy of the same fan-in
