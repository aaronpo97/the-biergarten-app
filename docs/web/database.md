---
title: SQL Server database schema, migrations, and error handling
description: "SQL Server 2025 schema, migration approach, and the app's SQL error-handling
  convention."
lastUpdated: 2026-12-28
tags:
  - sql
  - repository
  - database
  - sql-server
  - schema
---

SQL Server 2025 schema, migration approach, and the app's SQL error-handling
convention. For the vertical-slice code that talks to this schema, see
[Architecture](../../web/architecture/).

## Schema

The schema is split into six SQL Server schemas, one per feature area, defined
declaratively in a SQL Database Project at
`apps/database/Biergarten.Database.Application/`. Each schema has a
`CREATE SCHEMA` file under `Schemas/` and one file per table under
`Tables/<Schema>/`; there is no load order to maintain, since `sqlpackage`
resolves foreign-key and other object dependencies itself rather than running
files in a fixed sequence:

```
Biergarten.Database.Application
  ├── Schemas
  │     ├── Auth.sql
  │     ├── Beer.sql
  │     ├── Brewery.sql
  │     ├── Geolocation.sql
  │     ├── Media.sql
  │     └── Social.sql
  ├── Tables
  │     ├── Auth          (UserAccount, UserVerification, UserCredential, UserRefreshToken)
  │     ├── Geolocation   (Country, StateProvince, City)
  │     ├── Media         (Photo)
  │     ├── Brewery       (BreweryPost, BreweryPostLocation, BreweryPostPhoto,
  │     │                  BreweryPostComment, BreweryPostRating, BreweryPostLike,
  │     │                  FeaturedBrewery, FeaturedBrewerySelectionStrategy, BreweryType)
  │     ├── Beer          (BeerStyle, BeerPost, BeerPostPhoto, BeerPostComment,
  │     │                  BeerPostRating, BeerPostLike)
  │     └── Social        (UserFollow, UserProfile, UserAvatar, UserCoverPhoto)
  ├── Scripts
  │     └── PostDeployment.sql
  └── Views
        ├── Beer          (BeerPostAverageRating, BeerPostActiveRating, BeerPostLikeCount)
        ├── Brewery       (BreweryPostAverageRating, BreweryPostActiveRating, BreweryPostFeaturedDates,
        │                  BreweryPostBeerCount)
        ├── Geolocation   (CityDetail)
        └── Social        (ActiveUserAvatar, ActiveUserCoverPhoto)
```

The views flatten joins that were repeated across multiple repositories:
`CityDetail` joins `City`/`StateProvince`/`Country`, and `ActiveUserAvatar` /
`ActiveUserCoverPhoto` each join `UserAvatar`/`UserCoverPhoto` to `Photo`,
filtered to the row with `ValidTo IS NULL`.
The rating views (`BreweryPostAverageRating`, `BreweryPostActiveRating` and their beer
equivalents) read the active ratings of a post, and `BeerPostLikeCount` counts its active likes.
`BreweryPostFeaturedDates` lists the UTC days up to today on which each brewery was featured.
The list, get-by-id, featured and update queries read `featuredDates` from this view.
The same queries read `beerCount` from `BreweryPostBeerCount`, which counts the beer posts of each brewery.
That view has no row for a brewery without beers, so the queries change the missing value to 0.
The `/breweries` page reads the featured brewery from `GET /api/brewery/featured`.
The page shows the date of the feature when the newest of the `featuredDates` is the current UTC day.

Tables are referenced schema-qualified in code (e.g. `Auth.UserAccount`), not
under the default `dbo` schema. Feature slices query the tables directly, and
one query can join tables from more than one schema (see
[Direct SQL via Dapper/ADO.NET](../../web/architecture/#direct-sql-via-dapperadonet)).

A DBML copy of the schema, which covers all 27 tables (for import into a diagramming tool such as
dbdiagram.io) lives at
`apps/database/Biergarten.Database.Application/schema.dbml`.

`Country` and `StateProvince` use an `INT IDENTITY(100, 100)` primary key.
`FeaturedBrewerySelectionStrategy` and `BreweryType` use an `INT IDENTITY` primary key.
All other tables use a `UNIQUEIDENTIFIER` primary key defaulting to `NEWSEQUENTIALID()`.
The geography tables, `BeerStyle` and `BreweryType` are reference data with no `RowVersion` column.
Most other tables carry a `RowVersion ROWVERSION` column used for
optimistic concurrency on updates
(`UPDATE ... WHERE ... AND RowVersion = @RowVersion`).

### Tables backed by the API today

| Table                              | Backed by                                                                                 | Notes                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| ---------------------------------- | ----------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `UserAccount`                      | `Biergarten.Api.Domain.Entities.UserAccount`, `Biergarten.Api.Features.Users`             | `Username` and `Email` are unique; `DapperUserStore.UpdateAsync` and `DeleteAsync` use optimistic concurrency on `RowVersion`; `DeleteAsync` also removes the account's beer and brewery like and rating rows (closed rows included) in the same transaction                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| `UserCredential`                   | `Biergarten.Api.Domain.Entities.UserCredential`, `Biergarten.Api.Features.Users`          | Argon2id password hash; `RevokedAt` tracks credential rotation; login also requires `Expiry > SYSUTCDATETIME()`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| `UserRefreshToken`                 | `Biergarten.Api.Domain.Entities.RefreshToken`, `Biergarten.Api.Features.Users`            | SHA-256 hash of the refresh token, never the raw token; `RevokedAt` tracks rotation/revocation, rotated on every successful `/api/auth/refresh`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| `UserVerification`                 | `Biergarten.Api.Domain.Entities.UserVerification`, `Biergarten.Api.Features.Users`        | Written when a user confirms their email                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| `UserProfile`                      | `Biergarten.Api.Domain.Entities.UserProfile`, `Biergarten.Api.Features.Users`             | 1:1 with `UserAccount`; holds the user's biography and a nullable `CityID` (profile location, read through `Geolocation.CityDetail`); written via `IUserProfileRepository`, read via `IUserListRepository`'s left joins in both `GetByIdAsync` and `GetAllAsync`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `UserAvatar`                       | `Biergarten.Api.Domain.Entities.UserAvatar`, `Biergarten.Api.Features.Users`              | Links a `UserProfile` to a `Photo` as its avatar; written via `IUserProfileRepository.SaveAvatarAsync`, read via `IUserListRepository`'s `ValidTo IS NULL` join for the active avatar; a [filtered unique index](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes) (`WHERE ValidTo IS NULL`) enforces at most one active avatar per profile                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| `UserFollow`                       | `Biergarten.Api.Features.Users`                                                           | One user following another; the `(UserAccountID, FollowingID)` index is unique and `CK_CannotFollowOwnAccount` blocks self-follows; written via `IUserFollowRepository`, counted in `IUserListRepository`'s queries, and listed via `IUserListRepository.GetFollowingAsync`; an account's rows are removed in both directions by `DapperUserStore.DeleteAsync`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| `BeerPost`                         | `Biergarten.Api.Domain.Entities.BeerPost`, `Biergarten.Api.Features.Beers`                | A beer listing, linked to a `BreweryPost` and `BeerStyle`; `ABV`/`IBU` are constrained (`0-67`, `0-120`); written via `IBeerRepository.CreateAsync`/`UpdateAsync` (optimistic concurrency on `RowVersion`), deleted by `IBeerRepository.DeleteAsync` (its `BeerPostComment`, `BeerPostPhoto`, `BeerPostRating` and `BeerPostLike` rows cascade), read with its poster, brewery place and style by `IBeerRepository`; seeded by `Load.LoadBeers`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| `BreweryPost`                      | `Biergarten.Api.Domain.Entities.BreweryPost`, `Biergarten.Api.Features.Breweries`         | A user-submitted brewery listing; updated by `IBreweryRepository.UpdateAsync` (optimistic concurrency on `RowVersion`); create and update accept an optional founding year, type ID and website, and an unknown type ID returns 404; deleted by `IBreweryRepository.DeleteAsync`, which returns 409 while beer posts reference it; its `BreweryPostLocation`, `BreweryPostPhoto`, `BreweryPostRating`, `BreweryPostComment` and `BreweryPostLike` rows cascade                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| `BreweryPostLocation`              | `Biergarten.Api.Domain.Entities.BreweryPostLocation`, `Biergarten.Api.Features.Breweries` | 1:1 with `BreweryPost`; `Coordinates` is a `GEOGRAPHY` column, read via a plain Dapper query that selects `CONVERT(varbinary(max), Coordinates)`, since Dapper can't deserialize SQL Server UDTs directly                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| `BeerPostRating`                   | `Biergarten.Api.Features.Beers`                                                           | A 1-5 `Rating` on a `BeerPost`; keeps rating history with `ValidFrom`/`ValidTo` and has at most one active rating per user per post; written via `IBeerRatingRepository.UpsertAsync` and `RemoveAsync`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `BeerPostComment`                  | `Biergarten.Api.Features.Beers`                                                           | A comment of up to 250 characters on a `BeerPost`; written via `IBeerCommentRepository.CreateAsync` and listed newest first via `GetByBeerAsync`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `BeerPostLike`                     | `Biergarten.Api.Features.Beers`                                                           | A user's like on a `BeerPost`; keeps like history with `ValidFrom`/`ValidTo` and has at most one active like per user per post; written via `IBeerLikeRepository.LikeAsync` and `UnlikeAsync`, counted by `IBeerRepository` through `BeerPostLikeCount`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| `BreweryPostRating`                | `Biergarten.Api.Features.Breweries`                                                       | A 1-5 `Rating` on a `BreweryPost`; written by `PUT /api/brewery/{id}/rating` via `IBreweryRatingRepository`, which closes the user's active rating (`ValidTo`) and inserts the new one, so prior ratings stay as history; the check for an active rating holds `UPDLOCK, HOLDLOCK`; a [filtered unique index](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes) enforces at most one active rating per user per post; the brewery read repositories read the average and count through `BreweryRepositoryBase`; no seed data                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `FeaturedBrewery`                  | `Biergarten.Api.Domain.Entities.FeaturedBrewery`, `Biergarten.Api.Features.Breweries`     | The brewery featured during one UTC day from `ValidFrom` to `ValidTo`; a check constraint requires `ValidFrom` at midnight, which defaults to the current UTC day; `ValidTo` is a persisted computed column at 23:59:59.999 on the same day; a unique constraint on `ValidFrom` permits one row per day; `BreweryPostID` becomes `NULL` when the brewery is deleted; `IFeaturedBreweryRepository.GetFeaturedAsync` reads the brewery of the window for an instant, or the most recently posted brewery, in one query for `GET /api/brewery/featured`; `FeatureRandomAsync` adds a `Random` row for a day and selects at random from the breweries with no feature in the cooldown days; if all breweries are in cooldown, `FeatureRandomAsync` selects the brewery with the oldest feature; `FeatureManualAsync` adds a `Manual` row for a specified brewery and day; `FeaturedBreweryBackgroundService` uses `FeatureRandomAsync` through `RandomSelection`; `ManualSelection` calls `FeatureManualAsync`, and no endpoint or job uses `ManualSelection`; the table has no seed data |
| `City`                             | `Biergarten.Api.Domain.Entities.City`, `Biergarten.Api.Features.Locations`                | Referenced by `BreweryPostLocation.CityID`; `CityName` and `StateProvinceID` together are unique; read via `ILocationRepository` and the brewery repositories' location joins, currently written only by `Load.LoadGeography`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| `StateProvince`                    | `Biergarten.Api.Domain.Entities.StateProvince`, `Biergarten.Api.Features.Locations`       | Referenced by `City.StateProvinceID`; `ILocationRepository.GetStateProvinceIdAsync`/`CreateStateProvinceAsync` and their handlers exist, but no endpoint or job calls them; `Load.LoadGeography` writes the rows, read via the brewery repositories' location joins                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| `Country`                          | `Biergarten.Api.Domain.Entities.Country`, `Biergarten.Api.Features.Locations`             | Referenced by `StateProvince.CountryID`; `ILocationRepository.GetCountryIdAsync`/`CreateCountryAsync` and their handlers exist, but no endpoint or job calls them; `Load.LoadGeography` writes the rows, read via the brewery repositories' location joins                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| `Photo`                            | `Biergarten.Api.Domain.Entities.Photo`, `Biergarten.Api.Features.PhotoUpload`             | Written via `IPhotoUploadRepository.CreateAsync`, sent as an `UploadPhotoCommand` from other features' handlers; `Hyperlink` holds the object key within the bucket, which readers sign into a time-limited URL via `IFileStorageProvider.GetPresignedUrl`; the active avatar's row is also read via `IUserListRepository` through the `Social.ActiveUserAvatar` view; seeded as a generated avatar for each seeded user                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| `UserCoverPhoto`                   | `Biergarten.Api.Domain.Entities.UserCoverPhoto`, `Biergarten.Api.Features.Users`          | Links a `UserProfile` to a `Photo` as its cover photo; written via `IUserProfileRepository`, read via `UserDtoMapper`'s profile mapping; a filtered unique index (`WHERE ValidTo IS NULL`) enforces at most one active cover photo per profile, mirroring `UserAvatar`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `BeerStyle`                        | `Biergarten.Api.Domain.Entities.BeerStyle`, `Biergarten.Api.Features.Beers`               | A beer style/category; `BeerStyleRepository` lists its ID, name and description through `GET /api/beer-style`; `BeerRepository` reads it as the style of a beer post; seeded by `Load.LoadBeerStyles`; it has no range columns yet (#372)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| `FeaturedBrewerySelectionStrategy` | `Biergarten.Api.Features.Breweries`                                                       | The ways to choose a featured brewery; `FeaturedBreweryRepository` reads it in `FeatureRandomAsync` and `FeatureManualAsync` (`THROW 50000` when the row is missing); `Scripts/PostDeployment.sql` adds the `Manual` and `Random` rows                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `BreweryType`                      | `Biergarten.Api.Features.Breweries`                                                       | The kinds of brewery; `BreweryTypeRepository` lists its ID and description through `GET /api/brewery-type`; the brewery read queries join it for `breweryType`, and the create and update writes check the ID; `Scripts/PostDeployment.sql` adds the `Microbrewery`, `Brewpub`, `Large-scale` and `Contract` rows                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |

### Tables defined in the schema but not yet wired to a feature slice

These tables exist so the schema can support planned functionality. They have
no repository and no pipeline seed data. `DapperUserStore.DeleteAsync` removes an
account's `BreweryPostLike` rows, but no feature writes them.:

| Table                | Purpose (from schema)                                                                                                                                                                                                                                                             |
| -------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `BeerPostPhoto`      | Links a `BeerPost` to a `Photo`                                                                                                                                                                                                                                                   |
| `BreweryPostPhoto`   | Links a `BreweryPost` to a `Photo`                                                                                                                                                                                                                                                |
| `BreweryPostComment` | A comment on a `BreweryPost`                                                                                                                                                                                                                                                      |
| `BreweryPostLike`    | A user's like on a `BreweryPost`; soft-deleted via `ValidFrom`/`ValidTo` so unliking doesn't lose the history; a [filtered unique index](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes) enforces at most one active like per user per post |

## Managing the schema (SQL Database Project)

The schema is deployed by the `schema-application` container, which builds the
`Biergarten.Database.Application.sqlproj` project into a `.dacpac` and publishes it
with `sqlpackage`. `sqlpackage` diffs the project's declared schema against the
target database and applies only what differs, so publishing against a database
that already matches the project is a no-op.

**Note:** The schema is currently considered volatile. At this stage of
development, fresh database instances are provisioned for both development and
testing, so no production data exists yet.

### How to Make Schema Changes

Edit the table or schema's `.sql` file directly under `Tables/` or `Schemas/` to
reflect the desired end state, the same way you would edit any other source
file. There is no migration history to preserve: the next publish diffs the
project against the target database and applies the difference.
The publish sets `BlockOnPossibleDataLoss=true`.
If a change can cause data loss on a database that you keep, the publish fails.

## Data seeding

`Biergarten.Pipeline` writes brewery, user, and beer records into its own
database (a second database on the same SQL Server instance, under
`Generated`/`Reference`/`Metadata` schemas — see [Pipeline
README](../../pipeline/)). `Biergarten.Pipeline.TransformLoad` then runs
the `Load.*` stored procedures against the app database (see its
[Roadmap §10](../../pipeline/roadmap/#10-load--etl-generatedreference--app-schema)):
a chain of `Load.*` stored procedures, defined in
`Biergarten.Database.ApplicationStaging`, that read the pipeline's rows through
cross-database synonyms and insert directly into this schema with plain
T-SQL — countries, state/provinces, and cities (loaded first from the staged
cities, before any brewery), user accounts, brewery posts with
locations, beer styles, and beer posts. There's no MediatR or `Features.*` repository call in this path,
since the generated data is already machine-generated and doesn't need
re-validating against user-input rules; the one exception is avatar photos,
which `Biergarten.Pipeline.TransformLoad` re-uploads directly through
`Biergarten.Storage.S3FileStorageProvider` when restoring from a
backup. The load doesn't cover every feature slice that has a write path:
`BeerPostComment`, `BeerPostLike`, `BeerPostRating`, `BreweryPostRating`,
`FeaturedBrewery`, `UserFollow`, `UserCoverPhoto`, `UserRefreshToken` and
`UserVerification` have write paths in the API but no seed data. Four tables have
no write path and no seed data (see [Tables defined in the schema but not yet
wired to a feature
slice](#tables-defined-in-the-schema-but-not-yet-wired-to-a-feature-slice)).

## Writes

Every create, update and delete in a repository is one SQL batch, sent in one round trip.
The batch tries the write first.
It finds the reason for a failure only when the write fails.
A write that must find an existing row before it inserts is different: it locks and checks first,
as described in [Checks before an insert](#checks-before-an-insert).
[Write design decisions](../write-design/) gives the reasons for these rules and their sources.

The rules:

- Start the batch with `SET XACT_ABORT ON;` and put the writes between `BEGIN TRAN;` and `COMMIT;`
  in the batch text.
  Do not use a `DbTransaction`: `BeginTransactionAsync` and `CommitAsync` are each one more round
  trip.
  With `XACT_ABORT ON`, an error or a client cancel rolls back the transaction and releases its
  locks.
  A batch with one write statement and no lock to hold can omit `BEGIN TRAN` and `COMMIT`.
  `BeerRepository.DeleteAsync`, `UnfollowAsync`, `UpdateBiographyAsync`, `CreateProfileAsync`,
  `RefreshTokenRepository.AddAsync` and the location creates also omit `SET XACT_ABORT ON`.
- Put every condition of the write in its `WHERE` clause: the key, `RowVersion = @RowVersion`
  where the table has one, and an `EXISTS` for each referenced row that the request changes.
- Do not put authorization rules (who can write the row) in the SQL.
  The handler checks them first, as described in [Authorization of writes](#authorization-of-writes).
- After the write, `IF @@ROWCOUNT = 0`, check the conditions in the order of the table below, and
  `THROW` the first that fails.
  The last `THROW` is the conflict, because every other condition passed.
- Use `THROW`, not `RAISERROR`: only `THROW` obeys `XACT_ABORT`.
- If the operation returns the row, read it back with a `SELECT` after `COMMIT` in the same batch.
  The beer create and the brewery create are exceptions.
  Their handlers call `GetByIdAsync` after the write, in a second round trip.
- The repository catches the error with `SqlWriteErrors.TryTranslate`
  (`Biergarten.Api.Features/Common/SqlWriteErrors.cs`) and throws the domain exception.

| Check, in order                                                                                | `THROW` number | Domain exception        | HTTP |
| ---------------------------------------------------------------------------------------------- | -------------- | ----------------------- | ---- |
| The row does not exist                                                                         | `50404`        | `NotFoundException`     | 404  |
| A referenced row (style, city) does not exist                                                  | `50404`        | `NotFoundException`     | 404  |
| A credential row is revoked or expired, or its account does not exist (refresh-token rotation) | `50401`        | `UnauthorizedException` | 401  |
| All other conditions passed (stale `RowVersion`, or the row state blocks the write)            | `50409`        | `ConflictException`     | 409  |

```sql
SET XACT_ABORT ON;
BEGIN TRAN;

UPDATE Beer.BeerPost
SET Name = @Name, UpdatedAt = SYSUTCDATETIME()
WHERE BeerPostID = @BeerPostId
  AND RowVersion = @RowVersion;

IF @@ROWCOUNT = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Beer.BeerPost WHERE BeerPostID = @BeerPostId)
        THROW 50404, 'Beer not found.', 1;
    THROW 50409, 'Beer was modified by another request. Reload and try again.', 1;
END;

COMMIT;
```

```csharp
catch (SqlException ex) when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
{
    throw domainException;
}
```

A single statement with only one failure reason (for example, an `UPDATE` by key with no
`RowVersion` and no owner) can check the affected-row count in C# instead.
A delete of a relationship row (`UnfollowAsync`) is idempotent: a missing row is an expected
condition, not an error.

### Creates

A create sends the `INSERT` without a lock or an earlier check of the referenced rows (user,
brewery, style, city).
The foreign keys check them in the same statement.
This applies to a create that inserts a row with a new key.
A child row that cascades from its parent is the [exception](#creates-of-cascade-children).
A write that checks for an existing row first follows
[Checks before an insert](#checks-before-an-insert).

- Put the `INSERT` in a `TRY` block.
  If the create writes more than one table, put `BEGIN TRAN` and `COMMIT` inside the `TRY`.
- In the `CATCH`, roll back first if a transaction is open (`IF XACT_STATE() <> 0 ROLLBACK;`).
- If `ERROR_NUMBER() = 547`, find the missing referenced row and `THROW 50404`.
- End the `CATCH` with `THROW;`.
  Error 547 also covers `CHECK` violations, so the original error is raised when every
  referenced row exists.
- The batch does not translate a duplicate key (2601, 2627).
  The repository handles it in C# where the caller expects it (`DapperUserStore.CreateAsync`).

These creates are exceptions to the `TRY` rules:

- `CreateStateProvinceAsync`, `CreateCityAsync`, `RefreshTokenRepository.AddAsync` and
  `CreateProfileAsync` send a plain `INSERT`.
  A missing referenced row raises a `SqlException`.
- `DapperUserStore.CreateAsync` writes two tables with no `TRY` block.
  The second row references the first row of the same batch.

See [D4 in Write design decisions](../write-design/#d4-creates-rely-on-the-foreign-key-with-no-lock)
for an example and the reasons.

#### Creates of cascade children

A create of a child row that cascades from an existing parent row (for example, a beer comment)
locks the parent row first.
A cascade delete starts at the parent row and then locks the child rows.
When the create takes its locks in the same order, the two writes wait for each other in turn,
which prevents a deadlock (error 1205).
The beer comment create obeys this rule.
The creates of a refresh token (`RefreshTokenRepository.AddAsync`) and of a user profile
(`CreateProfileAsync`) are exceptions: they insert with no lock on the `UserAccount` row.

- Inside `BEGIN TRAN`, read the parent row `WITH (HOLDLOCK)`, and `THROW 50404` if it is absent.
  The shared lock lets many users create child rows of one parent at the same time.
- Then send the `INSERT`.
  The `CATCH` finds the other missing referenced rows (for example, the user account) from error
  547, as above.

### Checks before an insert

Some writes must find whether a row exists before they insert a row:
a follow, a brewery rating, a beer rating, a beer like, an avatar or cover photo, the beer check of a
brewery delete, an email confirmation and a password change.
A refresh-token rotation, a brewery rating, a beer rating and a beer like also lock the account
row first (`WITH (HOLDLOCK)`), because an account delete removes the rows that they write.
An absent account raises `50404`, or `50401` for the token rotation.
An account delete locks the account row, then the brewery and beer rows that the account liked or
rated, and then deletes its child rows.
`RowVersion` cannot protect them, because the row does not exist yet.

- Read the checked rows `WITH (UPDLOCK, HOLDLOCK)` inside `BEGIN TRAN`.
  The lock stays until `COMMIT`, so a second request waits before its check.
- If the checked row can be absent, lock a parent row that always exists (for example, the
  profile row for the first avatar).
- If the parent row can be deleted with a cascade, lock the parent row first.
  A cascade delete also starts at the parent row, so the two writes cannot deadlock.
- Lock the parent row `WITH (UPDLOCK, HOLDLOCK)` if it is the only lock that serialises the
  writes, or if the batch updates it later.
  Otherwise, lock it `WITH (HOLDLOCK)` and lock the child key `WITH (UPDLOCK, HOLDLOCK)`, so
  that different users do not wait for each other.
- If the locked read finds no parent row, `THROW 50404`.
  A refresh-token rotation raises `50401` instead, so that the response does
  not show whether the account exists.
- If the lock is not on the referenced row, find a missing referenced row from error 547, as
  described in [Creates](#creates).

```sql
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    IF NOT EXISTS (
        SELECT 1 FROM Social.UserFollow WITH (UPDLOCK, HOLDLOCK)
        WHERE UserAccountID = @FollowerId AND FollowingID = @FollowingId
    )
        INSERT INTO Social.UserFollow (UserAccountID, FollowingID)
        VALUES (@FollowerId, @FollowingId);

    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    IF ERROR_NUMBER() = 547 AND NOT EXISTS (
        SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @FollowingId
    )
        THROW 50404, 'User not found.', 1;
    THROW;
END CATCH;
```

See [D6 in Write design decisions](../write-design/#d6-a-check-before-an-insert-holds-updlock-holdlock)
for each write that uses this rule and the reasons.

### Authorization of writes

The handler decides who can change or delete a row.
The SQL only checks that the row did not change after that decision.

1. The handler reads the owner and the current `RowVersion` of the row
   (for example `IBeerRepository.GetOwnershipAsync`).
2. The handler applies the rules (for example `BeerAuthorization.AuthorizeChangeAsync`).
   A missing row is `NotFoundException` (404).
   A caller who fails the rules is `ForbiddenException` (403).
3. The write uses `RowVersion = @RowVersion` in its `WHERE` clause.
   An update uses the row version that the client read.
   A delete uses the row version that the check in step 1 read.
   If the row changed after the check, the write raises `50409` (409).

All rules are in one place in C#, and unit tests cover them.
A new rule (for example, an admin can delete any post) changes only the handler side.
The `RowVersion` guard prevents a write that is based on a decision made from old data.
[D3 in Write design decisions](../write-design/#d3-authorization-in-the-handler-rowversion-guard-in-sql)
gives the options and the sources.

## Database error handling

- Optimistic-concurrency conflicts are detected by an `UPDATE` affecting zero
  rows against the `RowVersion` column, as described in [Writes](#writes).
- On failure, the repository throws a `Biergarten.Api.Domain.Exceptions` type directly:
  `NotFoundException` (404), `ConflictException` (409), `UnauthorizedException`
  (401), `ForbiddenException` (403), or `ValidationException` (400).
  `Biergarten.Api`'s `GlobalExceptionFilter` (an MVC `IExceptionFilter`, in
  `GlobalException.cs`) maps each of these by type, and separately maps
  FluentValidation's own `ValidationException` to 400 as well. A plain
  `System.ArgumentException` isn't one of the mapped types, so it falls through
  to the default case and returns 500, as `InvariantViolationException`,
  `ConfigurationException` and `EmailDeliveryException` do (see
  [Domain rules](../domain-leakage/)); an unmapped `SqlException` (for example,
  a genuine connectivity or constraint-violation failure) maps to 503.
  - Write batches raise `THROW` numbers `50401`, `50404` and `50409`, which `SqlWriteErrors.TryTranslate`
    converts to domain exceptions in the repository. `THROW 50000` (a missing selection-strategy row) is not mapped and reaches the filter as a `SqlException`, which maps to 503; see [Writes](#writes).
  - `Biergarten.Api.Features.Users`' `DapperUserStore` also catches `SqlException`
    directly: a duplicate key (SQL Server error 2601 or 2627) when two requests take the same
    username or email at the same time, and a foreign-key violation (547) when an account that
    other records reference is deleted. It returns each as a failed `IdentityResult`; see
    `DapperUserStore.IsDuplicateKeyViolation` and `IsForeignKeyViolation`.
