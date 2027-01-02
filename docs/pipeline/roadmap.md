---
title: Pipeline roadmap — closing the remaining domain gaps
description: "Engineering breakdown of what's left to build in the seed-data pipeline:
  check-in/rating generation, policy/strategy extraction, and concurrency."
lastUpdated: 2026-12-28
tags:
  - pipeline
  - roadmap
  - csharp
  - concurrency
---

Engineering breakdown of what's left to build in the seed-data pipeline, grouped
by layer, roughly in dependency order. The pipeline generates brewery, user and beer
records today; the gaps below are what stand between that and exercising the
rest of the app's domains (check-ins, ratings, follows) without live
data.

Everything in the pipeline runs sequentially today: sampling, enrichment,
generation, and export all happen as plain `async`/`await` calls inside
`foreach` loops on a single logical thread of execution. §6 covers what
concurrency would actually buy here and what it would take.

---

## 1. Domain models

`apps/pipeline/src/Biergarten.Pipeline/Domain/Models/`.

- [x] Each `UserRecord`, `BreweryRecord`, and `BeerRecord` has a
      `GenerationRequestId`. It identifies the `Metadata.GenerationRequest` row,
      which leads to the user prompt, batch, model, and system prompt.
- [x] `UserRecord` is
      `(City, SampledName, GeneratedUser, Email, DateOfBirth, GenerationRequestId, ...)`
      — the sampled name and the LLM-authored profile are separate fields;
      `GeneratedUser` (`Username`, `Bio`, `ActivityWeight`) never carries
      identity fields, those live on `SampledName` (`FirstName`, `LastName`,
      `Gender`) instead.
- [x] `SampledName` and `ForenameEntry` (`Name`, `Gender`) exist;
      `ICuratedDataService.LoadForenamesByCountry()` / `LoadSurnamesByCountry()`
      return flat per-country lists keyed by ISO 3166-1, and sampling is the
      free function `NameSampler.Sample(forenames, surnames, iso31661, random)`,
      not a service method.
- [x] `BeerStyle` (`StyleName`, `Description`, `WikipediaLink`, `MinAbv`,
      `MaxAbv`, `MinIbu`, `MaxIbu`) models curated style reference data and is
      exported once per run into `Reference.BeerStyle`. Generated beers link to
      it by style name.
- [x] `GeneratedBeer` (`Name`, `Description`, `Abv`, `Ibu`) is the LLM payload.
      `BeerRecord` carries it with its brewery id, `BeerStyle`, and
      `GenerationRequestId` to the export service. `ExportedBrewery` keeps the
      database id, city, and generated content of each exported brewery so the
      beer stage can attach to it.
- [x] Structured location context. `EnrichedCity.Context` holds one
      `SourceExtract` per cited Wikipedia revision, each with its `Citation`.
      Enrichment throws when a source cannot be read, so a brewery prompt never
      gets empty context.
- [ ] No `Completeness` classification. `GenerationValidation.PrepareRegionContext()`
      cuts each extract to an equal share of `DefaultMaxTotalContextChars` at a
      word boundary and does not record which extracts it cut.
- [ ] No `GeneratedCheckin`, `GeneratedRating`, or `GeneratedFollow` — check-in,
      rating, and follow generation don't exist.
- [x] `PipelineOrchestrator` keeps the `BreweryID` that `ProcessBreweryAsync`
      returns, as `ExportedBrewery` entries, so beer generation can
      foreign-key back to its brewery.
- [ ] Nothing captures the database-assigned integer `UserID` after insert.
      `ProcessUserAsync` returns it, but `PipelineOrchestrator` discards the
      result immediately. The run keeps each `UserRecord` with its provisioned
      `UserAccountId` (a `Guid`), which the brewery stage uses as the owner key.
      Check-in and rating generation need a key to foreign-key back to the user
      they decorate.

## 2. Data preloading

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/`, fixture files.

- [x] `ICuratedDataService` (`CuratedJsonDataService`) — `Load*()` methods take
      no arguments, return memoized `IReadOnlyList<T>`/
      `IReadOnlyDictionary<...>` results, and are backed by a
      `CuratedDataFilePaths` DTO bound once at construction.
- [x] `LoadBeerStyles()` reads `beer-styles.json` into `BeerStyle` records,
      wired into `Biergarten.Pipeline.csproj`'s copy-to-output items alongside the
      other fixtures.
- [x] `LoadPersonas()` / `personas.json`.
- [x] `LoadForenamesByCountry()` / `LoadSurnamesByCountry()` (two methods, not
      one combined call), parsing vendored CC0 data plus
      `wikidata-names-by-country.json` — see
      [ethics-and-known-issues.md](../../pipeline/ethics-and-known-issues/) for
      provenance. The vendored files keep their full country lists and unpaired
      names, which keeps per-forename gender and supports more countries. The
      Wikidata file fills gaps for countries in `locations.json`.
- [ ] No in-memory substitute for `CuratedJsonDataService`. `--mocked` runs
      still read the real JSON fixtures from disk; only `IDataGenerator`,
      `IEnrichmentService`, and `IAddressService` swap to mock implementations.
      This is fine as long as the fixtures stay small and always ship with the
      binary, but it means `--mocked` isn't fully offline-safe against a missing
      or malformed fixture file.

## 3. Policy / strategy layer

Partly built. Brewery ownership (`IBreweryOwnerStrategy`), beer style selection
(`IBeerStyleStrategy`), user persona selection (`IUserPersonaStrategy`), city
sampling (`ICitySamplingStrategy`), brewery founding year (`IFoundedYearStrategy`)
and brewery type (`IBreweryTypeStrategy`) are injectable strategy interfaces in
`Orchestration/`. Each has one implementation today. Context selection is inline:

- [ ] `WikipediaEnrichmentService.GetLocationContextAsync` reads the
      revisions that each city cites in `locations.json`; no `ContextStrategy`
      seam exists to vary the sources per entity type.
- [x] `PipelineOrchestrator.SampleCities()` calls `ICitySamplingStrategy`.
      `RandomCitySamplingStrategy` picks different cities at random. A weighted
      or stratified strategy needs a new class and one registration.
- [x] `IBeerStyleStrategy.SelectStyles` (`RandomBeerStyleStrategy`) picks `--beers-per-brewery` distinct
      styles per brewery, uniformly at random from the curated styles, using the
      run's seeded `Random`. It does not yet weight by persona
      `style_affinities` or by brewery character, because breweries carry no
      persona.
- [ ] No `CheckinDistributionStrategy` — a J-curve activity profile (a small set
      of users accounts for most check-ins) is the shape the eventual check-in
      system needs, not a uniform distribution.
- [ ] No `FollowGenerationStrategy`.

## 4. Data generation

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/`.

- [x] One `ChatClientDataGenerator` talks to any `Microsoft.Extensions.AI`
      `IChatClient` — the same code path serves `--openai` and `--ollama`, since
      both are OpenAI-compatible chat endpoints. Output is schema-constrained
      JSON via `ChatResponseFormat.ForJsonSchema`, so there is no grammar or
      chat-template compatibility concern to manage per model.
- [x] `MockDataGenerator` — deterministic FNV-hash-based output for `--mocked`,
      no model or network involved.
- [x] Retry: up to three attempts per call, with the rejected response and the
      validation error replayed into the conversation as corrective feedback
      (`GenerationValidation.ValidateBrewery`/`ValidateUser`).
- [x] `IDataGenerator` exposes `ModelName` and one system prompt per entity
      type. `PrepareUser`, `PrepareBrewery`, and `PrepareBeer` each return a
      `GenerationCall` that has the exact user prompt it will send. The
      orchestrator saves this prompt before it runs the call.
- [x] `PrepareBeer` and `BeerSystemPrompt` on `IDataGenerator`.
      `GenerationValidation.ValidateBeer` rejects a payload with a wrong key
      count, an empty or over-long (100 characters) name, an `abv` outside 0–67
      or with more than two decimal places, an `ibu` outside 0–120 or not a
      whole number, and an `abv` or `ibu` outside the style's own range. It also
      rejects a name that the brewery already uses, ignoring letter case and
      spaces at the start or end. The
      error text goes back to the model as corrective feedback.
- [ ] No `GenerateCheckinAsync`/`GenerateRatingAsync` on `IDataGenerator`.
- [x] `prompts/BEER_GENERATION.md` joins `prompts/BREWERY_GENERATION.md` and
      `prompts/USER_GENERATION.md`.
- [ ] No prompt templates for check-ins, ratings, or follows.

## 5. Export service

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Export/`.

- [x] `IExportService`/`SqlServerExportService` write directly into the
      `Generated`/`Reference`/`Metadata` schemas on SQL Server — there is no
      intermediate file; every run writes straight into the pipeline database
      (`PIPELINE_DB_NAME`), which is separate from the app database.
- [x] One `Metadata.GenerationBatch` row per entity type per run, tracking
      requested/generated/accepted/rejected counts and a
      Pending/Running/Completed/Failed status. `PipelineOrchestrator`'s
      `RunGenerationBatchAsync` helper marks the batch `Failed` (with the
      exception message recorded) if generation throws before completing,
      instead of leaving it stuck `Running` forever.
- [x] One `Metadata.GenerationRequest` row per attempt to generate a record,
      with the user prompt and any error. `Metadata.SystemPrompt` has one row
      per system prompt text, found by its SHA-256 hash. See
      [Saved prompts](../#saved-prompts).
- [x] `ExportBeerStylesAsync` inserts the curated styles that are not yet present,
      once per run, keyed by `StyleName` — safe to call on every run, not just the first.
- [x] `ProcessBeerAsync` writes `Generated.Beer` (`BreweryID` foreign key to
      `Generated.Brewery`, `BeerStyleID` foreign key to `Reference.BeerStyle`,
      `Abv`/`Ibu` check constraints). It resolves the style row by
      `StyleName` and throws `InvalidOperationException` naming the style if the
      row does not exist. `--truncate` clears and reseeds the table.
- [ ] No `ProcessCheckinAsync`/`ProcessRatingAsync`/`ProcessFollowAsync`, and
      no corresponding tables beyond what's listed above.
- [ ] Each `ProcessBreweryAsync`/`ProcessUserAsync` call opens and commits its
      own transaction. Fine at today's volumes (tens of records per run); would
      need batched commits if a run ever generates thousands of rows.
- [ ] `SqlServerExportService` holds exactly one `DbConnection` for the whole
      run. That's harmless today because every phase has a single SQL-writing
      stage active at a time, but it breaks as soon as Checkin and Follow
      generation run concurrently (§6): two `Task`s can't share one
      `DbConnection`'s transaction. Needs a small connection pool inside the
      export service — sized to the peak number of concurrent SQL workers (two,
      for Checkin+Follow), created via the already-cheap
      `ISqlConnectionFactory.CreateConnection()` — with each concurrent phase
      checking out its own pooled connection for the life of its batched
      transaction and returning it on commit. `_cityIds`
      (`SqlServerExportService`'s in-memory city-id cache) stays safe under this
      as long as no two pooled connections resolve city rows at the same time;
      worth a `ConcurrentDictionary` regardless so that invariant isn't silent.

## 6. Concurrency & orchestration

`apps/pipeline/src/Biergarten.Pipeline/Orchestration/`.

- [ ] Enrichment, user generation, and brewery generation each run as one
      sequential `foreach` loop in `PipelineOrchestrator` — nothing
      fans out per-city work concurrently, and user generation fully completes
      (including every export) before brewery generation starts.
- [ ] The Wikipedia (one call per uncached cited revision) and Nominatim (one call per brewery)
      lookups share a single process-wide `RequestThrottle`, gated to one
      request per second via the `"rate-limited"` named `HttpClient`. That's a
      strict serialization point regardless of how much of the rest of the
      pipeline could otherwise run in parallel — the .NET equivalent of standing
      up a dedicated geocode worker (§9) would be giving reverse geocoding its
      own rate budget, separate from Wikipedia's.
- [ ] This is the
      [Pipes and Filters pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/pipes-and-filters):
      an Orchestrator producer, an LLM worker, an optional Geocode worker, and a
      SQL worker, each a filter connected to the next by a `Channel<T>` pipe.
      Two of that pattern's standard considerations apply directly here: **error
      handling** — each filter has to decide whether a failure fails the whole
      pipeline or gets logged and skipped (today's per-city `try`/`catch` in
      `GenerateUsersAsync`/`GenerateBreweriesAsync` already does the latter, and
      that choice needs to carry over per-worker, not just per-city) — and
      **context and state** — any state a filter loads from outside its own
      channel (the city-context cache, the export connection) must be safe for
      whichever other filters touch it concurrently, which is exactly the
      shared-connection problem in §5.
- [ ] The pattern fits per-phase, not across the whole run. Inside a phase, the
      per-record steps are independent, run at very different speeds (LLM slow,
      SQL fast, geocoding rate-limited), and benefit from swappable filters
      (`MockDataGenerator` standing in for the real one) — exactly the Pipes and
      Filters case above. Across phases it doesn't: Follow generation needs the
      complete `userPool` to build a graph, so it can't stream record-by-record,
      and this is one process on one machine, so the pattern's cross-machine
      scaling benefit never applies — only its complexity cost would. Treat it
      as a hybrid: filters inside a phase, a synchronous barrier between phases,
      not one pipeline for the whole run.
- [ ] No shared `IFilter<TIn, TOut>` abstraction exists. In the planned
      design, the producer/LLM-worker/SQL-worker loops in Phases 0/1a/1b would
      be near-duplicates of each other (bounded-channel read/write, batch-size
      check, commit). A generic
      filter runner — reading and writing the channels, enforcing bounded
      capacity, retrying rate-limited calls with backoff, and applying one error
      policy (fail the batch vs. log-and-skip) — would serve all three with the
      same behavior.
- [ ] Routing decisions sit inline inside a worker's loop rather than as their
      own filter stage — `IBeerStyleStrategy.SelectStyles` runs as a step
      inside the beer loop in `GenerateBeersAsync`, not a filter ahead of it. The orchestrator's
      job should be wiring filters together, not performing selection logic
      itself.
- [ ] In the planned design, `userPool`/`breweryPool`/`beerPool` are mutable
      lists that one phase's SQL worker appends to and a later phase reads. The
      `Task.WhenAll` barrier between phases makes this safe. Today, sequential
      `await` calls order the `exportedUsers` and `exportedBreweries` lists.
      Treating each pool as a read-only snapshot handed to the next phase,
      rather than a
      mutable list a later phase could in principle still be appending to, would
      make that invariant explicit instead of relying on the barrier alone.
- [ ] The SQL writes are plain inserts. A retried `ProcessBreweryAsync`/
      `ProcessUserAsync` call after a successful commit fails on the unique
      `GenerationRequestID` constraint. Deriving a deterministic ID from the
      seed plus a natural key (city + generation order) and upserting on it
      would make retries safe, once §4's retry logic is ever allowed to
      retry past the LLM call into the SQL write. Turning Checkin/Rating into
      full filter pipelines, per-message seeded randomness (the actual fix for
      the `--seed` best-effort limitation below), and a dead-letter channel for
      failed geocode lookups are lower-priority variations on the same pattern —
      worth revisiting if throughput or reproducibility become real
      requirements, not before.
- [ ] `PipelineOrchestrator` draws from one `Random _random` instance for the
      whole run (`Orchestration/PipelineOrchestrator.cs:38-40`). With `--seed`,
      this is a seeded instance that only one caller at a time can use safely.
      Without `--seed`, it is `Random.Shared`, which is thread-safe. Once
      Checkin and Follow generation run
      as concurrent `Task`s (§6), both draw from `_random`; access needs at
      least a lock so it doesn't corrupt internal state, but no amount of
      locking keeps `--seed` byte-reproducible once two workers race for the
      next draw — the draw order depends on I/O scheduling, not just the seed.
      Treat `--seed` as best-effort (roughly similar runs) once this lands. In
      the sequential code today, `--seed` fixes the sampled choices, also in
      `--mocked` runs. Account IDs, avatar photo IDs, timestamps, and dates of
      birth can differ between runs.
- [ ] Users, breweries and beers each run in one sequential loop today: the
      LLM call and the SQL write for one record finish before the next record
      starts. Checkin and Rating generation, once built, would call
      `IDataGenerator.GenerateCheckinAsync`/`GenerateRatingAsync` the same way.
      At today's per-run volumes this is fine; it becomes the pipeline's
      throughput bottleneck if record counts grow large enough to matter, since
      every LLM round-trip blocks the next iteration instead of overlapping with
      export. A producer/LLM-worker/SQL-worker split is the fix, once the
      [Suggested build order](#suggested-build-order) reaches that stage.
- [x] `RunGenerationBatchAsync` already separates "begin the batch", "do the
      work", and "complete or fail the batch" into one reusable helper — the
      shape a future concurrent-per-phase run would hang off of, since the batch
      bookkeeping doesn't care whether `generate` runs one city at a time or
      fans out.

## 7. Enrichment

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Enrichment/`.

- [x] `WikipediaEnrichmentService` reads the exact Wikipedia revisions that
      each city cites: the city article, regional, country and continental beer
      articles, and local-language articles.
- [ ] No pre-warming. Every lookup happens lazily, the first time a sampled city
      needs it.
- [x] Revision caching. An in-run `Dictionary<WikipediaRevision, string>`
      fetches a shared country article once per run, and a file cache under
      `.cache/wikipedia/{lang}/{revid}.json` keeps revisions across runs.
      Cache writes use a unique temporary file, so concurrent runs do not
      collide.

## 8. Fixtures / build

`apps/pipeline/src/Biergarten.Pipeline/`, `Biergarten.Pipeline.csproj`.

- [x] `locations.json`, `citations.json`, the two JSON Schema files,
      `personas.json`, `forenames-by-country.json`, `surnames-by-country.json`,
      `wikidata-names-by-country.json`, `beer-styles.json`, and the prompt files
      all copy to the build output through
      `<Content Include="..." CopyToOutputDirectory="PreserveNewest" />` entries,
      and transitively into `Biergarten.Pipeline.Tests`'s output through the
      project reference.
- [x] Beer generation needs no new fixture: it reads the curated
      `beer-styles.json`, and `MockDataGenerator` derives each beer from the
      brewery and style.
- [ ] No fixture file yet for check-in or rating domain data.

## 9. Geocoding

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Addresses/`.

- [x] `IAddressService.ReverseGeocodeAsync(longitude, latitude)`,
      `NominatimAddressService` (public Nominatim API, over the shared
      rate-limited `HttpClient`, `null` on failure or no usable address), and
      `MockAddressService` (fixed placeholder for `--mocked`). Called once per
      brewery, after the brewery `GenerationCall` and before export, to resolve
      `BreweryAddress.AddressLine1`/`PostalCode`. Users are never geocoded —
      `Generated.User` carries only a `CityID`, no coordinates at all.
- [ ] Reverse geocoding runs inline in the same sequential brewery loop as
      generation and export. There's no separate stage, so Nominatim's
      one-second throttle (shared with Wikipedia, see §6) directly stalls
      brewery throughput; pulling it into its own stage only pays off once the
      pipeline has any concurrency to pull it into.

## 10. Load / ETL (`Generated`/`Reference` → app schema)

Built: loading is pure T-SQL, not a C# promoter. `Biergarten.Database.ApplicationStaging`
owns a `Load` schema holding cross-database synonyms (`Load.StagingBrewery`,
`Load.StagingCity`, `Load.StagingUser`, `Load.StagingBeerStyle`,
`Load.StagingBeer`) that point at the pipeline database's
`Generated`/`Reference` tables (`[$(PipelineDbName)].[Generated].[Brewery]`,
and so on — a second database on the same SQL Server instance, named by
`PIPELINE_DB_NAME`), plus the `Load.LoadGeography`/`Load.LoadUsers`/
`Load.LoadBreweries`/`Load.LoadBeerStyles`/`Load.LoadBeers`
stored procedures that read through those
synonyms and insert straight into the app schema (`Geolocation.*`,
`Auth.UserAccount`, `Brewery.BreweryPost`, `Brewery.BreweryPostLocation`,
`Beer.BeerStyle`, `Beer.BeerPost`) with plain SQL — joins for city resolution, the staged owner of each brewery, `NEWID()` for new keys, `geography::Point()` for coordinates. No
MediatR, no `Features.*` repository, no command/validator/notification layer:
the generated data doesn't need re-validating against user-input rules.

`Biergarten.Pipeline.TransformLoad` is the console app that drives this: it
connects to the app database and runs each `Load.*` procedure, in order, inside
one transaction. The procedure list and order are in its `Program.cs`. When a `pipeline.bak` file is present (the production path, see
below) it first restores the pipeline database from that backup, then
re-uploads each generated user's avatar directly through
`Biergarten.Storage.S3FileStorageProvider` (a direct instantiation,
not DI/MediatR) before running the load.

In
`docker-compose.dev.yaml`/`docker-compose.test.yaml`/`docker-compose.db.yaml`, `pipeline` (running `--mocked --truncate`
by default, since no LLM backend is configured locally) writes to the pipeline
database behind `schema-pipeline`, and
`pipeline-transform-load` depends on both `schema-application-staging`
and `pipeline` completing before it loads.

Production never runs the generator live. The seed is a native SQL Server
backup committed as `apps/pipeline/seed/Biergarten.Database.Pipeline.bak` (tracked with Git LFS).
To create it, see [Create the seed backup](../seed-backup/).
The `publish-pipeline-transform-load` CI job (`.gitlab/ci/publish.yml`)
pulls it with `git lfs pull` and bakes it as `pipeline.bak` into the
`pipeline-transform-load` image. In production,
`docker-compose.prod.migrate.yaml` publishes `schema-application` and
`schema-application-staging`, then `docker-compose.prod.seed.yaml`'s
`pipeline-transform-load` service (run as the sqlserver image's own
`mssql` UID/GID, 10001, so the backup file it writes into the shared
`biergartendata-prod` volume is readable by the engine restoring it) restores
that baked-in backup into the pipeline database, regenerates avatars into that
environment's object storage, and loads the result into the app database —
all inside `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Program.cs`;
there's no separate restore project.

- [x] The generator assigns one owner to each brewery. `PipelineOrchestrator`
      calls the injected `IBreweryOwnerStrategy` with the users that the run
      exported. `SqlServerExportService` writes the owner to
      `Generated.Brewery.PostedByUserAccountID`, which has a foreign key to
      `Generated.User`. `Load.LoadBreweries` copies this value to
      `BreweryPost.PostedByID`. It also copies the founding year and website, and
      finds the `BreweryType` row by the staged type name; a name with no match stops
      the load. `RoundRobinBreweryOwnerStrategy` is the
      registered strategy. If a run has breweries to generate but exported no
      users, the brewery batch fails.
- [ ] Add a strategy that weights the assignment by `Generated.User`'s activity
      data, the same bias a follow strategy (`FollowGenerationStrategy` in §3 and the planned diagrams, once follows are
      generated) would apply to in-degree instead. Exactly one owner per
      `BreweryPost`; no uniqueness constraint on the user side, so a single
      highly-active user owning several breweries is expected, not a bug.
- [x] `Load.LoadBeerStyles` copies each style name and description into
      `Beer.BeerStyle`. `Load.LoadBeers` loads `Generated.Beer` into
      `Beer.BeerPost`. `Generated.Brewery.BreweryPostID` is the ID of the brewery
      post in the app schema. `LoadBeers` finds the brewery through this ID and
      the style by name, and uses the `PostedByID` of the brewery post. If a brewery
      or style did not load, `LoadBeers` throws an error that names the first
      affected beer, and the load rolls back.
- [x] The load is idempotent. Each procedure inserts only the rows that are not
      in the app schema yet. It finds existing rows with these keys:

      | Target | Key |
      | --- | --- |
      | `Geolocation.Country` / `StateProvince` / `City` | `ISO3166_1` / `ISO3166_2` / `StateProvinceID` + `CityName` |
      | `Auth.UserAccount`, `UserCredential`, `Social.UserProfile` | `UserAccountID` (provisioned by the pipeline) |
      | `Media.Photo` / `Social.UserAvatar` | `PhotoID` / the profile has that photo or an active avatar |
      | `Brewery.BreweryPost` + `BreweryPostLocation` | `BreweryPostID` (assigned in the pipeline database) |
      | `Beer.BeerStyle` | `StyleName` |
      | `Beer.BeerPost` | `BrewedByID` + `Name` |

      A re-run against the same staged data adds no rows. A re-run after the
      pipeline adds data loads only the new rows. A re-run does
      not update an existing row, and it finds a brewery after a user edits its
      name or address. The load raises an error when the username or email of a
      user that is not loaded yet belongs to a different account.

      A regenerated pipeline database gives each user a new `UserAccountID` and
      each brewery a new `BreweryPostID`, and usernames and emails are unique only in one pipeline database. If it uses
      the username or email of a loaded account again, the load raises an error
      and rolls back. `--mocked` runs use a small set of usernames, so load
      regenerated `--mocked` data into an empty application database.

      Staged beers that have the same key load as one beer post, from the
      lowest staging `BeerID`. The load writes a warning with the number of
      skipped rows.

      `Biergarten.Pipeline.TransformLoad` takes an application lock
      (`sp_getapplock`) before it restores a backup, and holds it until the
      load ends. A second concurrent run fails immediately.

- [ ] Check-ins, ratings, and follows aren't loaded, because the pipeline does
      not generate them yet (§1–§9). Adding the matching stored procedures to the
      `Biergarten.Pipeline.TransformLoad` procedure list is the natural follow-on once those generation phases
      land.

---

## Suggested build order

1. Domain models (§1) and data preloading (§2) for whichever entity comes next
   (check-ins or ratings; beers are done) — nothing else compiles without
   these.
2. Export schema (§5) for that entity — so generation has somewhere to land
   output.
3. Policy/strategy layer (§3) and generator interface (§4) for that entity.
4. Concurrency/orchestration rewrite (§6) once there's enough per-city work
   (beers + check-ins + ratings, not just breweries + users) to make fanning it
   out worthwhile.
5. Enrichment cache pre-warming (§7) — most
   valuable once phases run concurrently and a slow first lookup can't hide
   behind sequential work elsewhere.
6. Extending promotion/ETL (§10) to check-ins, ratings, and follows as
   those phases land — the user/brewery promotion path already built is the
   template.
