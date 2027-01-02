---
title: 'Architecture'
description: 'System architecture of The Biergarten App: backend vertical slices, frontend,
  security, database, and deployment.'
---

This document describes the architecture of The Biergarten App.

## High-level overview

The Biergarten App is a monorepo split between the backend and the website:

- **Backend**: .NET 10 Web API with SQL Server, organized as vertical feature
  slices with MediatR
- **Frontend**: React 19 + React Router 8 website in `apps/web`
- **Architecture Style**: Vertical-slice backend plus server-rendered React
  frontend

## Diagrams

For visual representations, see:

- [Vertical Slice](../../web/diagrams/vertical-slice/) - host wiring and project
  reference diagrams
- [Deployment](../../web/diagrams/deployment/) - Docker deployment diagram
- [Database Schema](../../web/diagrams/database-schema/) - database
  relationships

Authentication workflow diagrams, one per flow, under `diagrams/auth/`:

- [Registration](../../web/diagrams/auth/registration/)
- [Login](../../web/diagrams/auth/login/)
- [Refresh Token](../../web/diagrams/auth/refresh-token/)
- [Confirm User](../../web/diagrams/auth/confirm-user/)
- [Resend Confirmation](../../web/diagrams/auth/resend-confirmation/)
- [Update Username](../../web/diagrams/auth/update-username/)
- [Update Email](../../web/diagrams/auth/update-email/)
- [Update Password](../../web/diagrams/auth/update-password/)
- [Update Profile](../../web/diagrams/auth/update-profile/)
- [Delete Account](../../web/diagrams/auth/delete-account/)
- [Error Handling](../../web/diagrams/auth/error-handling/) - shared
  `GlobalExceptionFilter` mapping used by all flows above

## Backend architecture

### Vertical-slice architecture pattern

The backend organizes business capabilities as feature slices instead of
technical layers.

Each feature (`Users`, `Beers`, `Breweries`, `Emails`, `Locations`, `PhotoUpload`) is a folder and namespace in the `Biergarten.Api.Features` project.
Each feature folder owns the handlers, validators and repository that it needs, end to end.

`Biergarten.Api.Features.Emails` and `Biergarten.Api.Features.PhotoUpload` have no `Controllers/` folder; both
are invoked internally by other slices via MediatR/DI, never over HTTP.
`Biergarten.Api.Features.Locations` exposes `CityController`, which `Biergarten.Api` references and
registers alongside the other slices' controllers:

```mermaid
flowchart TB
    subgraph HOST["Biergarten.Api (thin host)"]
        direction LR
        H1["Program.cs wiring:<br/>MediatR + AddApplicationPart<br/>for the Features assembly"]
        H2["OpenAPI + Swagger UI<br/>(UI non-Production only)"]
        H3["JWT auth middleware"]
        H4["GlobalExceptionFilter"]
    end

    subgraph SLICES["Feature Slices"]
        direction LR
        S1["Biergarten.Api.Features.Users<br/>Controllers, Commands/Queries,<br/>Handlers, Repository"]
        S2["Biergarten.Api.Features.Breweries<br/>Controller, Commands/Queries,<br/>Handlers, Repository"]
        S3["Biergarten.Api.Features.Emails<br/>(internal only)<br/>Notifications,<br/>EmailDispatcher"]
        S4["Biergarten.Api.Features.Locations<br/>CityController, Commands,<br/>Queries, Repository"]
        S5["Biergarten.Api.Features.PhotoUpload<br/>(internal only)<br/>Commands, Handlers,<br/>Repository"]
        S6["Biergarten.Api.Features.Beers<br/>Controller, Commands/Queries,<br/>Handlers, Repository"]
    end

    subgraph SHARED["Biergarten.Api.Features/Common (cross-slice code)"]
        direction LR
        SH1["ResponseBody envelope,<br/>claims helpers"]
        SH2["Validation, Performance,<br/>UnhandledException<br/>behaviors"]
    end

    subgraph DOMAIN["Domain Layer"]
        direction LR
        D1["Biergarten.Api.Domain<br/>Entities/"]
        D2["Biergarten.Api.Domain<br/>Exceptions/"]
    end

    subgraph INFRA["Infrastructure Layer"]
        direction LR
        I1["Biergarten.Data"]
        I2["Biergarten.Storage"]
        I3["Biergarten.Security"]
        I4["Biergarten.Configuration"]
        I5["Biergarten.Api.EmailTemplates"]
    end

    DB[("Database (SQL Server)")]

    HOST -- "discovers controllers via<br/>AddApplicationPart" --> SLICES
    S3 == "uses Users types<br/>(handles UserRegisteredNotification & ConfirmationEmailResendRequestedNotification)" ==> S1
    S1 -- "uses PhotoUpload types<br/>(avatar upload)" --> S5

    SLICES --> SHARED
    SLICES --> DOMAIN
    SLICES --> INFRA

    INFRA --> DB

    style S3 stroke-dasharray: 4 3
    style S4 stroke-dasharray: 4 3
    style S5 stroke-dasharray: 4 3
```

### Layer responsibilities

#### API layer (`Biergarten.Api`)

**Purpose**: Thin ASP.NET Core host that wires up the feature slices (see Rules
below for what it deliberately excludes)

**Components**:

| Component                                                                  | Description                                                                                                                                                                                    |
| -------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Program.cs`                                                               | Thin composition root: builds the host and calls the `ServiceCollectionExtensions` methods below.                                                                                              |
| `ServiceCollectionExtensions.cs`                                           | Registers MediatR (scanning the `Biergarten.Api` and `Biergarten.Api.Features` assemblies), FluentValidation, and uses `AddApplicationPart` so each slice's controllers are discovered by MVC. |
| `GlobalException.cs`                                                       | Global exception filter (host-level cross-cutting concern).                                                                                                                                    |
| `Authentication/JwtAuthenticationHandler.cs`                               | JWT auth scheme middleware.                                                                                                                                                                    |
| OpenAPI document, Swagger UI (non-Production only), health check endpoints | Host-level documentation and health endpoints.                                                                                                                                                 |

**Dependencies**:

- The `Biergarten.Api.Features` project (for controller, validator and MediatR discovery)
- `Biergarten.Api.Domain`, `Biergarten.Data` and `Biergarten.Configuration`

**Rules**:

- No controllers, no business logic, no feature-specific contracts
- Exists purely to host and wire up the feature slices

#### Feature slices (`Biergarten.Api.Features.Users`, `Biergarten.Api.Features.Beers`, `Biergarten.Api.Features.Breweries`, `Biergarten.Api.Features.Emails`, `Biergarten.Api.Features.Locations`, `Biergarten.Api.Features.PhotoUpload`)

**Purpose**: Each slice is the complete vertical for one business capability

**Components** (per slice):

| Component                                          | Description                                                                                                                                                    |
| -------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Controllers/`                                     | HTTP endpoints; a body binds to a Command, or to a Request record when the action adds the caller ID or a route value; reads build Query types from parameters |
| `Commands/<Operation>/` and `Queries/<Operation>/` | One folder per operation, each with the Command/Query record, its `IRequestHandler`, and a FluentValidation validator where the operation needs one            |
| `Repository/`                                      | The slice's own Dapper repository implementation                                                                                                               |
| `BackgroundServices/` (Breweries)                  | Hosted services; `FeaturedBreweryBackgroundService` sends `FeatureBreweryCommand` at startup and each UTC midnight                                             |
| `Selection/` (Breweries)                           | The featured-brewery selection strategies, registered by key                                                                                                   |
| `Dtos/`                                            | Response shapes returned by query handlers (never the raw domain entity)                                                                                       |
| `DependencyInjection/`                             | An `AddFeaturesX()` extension method registering the slice's repository/services                                                                               |

##### Note

`Biergarten.Api.Features.Emails` has no `Controllers/` folder. It handles MediatR notifications
(`INotificationHandler`) that the Users slice publishes, never over HTTP.

`Biergarten.Api.Features.PhotoUpload` also has no `Controllers/` folder; its
`UploadPhotoCommand` is sent by other features' handlers (for example, a future
brewery photo upload command) rather than bound to an HTTP route directly.
Its storage client, `S3FileStorageProvider` in the shared `Biergarten.Storage` project,
retries transient S3 errors with exponential backoff
(`S3RetryPolicy`, four attempts by default); non-transient errors are not
retried.

**Dependencies**:

- `Biergarten.Api.Domain` (entities and exceptions)
- `Biergarten.Data` (generic ADO.NET connection/command plumbing)
- Slice-specific code stays inside the slice: Argon2id password hashing lives in `Biergarten.Security`
  (`Argon2Infrastructure`), with the `Argon2PasswordHasher` adapter in `Biergarten.Api.Features/Users/Identity`, and email template rendering lives in the
  `Biergarten.Api.EmailTemplates` project, which the `Biergarten.Api.Features` project references
- `Biergarten.Api.Features/Common/` for the cross-slice request plumbing
- No other slice, with two exceptions: `Biergarten.Api.Features.Users` uses
  `Biergarten.Api.Features.PhotoUpload` types for avatar uploads, and
  `Biergarten.Api.Features.Emails` uses `Biergarten.Api.Features.Users` types to handle
  `UserRegisteredNotification` and
  `ConfirmationEmailResendRequestedNotification`

**Rules**:

- All business logic for that feature lives in its command/query handlers
- No direct controller-to-repository calls; everything flows through MediatR
- Read endpoints return a dedicated `Dto` rather than the domain entity.
  `UserController.GetAuthenticated` returns `UserAccountDto`.

#### Cross-slice code (`Biergarten.Api.Features/Common/`)

**Purpose**: The minimum cross-slice surface area required because every slice
needs it, or because one shared copy is better than a copy in each slice

**Components**:

| Area                | Purpose                                                                                                                                                                                                                                                                                                                                                                                                                |
| ------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Common/` (root)    | `ResponseBody<T>`/`ResponseBody`, the API response envelope `AuthController`, `BeerController`, `BeerStyleController`, `BreweryController`, `BreweryTypeController`, and `CityController` return; `UserController`'s read endpoints return their DTOs unwrapped. `ClaimsPrincipalExtensions` reads the caller's user ID from the JWT. `SqlWriteErrors` maps the `THROW` numbers of a write batch to domain exceptions. |
| `Common/Behaviors/` | The three MediatR pipeline behaviors: `ValidationBehavior<TRequest,TResponse>` (runs FluentValidation before a handler executes), `PerformanceLoggingBehavior` (logs requests slower than the configured threshold) and `UnhandledExceptionLoggingBehavior` (logs and rethrows, redacting properties named `password` or `token`)                                                                                      |

**Rules**:

- Kept deliberately small: this is the exception to "no slice depends on another
  slice".

#### Infrastructure layer

**Purpose**: Technical capabilities and external integrations, shared by
whichever slices need them

**Components**:

| Project                    | Description                                                                                                                                                                    |
| -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Biergarten.Data`          | Generic ADO.NET connection/command plumbing (`DefaultSqlConnectionFactory`, the abstract `DapperRepository` base class); each slice's own `Repository/` folder builds on this. |
| `Biergarten.Storage`       | S3-compatible file storage (`S3FileStorageProvider`, `S3RetryPolicy`).                                                                                                         |
| `Biergarten.Security`      | Password hashing (`Argon2Infrastructure`).                                                                                                                                     |
| `Biergarten.Configuration` | Typed configuration keys (`ConfigurationKeys`) and helpers (`ConfigurationHelpers`).                                                                                           |

**Dependencies**:

- `Biergarten.Configuration`
- External libraries (Dapper, `Microsoft.Data.SqlClient`, Konscious Argon2, AWSSDK.S3)

**Rules**:

- Implements technical concerns only, no business logic
- Reusable across slices

#### Domain layer (`Biergarten.Api.Domain.Entities`)

**Purpose**: Core business entities and models

**Components**:

| Entity                             | Description                                                                                                       |
| ---------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| `UserAccount`                      | User profile data.                                                                                                |
| `UserCredential`                   | Authentication credentials.                                                                                       |
| `UserVerification`                 | Account verification state.                                                                                       |
| `UserProfile`                      | A user's biography and profile details.                                                                           |
| `UserAvatar`                       | The join between a user profile and its active avatar photo.                                                      |
| `UserCoverPhoto`                   | The join between a user profile and its active cover photo.                                                       |
| `RefreshToken`                     | A stored refresh-token hash for a user account.                                                                   |
| `BreweryPostRating`                | A user's rating of a brewery.                                                                                     |
| `BreweryPost`                      | A user-submitted brewery listing.                                                                                 |
| `BreweryPostLocation`              | A brewery's address and coordinates.                                                                              |
| `FeaturedBrewery`                  | The brewery featured during a time window.                                                                        |
| `FeaturedBrewerySelectionStrategy` | A way to choose a featured brewery.                                                                               |
| `City`                             | A city referenced by a brewery location.                                                                          |
| `StateProvince`                    | A state/province referenced by a city.                                                                            |
| `Country`                          | A country referenced by a state/province.                                                                         |
| `BeerStyle`                        | A beer style/category, read via `Biergarten.Api.Features.Beers`'s `IBeerStyleRepository`.                         |
| `BeerPost`                         | A beer listing tied to a brewery and style, written via `Biergarten.Api.Features.Beers`'s `IBeerRepository`.      |
| `Photo`                            | A photo uploaded by a user account, written via `Biergarten.Api.Features.PhotoUpload`'s `IPhotoUploadRepository`. |

**Dependencies**:

- None (pure domain)

**Rules**:

- Plain Old CLR Objects (POCOs)
- No framework dependencies
- No infrastructure references
- Represents business concepts

### Design patterns

#### Vertical slice + MediatR

**Purpose**: Organize code by feature instead of by technical layer, so
everything needed to understand or change one capability lives in one folder
of the `Biergarten.Api.Features` project

**Implementation**:

- Each HTTP write operation is a `Command` (for example, `CreateBreweryCommand`
  in `Biergarten.Api.Features/Breweries/Commands/CreateBrewery/`); each read operation is a
  `Query` (for example, `GetBreweryByIdQuery`)
- Controllers bind a request body directly to its Command;
  there is no separate request DTO + mapping step for writes
  - The exception to this is for authenticated routes, when the current user id
    needs to be extracted from the authentication token to be used in a command.
- Reads take query-string and route values as explicit action parameters, and the
  action builds the Query (for example, `new GetAllBeersQuery(limit, offset, callerUserId)` (the optional caller ID))
- A single shared `ValidationBehavior<TRequest,TResponse>`
  (`Biergarten.Api.Features/Common/Behaviors/`) runs FluentValidation validators in the
  MediatR pipeline before any handler executes
- Query handlers map to a dedicated response `Dto`, so domain entities never
  leak

**Example**:

```csharp
public record CreateBreweryCommand(Guid PostedById, string BreweryName, string Description, ...)
    : IRequest<BreweryDto>;

public class CreateBreweryHandler(IBreweryRepository repository) : IRequestHandler<CreateBreweryCommand, BreweryDto>
{
    public async Task<BreweryDto> Handle(CreateBreweryCommand request, CancellationToken cancellationToken) { ... }
}
```

#### Repository pattern

**Purpose**: Abstract database access behind interfaces

**Implementation**: each database-backed slice owns its
repositories, scoped to that feature only. Examples:

- `Biergarten.Api.Features/Users/Repository/IUserListRepository.cs`,
  `Biergarten.Api.Features/Users/Repository/IUserProfileRepository.cs`
- `Biergarten.Api.Features/Breweries/Repository/IBreweryRepository.cs`,
  `Biergarten.Api.Features/Breweries/Repository/IBreweryListRepository.cs`,
  `Biergarten.Api.Features/Breweries/Repository/IBreweryLocationRepository.cs`,
  `Biergarten.Api.Features/Breweries/Repository/IFeaturedBreweryRepository.cs`,
  `Biergarten.Api.Features/Breweries/Repository/IBreweryTypeRepository.cs`
- `Biergarten.Api.Features/PhotoUpload/Repository/PhotoUploadRepository.cs`: declares and
  implements `IPhotoUploadRepository`
- `Biergarten.Data/DefaultSqlConnectionFactory.cs`: the generic connection
  factory every slice's repository builds on
- `Biergarten.Data/Repository.cs`: declares `DapperRepository`, the shared
  abstract base class every repository extends, providing `CreateConnection()`
  and a `RollbackQuietlyAsync()` helper that rolls back a transaction while
  swallowing any exception the rollback itself raises, so the exception that
  triggered the rollback is what propagates

**Benefits**:

- Testable (easy to mock)
- Each slice's data access logic is self-contained

**Example**:

```csharp
public interface IUserListRepository
{
    Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<UserAccount>> GetAllAsync(int? limit, int? offset, CancellationToken cancellationToken);
    // plus GetFollowingAsync and other reads; shortened here
}
```

#### Dependency injection

**Purpose**: Loose coupling and testability

**Configuration**: `Program.cs` calls `AddValidationAndMediatR()` (in `ServiceCollectionExtensions`), which wires up MediatR/FluentValidation across the `Biergarten.Api` and `Biergarten.Api.Features` assemblies; each slice exposes its own `AddFeaturesX()` extension
method that registers its repository and slice-internal services

**Lifetimes**:

- Scoped: Repositories, slice-internal services (per request)
- Singleton: `DefaultSqlConnectionFactory`, `S3FileStorageProvider`

#### Direct SQL via Dapper/ADO.NET

**Purpose**: Keep data access explicit and colocated with the slice that owns it

**Strategy**:

- Each repository issues inline SQL through Dapper, which handles parameter
  binding.
- Proximity search (`GET /api/brewery/locations/nearby`) filters and orders rows
  server-side with `Coordinates.STDistance(@Origin) <= @RangeInMetres`, avoiding
  a client-side distance calculation over every row.
- A create relies on foreign keys: it inserts first, and after error 547 it
  finds the missing row
- Other writes make their existence checks (for example, "does this `CityId`
  exist?") inside the write batch
- Optimistic concurrency uses the `RowVersion` (`ROWVERSION`) column of the
  tables that have one,
  checked in the `UPDATE ... WHERE ... AND RowVersion = @RowVersion` clause
- Repositories throw `Biergarten.Api.Domain.Exceptions` types (`NotFoundException`,
  `ConflictException`, ...) directly when a check fails; `Biergarten.Api`'s
  `GlobalExceptionFilter` maps those exception types to HTTP status codes
- Application focuses on orchestration; the database enforces integrity via
  keys, `CHECK` constraints, and cascades

See [Database](../../web/database/) for the schema and the app's SQL
error-handling approach in more detail.

## Frontend architecture

### Website (`apps/web`)

The website is a React Router 8 application with server-side rendering enabled.

```text
apps/web/
├── app/
│   ├── components/      ClientOnly (defers client-only children, for example
│   │                    Leaflet maps, past hydration) and ui/ (shared UI: navbar,
│   │                    forms, toast, error, PanelCard, EmptyState, StarRating, LocalDate,
│   │                    Avatar, CommentComposer)
│   ├── features/        One folder per feature slice, each owning its own
│   │                    routes/, components/, hooks/, schemas, and server-side
│   │                    loader helpers:
│   │                      - account    profile/dashboard management
│   │                      - auth       login, register, confirm, logout
│   │                      - breweries  index/directory/detail routes, Leaflet
│   │                                   map components, nearby-search resource
│   │                                   route, distance/address utils
│   │                      - catalog    beers, beer styles
│   │                      - home       landing page
│   │                      - theme      theme switcher/guide
│   │                      - users      public user profile page (/users/:id)
│   ├── hooks/            Shared hooks not tied to one feature, for example useMediaQuery
│   ├── utils/            Shared helpers, for example the API request helpers
│   ├── routes.ts         Route table (React Router 8 config-based routing)
│   ├── root.tsx          App shell and global providers
│   └── app.css           Theme tokens and global styling
├── .storybook/          Storybook config and preview setup
├── stories/             Configure.mdx (Storybook docs page); stories sit next to
│                        their components as ../app/**/*.stories.tsx
├── tests/playwright/    Storybook Playwright coverage
└── package.json         Frontend scripts and dependencies
```

### Frontend responsibilities

- Render brewery discovery routes (`/breweries` index, `/breweries/directory`,
  `/breweries/:id`) with Leaflet-powered maps and geolocation-based "nearby"
  search
- Show the daily featured brewery on `/breweries`, and save brewery ratings
- Render the beer list and beer detail routes (`/beers`, `/beers/:id`), and the
  forms that create, edit and delete a beer post (`/beers/new`,
  `/beers/:id/edit`)
- Render the beer style routes (`/beer-styles`, `/beer-styles/:styleName`) with
  filler data
- Render the auth demo, account dashboard, and theme guide routes
- Render the public user profile route (`/users/:id`), including a user's
  following list, and follow or unfollow a user
- Manage cookie-backed website session state
- Call the .NET API for login, registration, token refresh, confirmation, and
  brewery, location, beer and user data
- Provide shared UI building blocks for forms, navigation, themes, and toasts
- Supply Storybook documentation and browser-based component verification

### Theme system

The website uses semantic DaisyUI theme tokens backed by four Biergarten themes:

- Biergarten Lager
- Biergarten Stout
- Biergarten Cassis
- Biergarten Weizen

All component styling should prefer semantic tokens such as `primary`,
`success`, `surface`, and `highlight` instead of hard-coded color values.
The themes differ by colour only.
The `biergarten-theme` cookie stores the choice, and the root loader puts it on `<html>`.

### Design system

`apps/web/app/app.css` defines the shared type, shape and layout values.

| Item        | Value                                                                  |
| ----------- | ---------------------------------------------------------------------- |
| Fonts       | Bricolage Grotesque for headings and card titles, Public Sans for body |
| Headings    | `text-display`, `text-hero`, `text-page`, `text-form`, `text-section`  |
| Radius      | 6px buttons, 8px inputs, 14px cards                                    |
| Breakpoints | `xs` 420px, `tablet` 600px, `split` 820px, `aside` 900px, `lg` 1024px  |
| Navigation  | Inline links from 1024px, and a menu button below that width           |
| Controls    | 36px, and 40px on touch screens (`control-field`)                      |

## Security architecture

### Authentication flow

| Flow                   | Details                                                                                                                                                                                                                                                                                |
| ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Registration**       | User submits credentials; password is hashed with Argon2id; user account is created as unverified and a confirmation email is dispatched via `Biergarten.Api.Features.Emails`.                                                                                                         |
| **Email confirmation** | User follows the confirmation link/token from the email; `Biergarten.Api.Features.Users`' `ConfirmUser` command marks the account as verified.                                                                                                                                         |
| **Login**              | User submits credentials; password is verified against the hash; access and refresh JWTs are issued and returned to the client; the server stores only a SHA-256 hash of the refresh token in `Auth.UserRefreshToken`.                                                                 |
| **Token refresh**      | Client exchanges a valid, unexpired refresh token for a new access/refresh pair via `Biergarten.Api.Features.Users`' `RefreshToken` command; one SQL batch revokes the stored token and inserts the hash of the new one, so each refresh token works once and a reused token gets 401. |
| **API requests**       | Client sends the access JWT in the `Authorization` header; `JwtAuthenticationHandler` validates the token; request proceeds if valid.                                                                                                                                                  |

### Password security

**Algorithm**: Argon2id

| Setting     | Value                                          |
| ----------- | ---------------------------------------------- |
| Memory      | 64MB                                           |
| Iterations  | 4                                              |
| Parallelism | 2 (hardcoded, to avoid thread-pool exhaustion) |
| Salt        | 128-bit (16 bytes)                             |
| Hash        | 256-bit (32 bytes)                             |

### JWT tokens

**Algorithm**: HS256 (HMAC-SHA256)

**Claims**:

| Claim         | Meaning              |
| ------------- | -------------------- |
| `sub`         | User ID              |
| `unique_name` | Username             |
| `jti`         | Unique token ID      |
| `iat`         | Issued at timestamp  |
| `exp`         | Expiration timestamp |

**Configuration**: token lifetimes come from the `TokenServiceExpirationHours`
constants, and `JwtInfrastructure` sets `ValidateIssuer`/`ValidateAudience` to
`false`, so no issuer or audience is enforced. There are no `Jwt:*` settings in
`appsettings.json`.

## Database architecture

For the table-by-table schema and the custom SQL error code scheme, see
[Database](../../web/database/).

### SQL-first philosophy

**Principles**:

1. Database is source of truth
2. Queries live in the owning repository, not scattered across the app
3. Database handles referential integrity
4. Application orchestrates, database executes

**Benefits**:

- Performance optimization via execution plans
- Query logic scoped to the repository that owns it, not spread across layers
- Version-controlled schema (SQL Database Project)
- Easier query profiling and tuning

### Schema strategy

**Tool**: `Microsoft.Build.Sql` SQL Database Project, deployed with `sqlpackage`

**Process**:

1. Edit the table or schema's `.sql` file under
   `Biergarten.Database.Application/Tables/` or
   `Biergarten.Database.Application/Schemas/` to reflect the desired end state
2. Building the project produces a `.dacpac`
3. `schema-application` publishes the `.dacpac` with `sqlpackage`, which diffs it
   against the target database and applies only what differs

**Project Files**:

```
Biergarten.Database.Application/
├── Schemas/
│   ├── Auth.sql
│   ├── ...
│   └── Social.sql
└── Tables/
    ├── Auth/
    │   ├── UserAccount.sql
    │   └── ...
    ├── ...
    └── Social/
        ├── UserFollow.sql
        ├── UserProfile.sql
        └── UserAvatar.sql        # one file per CREATE TABLE
```

Each table has its own file, one per schema folder. There is no load order to
maintain and no migration history to preserve: `sqlpackage` resolves
dependencies itself from the project's object model, and a schema change is just
an edit to the relevant file. Two sibling SQL projects follow the same
pattern for the seed-data pipeline: `Biergarten.Database.Pipeline` (the
pipeline's own `Generated`/`Reference`/`Metadata` schema) and
`Biergarten.Database.ApplicationStaging` (the `Load` schema — cross-database
synonyms into the pipeline database, plus the stored procedures that load its
rows into this app schema; see [Data seeding](#data-seeding)).

### Data seeding

**Purpose**: Populate development/test databases with realistic data

**Implementation**: `Biergarten.Pipeline` writes brewery, user, and
beer records into its own database (a second database on the same SQL Server
instance, under `Generated`/`Reference`/`Metadata` schemas).
`Biergarten.Pipeline.TransformLoad` then connects to the app database and runs
the `Load.*` stored procedures in `Biergarten.Database.ApplicationStaging`, in order, in one transaction.
They read the pipeline's rows through cross-database synonyms
(`Load.StagingBrewery`, `Load.StagingUser`, `Load.StagingCity`,
`Load.StagingBeerStyle`, `Load.StagingBeer`) and insert
them straight into the app schema with plain T-SQL — there's no MediatR or
`Features.*` repository involved in this path (see
[Pipeline README](../../pipeline/) and its
[Roadmap §10](../../pipeline/roadmap/#10-load--etl-generatedreference--app-schema)).
Avatar photos are the one exception: when restoring from a backup,
`Biergarten.Pipeline.TransformLoad` re-uploads each generated user's avatar
directly through `Biergarten.Storage.S3FileStorageProvider`.

**Seed Data**:

- Countries, state/provinces, and cities (`Load.LoadGeography`/
  `Load.LoadBreweries` resolve a city by natural key, matching
  `ILocationRepository.GetCityIdAsync`'s join)
- User accounts (`Load.LoadUsers`, inserting into `Auth.UserAccount` directly)
- Generated avatar photos for each seeded user (re-uploaded via
  `Biergarten.Storage.S3FileStorageProvider` during backup restore)
- Brewery posts with locations (`Load.LoadBreweries`)
- Beer styles (`Load.LoadBeerStyles`)
- Beer posts (`Load.LoadBeers`, with the `PostedByID` of the brewery post)

The `Biergarten.Api.Features.Beers` repositories read and write `BeerPost`, and
read `BeerStyle`. `BeerPostComment`,
`BeerPostLike` and `BeerPostRating` are written by `IBeerCommentRepository`,
`IBeerLikeRepository` and `IBeerRatingRepository`. `BreweryPostRating` is
written by `IBreweryRatingRepository`. These four tables have no seed data.
`BeerPostPhoto`, `BreweryPostPhoto`, `BreweryPostComment`, and
and `BreweryPostLike` have no repository; `DapperUserStore` reads and deletes
`BreweryPostLike` rows when a user deletes the account.
`FeaturedBrewerySelectionStrategy` is read by `FeaturedBreweryRepository`.
`IFeaturedBreweryRepository.GetFeaturedAsync` reads `FeaturedBrewery`.
The brewery reads and `IBreweryRepository.UpdateAsync` read `FeaturedBrewery` to fill
`featuredDates`, the UTC days up to today on which a brewery was featured, newest first.
`FeatureRandomAsync` and `FeatureManualAsync` write to `FeaturedBrewery`.
The load step does not load `FeaturedBrewery`.
The brewery reads join `BreweryType` to fill `breweryType`.
A post-deployment script adds the `FeaturedBrewerySelectionStrategy` and `BreweryType` rows.

## Deployment architecture

### Docker containerization

**Container Structure**:

| Container                    | Purpose                                                                                                              |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| `sqlserver`                  | SQL Server 2025                                                                                                      |
| `schema-application`         | App schema publisher (SQL Database Project via `sqlpackage`)                                                         |
| `schema-application-staging` | `Load` schema publisher: synonyms into the pipeline database + load procedures                                       |
| `schema-pipeline`            | Pipeline's own `Generated`/`Reference`/`Metadata` schema publisher                                                   |
| `pipeline`                   | Pipeline generator, `--mocked --truncate` locally                                                                    |
| `pipeline-transform-load`    | Runs the `Load.*` stored procedures; in production, first restores a baked-in pipeline backup and re-uploads avatars |
| `api`                        | ASP.NET Core Web API                                                                                                 |
| `web`                        | React Router website (SSR)                                                                                           |
| `mailpit`                    | Local dev/test SMTP server + web UI (not used in production)                                                         |
| `seaweedfs`                  | S3-compatible object storage for uploaded photos                                                                     |

**Environments**:

| Environment        | Compose file                       |
| ------------------ | ---------------------------------- |
| Development        | `docker-compose.dev.yaml`          |
| Testing            | `docker-compose.test.yaml`         |
| Production         | `docker-compose.prod.yaml`         |
| Production seed    | `docker-compose.prod.seed.yaml`    |
| Production migrate | `docker-compose.prod.migrate.yaml` |
| Database only      | `docker-compose.db.yaml`           |

For details, see [Docker Guide](../../web/docker/).

### Health checks

- **SQL Server**: Validates database connectivity
- **API**: `Program.cs` calls `app.MapHealthChecks("/health")` with no
  `IHealthCheck` implementations registered, so it always reports healthy
  without actually checking the database, S3 storage, or any other dependency

**Configuration**:

```yaml
healthcheck:
  test: ['CMD-SHELL', 'sqlcmd health check']
  interval: 10s
  retries: 12
  start_period: 30s
```

## Testing architecture

### Test pyramid

```mermaid
flowchart TB
    IT["Integration Tests<br/>Biergarten.Api.Specs (Reqnroll)"]
    UT["Unit Tests (handler tests)<br/>Biergarten.Api.Features.Tests (one folder per slice)<br/>(commands/queries/handlers, with repository/service<br/>dependencies mocked via Moq)"]

    IT --- UT
```

**Strategy**:

- Many unit tests (fast, isolated)
- Fewer integration tests (slower, e2e)
- Mock external dependencies
- Test database for integration tests

For details, see [Testing Guide](../../web/testing/).
