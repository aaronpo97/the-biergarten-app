# Queries, schema, and index catalog

Snapshot as of 2026-11-08. Re-grep `apps/api/src/Features.*/Repository/` and
`apps/database/Biergarten.Database.Application/Tables/` before trusting exact counts or line numbers
on a long-lived investigation — this file is a starting inventory, not a live
view.

All paths are relative to the repo root unless stated otherwise.

## 1. Repositories and query methods

| Repository                  | File                                                                                          | Methods                                                                                                                                                                        |
| --------------------------- | --------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `BreweryRepository`         | `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`              | `GetByIdAsync`, `GetOwnershipAsync`, `UpdateAsync`, `DeleteAsync`, `CreateAsync`                                                                                               |
| `BreweryListRepository`     | `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryListRepository.cs`          | `GetCountAsync`, `GetAllAsync`                                                                                                                                                 |
| `BreweryLocationRepository` | `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryLocationRepository.cs`      | `GetAllLocationsWithinRange`, `GetAllLocations`                                                                                                                                |
| `FeaturedBreweryRepository` | `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs`      | `GetFeaturedAsync`                                                                                                                                                             |
| `LocationRepository`        | `apps/api/src/Biergarten.Api.Features/Locations/Repository/LocationRepository.cs` (193 lines) | `GetCityByIdAsync`, `GetAllCitiesAsync`, `GetCountryIdAsync`, `CreateCountryAsync`, `GetStateProvinceIdAsync`, `CreateStateProvinceAsync`, `GetCityIdAsync`, `CreateCityAsync` |
| `UserProfileRepository`     | `apps/api/src/Biergarten.Api.Features/Users/Repository/UserProfileRepository.cs`              | `CreateProfileAsync`, `GetProfileIdAsync`, `UpdateBiographyAsync`, `UpdateLocationAsync`, `SaveAvatarAsync`, `SaveCoverPhotoAsync`                                             |
| `UserListRepository`        | `apps/api/src/Biergarten.Api.Features/Users/Repository/UserListRepository.cs`                 | `GetByIdAsync`, `GetAllAsync`, `GetFollowingAsync`                                                                                                                             |
| `UserFollowRepository`      | `apps/api/src/Biergarten.Api.Features/Users/Repository/UserFollowRepository.cs`               | `FollowAsync`, `UnfollowAsync`, `IsFollowingAsync`                                                                                                                             |
| `RefreshTokenRepository`    | `apps/api/src/Biergarten.Api.Features/Users/Repository/RefreshTokenRepository.cs`             | `GetByTokenAsync`, `AddAsync`, `RotateAsync`                                                                                                                                   |
| `PhotoUploadRepository`     | `apps/api/src/Biergarten.Api.Features/PhotoUpload/Repository/PhotoUploadRepository.cs`        | `CreateAsync`                                                                                                                                                                  |

The brewery repositories are the hot spot: spatial queries in
`BreweryLocationRepository` (`GetAllLocationsWithinRange`, `GetAllLocations`), and
multi-type Dapper multi-mapping (see §4) on every read method, shared through
`BreweryRepositoryBase`.

## 2. Schema layout

```
apps/database/Biergarten.Database.Application/
  Schemas/            One file per schema: Auth, Beer, Brewery, Geolocation, Media, Social
  Tables/<Schema>/<Table>.sql   One file per table — columns, constraints, indexes, extended properties
  Views/<Schema>/<View>.sql     One file per view
  schema.dbml                   Diagram of the whole schema
```

No EF Core migrations exist. Schema evolves by editing these `.sql` files
directly; the `schema-application` docker-compose service deploys the resulting
DACPAC with `sqlpackage /Action:Publish`.

Two sibling SQL projects at `apps/database/Biergarten.Database.ApplicationStaging/`
and `apps/database/Biergarten.Database.Pipeline/` are out of scope for app
query performance — they belong to the seed-data pipeline's load step, not the
app's own read/write paths.

Tables present (by schema):

- **Auth**: `UserAccount`, `UserCredential`, `UserRefreshToken`,
  `UserVerification`
- **Beer**: `BeerPost`, `BeerPostComment`, `BeerPostLike`, `BeerPostPhoto`,
  `BeerPostRating`, `BeerStyle`
- **Brewery**: `BreweryPost`, `BreweryPostComment`, `BreweryPostLike`,
  `BreweryPostLocation`, `BreweryPostPhoto`, `BreweryPostRating`
- **Geolocation**: `City`, `Country`, `StateProvince`
- **Media**: `Photo`
- **Social**: `UserAvatar`, `UserCoverPhoto`, `UserFollow`, `UserProfile`

Views present: `Beer.BeerPostActiveRating`, `Beer.BeerPostAverageRating`,
`Beer.BeerPostLikeCount`, `Brewery.BreweryPostActiveRating`,
`Brewery.BreweryPostAverageRating`, `Geolocation.CityDetail`, `Social.ActiveUserAvatar`,
`Social.ActiveUserCoverPhoto`.

## 3. Index inventory by shape

**Composite/unique constraints** (declared inline as table constraints, not as
`CREATE INDEX`):

- `UserFollow`: `UNIQUE ([UserAccountID], [FollowingID])`
- `City`:
  `CONSTRAINT AK_CityStateProvince UNIQUE ([StateProvinceID], [CityName])`
- `StateProvince`: `UNIQUE ([ISO3166_2])`,
  `UNIQUE ([CountryID], [StateProvinceName])`
- `Country`: `UNIQUE ([ISO3166_1])`, `UNIQUE ([CountryName])`
- `UserAccount`: `UNIQUE ([Username])`, `UNIQUE ([Email])`
- `BreweryPostLocation`:
  `CONSTRAINT AK_BreweryPostLocation_BreweryPostID UNIQUE ([BreweryPostID])`

**Filtered "ActiveOne" unique indexes** (soft-delete / temporal pattern — at
most one active row per key, via `WHERE [ValidTo] IS NULL` or similar):

- `UX_BreweryPostRating_ActiveOne` on
  `Brewery.BreweryPostRating ([BreweryPostID], [RatedByID]) WHERE [ValidTo] IS NULL`
- `UX_BreweryPostLike_ActiveOne` on `Brewery.BreweryPostLike`
- `UX_BeerPostRating_ActiveOne` on
  `Beer.BeerPostRating ([BeerPostID], [RatedByID]) WHERE [ValidTo] IS NULL`
- `UX_BeerPostLike_ActiveOne` on
  `Beer.BeerPostLike ([BeerPostID], [LikedByID]) WHERE [ValidTo] IS NULL`
- `UX_UserAvatar_ActiveOne` on `Social.UserAvatar`
- `UX_UserCoverPhoto_ActiveOne` on `Social.UserCoverPhoto`

**Filtered covering indexes** (the PR #572 optimization pattern — see §4):

- `IX_BreweryPostRating_BreweryPost_Active` on
  `Brewery.BreweryPostRating ([BreweryPostID]) INCLUDE ([Rating]) WHERE [ValidTo] IS NULL`
- `IX_BeerPostRating_BeerPost_Active` on
  `Beer.BeerPostRating ([BeerPostID]) INCLUDE ([Rating]) WHERE [ValidTo] IS NULL`

**Plain lookup indexes**:

- `IX_BreweryPostRating_BreweryPost`, `IX_BreweryPostRating_RatedBy`
- `IX_BreweryPostLike_BreweryPost`, `IX_BreweryPostLike_LikedBy`
- `IX_BeerPost_PostedBy`, `IX_BeerPost_BeerStyle`, `IX_BeerPost_BrewedBy`
- `IX_BeerPostComment_BeerPost`, `IX_BeerPostComment_CommentedBy`
- `IX_BeerPostRating_BeerPost`, `IX_BeerPostRating_RatedBy`
- `IX_BeerPostLike_BeerPost`, `IX_BeerPostLike_LikedBy`
- `IX_UserAvatar_Photo`, `IX_UserAvatar_Profile`
- `IX_UserCoverPhoto_Photo`, `IX_UserCoverPhoto_Profile`
- `IX_UserProfile_City`
- `IX_BreweryPostLocation_City`

**Spatial index**:

- `SIDX_BreweryPostLocation_Coordinates` on
  `Brewery.BreweryPostLocation ([Coordinates])`, `USING GEOGRAPHY_GRID`, in
  `apps/database/Biergarten.Database.Application/Tables/Brewery/BreweryPostLocation.sql`

## 4. The PR #572 worked example (canonical optimization template)

**Index** (`apps/database/Biergarten.Database.Application/Tables/Brewery/BreweryPostRating.sql`):

```sql
-- At most one active rating per user per post
CREATE UNIQUE NONCLUSTERED INDEX UX_BreweryPostRating_ActiveOne
    ON [Brewery].[BreweryPostRating] ([BreweryPostID], [RatedByID])
    WHERE [ValidTo] IS NULL;
GO

CREATE NONCLUSTERED INDEX IX_BreweryPostRating_BreweryPost_Active
    ON [Brewery].[BreweryPostRating] ([BreweryPostID])
    INCLUDE ([Rating])
    WHERE [ValidTo] IS NULL;
```

**View**
(`apps/database/Biergarten.Database.Application/Views/Brewery/BreweryPostAverageRating.sql`):

```sql
CREATE VIEW [Brewery].[BreweryPostAverageRating]
AS
SELECT r.[BreweryPostID],
       AVG(CAST(r.[Rating] AS decimal(9, 3))) AS [AverageRating],
       COUNT(*) AS [RatingCount]
FROM [Brewery].[BreweryPostRating] r
WHERE r.[ValidTo] IS NULL
GROUP BY r.[BreweryPostID];
```

**Repository join**
(`apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs`, `GetByIdAsync`):
the query `LEFT JOIN`s the view —
`LEFT JOIN Brewery.BreweryPostAverageRating pr ON pr.BreweryPostID = bp.BreweryPostID`
— and selects `pr.AverageRating, pr.RatingCount`. Dapper multi-maps six types
(`BreweryPost, BreweryPostLocation, City, StateProvince, Country, RatingRow, BreweryPost`)
off one `splitOn` string:

```csharp
private const string RatingSplitOn =
    "BreweryPostLocationID,CityID,StateProvinceID,CountryID,AverageRating";
```

`AverageRating` is the split point for the new joined columns. This is the shape
to reproduce for any new derived/aggregate stat: filtered covering index →
aggregating view → `LEFT JOIN` + extra `splitOn` entry → new domain entity
field(s).

## 5. Docker dev/test database

|               | dev (`docker-compose.dev.yaml` / `docker-compose.db.yaml`)                                                      | test (`docker-compose.test.yaml`)  | min (`docker-compose.min.yaml`) |
| ------------- | --------------------------------------------------------------------------------------------------------------- | ---------------------------------- | ------------------------------- |
| Container     | `dev-env-sqlserver`                                                                                             | `test-env-sqlserver`               | `dev-env-sqlserver`             |
| Host port     | `1434:1433`                                                                                                     | none published — use `docker exec` | `1433:1433`                     |
| Image         | `mcr.microsoft.com/mssql/server:2025-CU10-ubuntu-24.04`                                                         | same                               | same                            |
| Edition       | `MSSQL_PID: "Express"`                                                                                          | same                               | same                            |
| SA password   | `${DB_PASSWORD}` from `.env.dev`                                                                                | `${DB_PASSWORD}` from `.env.test`  | `.env.dev`-derived              |
| Schema deploy | `schema-application` service, `sqlpackage /Action:Publish` against the `Biergarten.Database.Application` DACPAC | same                               | same                            |

Manual sqlcmd connection:

```sh
docker exec dev-env-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '${DB_PASSWORD}' -C
```

`docker-compose.prod.yaml` / `docker-compose.prod.migrate.yaml` /
`docker-compose.prod.seed.yaml` use `MSSQL_SA_PASSWORD` and are out of scope for
this skill — never connect to what they define.
