---
title: Biergarten Pipeline — .NET CLI for generating seed data
description: 'Setup, usage, and architecture overview for the .NET seed-data generation
  pipeline.'
lastUpdated: 2026-12-28
tags:
  - pipeline
  - csharp
  - dotnet
  - llm
  - seed-data
---

A .NET 10 command-line pipeline that samples city records from local JSON,
enriches each with Wikipedia context, and generates bilingual brewery names and
descriptions plus locale-grounded user profiles via OpenAI, a local
OpenAI-compatible endpoint (Ollama, llama-server, LM Studio, vLLM), or a
deterministic mock. It writes to its own database, on the same SQL Server
instance as the app database, under the `Generated`/`Reference`/`Metadata`
schemas.

> **This pipeline produces AI-generated data.** It is not a source of truth for
> brewing techniques, cultural representation, or local-language accuracy. See
> [ethics-and-known-issues.md](../pipeline/ethics-and-known-issues/) for full
> documentation of limitations, hallucination patterns, and bias.

---

## Table of contents

- [How it fits the main app](#how-it-fits-the-main-app)
- [Quick start](#quick-start)
  - [Build](#build)
  - [Run](#run)
- [Docker](#docker)
- [Architecture](#architecture)
  - [Pipeline stages](#pipeline-stages)
  - [Key components](#key-components)
  - [Runtime behaviour](#runtime-behaviour)
- [Generated output](#generated-output)
  - [Saved prompts](#saved-prompts)
- [Tech stack](#tech-stack)
- [Fixture strategy](#fixture-strategy)
- [Repo layout](#repo-layout)
- [Code tour](#code-tour)
- [Next steps](#next-steps)

---

## How it fits the main app

The pipeline is a data ingestion layer. It sits outside the web app's request
path and writes seed records into a second database on the same SQL Server
instance (`PIPELINE_DB_NAME`), under the `Generated`, `Reference` and `Metadata`
schemas. The app database has its own schemas (`Auth`, `Brewery`, `Beer`, and so
on — see [Database](../web/database/)).

| Planned app area                 | Pipeline contribution                                                                             |
| -------------------------------- | ------------------------------------------------------------------------------------------------- |
| Brewery discovery and management | Sampled city records, localized names, long-form descriptions                                     |
| Beer reviews and ratings         | Stable brewery fixtures with enough context to anchor review pages                                |
| Social follow relationships      | Repeatable brewery entities for feeds, follows, and saved lists                                   |
| Geospatial brewery experiences   | Latitude, longitude, and country-level metadata                                                   |
| User accounts and profiles       | Locale-grounded names, bios, and an auth-ready email/date-of-birth pair for seeding real accounts |

**`Generated.Brewery`/`Generated.User`/`Generated.Beer` rows are loaded into
the app's own schema** (`Brewery.BreweryPost`, `Auth.UserAccount`,
`Beer.BeerPost`, and so on) by
`Biergarten.Pipeline.TransformLoad`, which runs the `Load.*` stored procedures
defined in `Biergarten.Database.ApplicationStaging` — see [Next
steps](#next-steps). Check-in, rating, and follow loading are unbuilt, since
the pipeline doesn't generate those entities yet.

---

## Quick start

### Build

Requirements: .NET 10 SDK. There's no model to download for `--mocked` runs, and
no local inference toolchain to build (no CMake, no GPU libraries) — every
backend talks to a chat endpoint over HTTP rather than running inference
in-process.

```bash
dotnet build apps/pipeline/src/Biergarten.Pipeline/Biergarten.Pipeline.csproj
```

Before each run, `--mocked` runs included, the pipeline's
own schema needs to be published to the target database — it's a separate SQL
Database Project (`Biergarten.Database.Pipeline`), published with `sqlpackage` the
same way as the main app schema (see [Database](../web/database/)):

```bash
dotnet build apps/database/Biergarten.Database.Pipeline/Biergarten.Database.Pipeline.sqlproj
dotnet tool install --global microsoft.sqlpackage
sqlpackage /Action:Publish \
  /SourceFile:apps/database/Biergarten.Database.Pipeline/bin/Debug/Biergarten.Database.Pipeline.dacpac \
  /TargetConnectionString:"Server=localhost;Database=<DB_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;Encrypt=true;TrustServerCertificate=true"
```

To create the production seed from an empty database, see
[Create the seed backup](../pipeline/seed-backup/).

### Run

Run from `apps/pipeline/src/Biergarten.Pipeline/` so that `locations.json`, `personas.json`, `forenames-by-country.json`,
`surnames-by-country.json`, `wikidata-names-by-country.json`,
`beer-styles.json`, and `prompts/` resolve relative
to the working directory.

```bash
cd apps/pipeline/src/Biergarten.Pipeline

dotnet run -- --mocked

dotnet run -- \
  --ollama --model llama3.1 --location-count 25 --temperature 1.0 --top-p 0.95

dotnet run -- \
  --openai --model gpt-4o-mini --location-count 25
```

#### CLI flags

| Flag                   | Purpose                                                                                                                                                                                                                         |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--mocked`             | Generate from fixed phrase catalogs. No model, no network.                                                                                                                                                                      |
| `--openai`             | Generate via the OpenAI API. Requires the `OPENAI_API_KEY` environment variable.                                                                                                                                                |
| `--ollama`             | Generate via a local OpenAI-compatible endpoint (Ollama, llama-server, LM Studio, vLLM). No API key needed.                                                                                                                     |
| `--model, -m`          | Model id, for example `gpt-4o-mini` or `llama3.1`. Default: `gpt-4o-mini`.                                                                                                                                                      |
| `--base-url`           | Overrides the backend's default endpoint, to reach llama-server, LM Studio, or vLLM instead of Ollama's default.                                                                                                                |
| `--prompt-dir`         | Directory holding the named prompt files. Required unless `--mocked` is set. Default: `Infrastructure/Generation/prompts`.                                                                                                      |
| `--location-count`     | How many cities to sample. One brewery and one user are generated per city. Default: `10`.                                                                                                                                      |
| `--beers-per-brewery`  | How many beers to generate for each brewery, each in a different style. Default: `3`.                                                                                                                                           |
| `--seed`               | Seeds the pipeline's own random choices, such as city sampling and beer styles. Model output, account IDs, avatars and passwords are new on each run. Omit for a different sample.                                              |
| `--temperature`        | Sampling temperature, 0 or more. Higher is more random. Omit to use the model's default.                                                                                                                                        |
| `--top-p`              | Nucleus sampling cutoff in (0, 1]. Omit to use the model's default. Reasoning models (gpt-5, o-series) reject this flag.                                                                                                        |
| `--truncate`           | Clear `Generated.*`, `Metadata.GenerationRequest`, `Metadata.GenerationBatch` and `Reference.City` before writing (`Metadata.SystemPrompt` is kept). Off by default so an accidental run can't discard an expensive generation. |
| `--connection-string`  | Pipeline database connection string. Falls back to `DB_CONNECTION_STRING`, then to `DB_SERVER`/`DB_NAME`/`DB_USER`/`DB_PASSWORD`.                                                                                               |
| `--skip-avatar-upload` | Skip the upload of avatar images to object storage. Use it when object storage is not available, such as in CI or when you create the seed backup.                                                                              |

`--mocked`, `--openai`, and `--ollama` are mutually exclusive; exactly one must
be given. `--openai`'s default endpoint is `https://api.openai.com/v1`;
`--ollama`'s is `http://localhost:11434/v1`; `--base-url` overrides either.

#### Running against llama.cpp (llama-server)

Install `llama-server` (shipped with llama.cpp) using one of the options from the
[llama.cpp install guide](https://github.com/ggml-org/llama.cpp/blob/master/docs/install.md):

| Platform        | Command                                                                                                          |
| --------------- | ---------------------------------------------------------------------------------------------------------------- |
| macOS and Linux | `brew install llama.cpp`                                                                                         |
| Windows         | `winget install llama.cpp` (Vulkan build)                                                                        |
| Any             | Download prebuilt binaries from the [releases page](https://github.com/ggml-org/llama.cpp/releases)              |
| Any             | Docker images, see the [llama.cpp Docker docs](https://github.com/ggml-org/llama.cpp/blob/master/docs/docker.md) |
| Any             | Build from source, which selects a specific GPU backend such as CUDA (see the llama.cpp build docs)              |

`llama-server` exposes an OpenAI-compatible API under `/v1`. Start it with a GGUF
model, then point `--ollama` at it with `--base-url`:

```bash
llama-server -m /path/to/model.gguf --port 8080 -c 8192 -ngl 99

cd apps/pipeline/src/Biergarten.Pipeline
dotnet run -- \
  --ollama --base-url http://localhost:8080/v1 --model local --location-count 25
```

- `-ngl 99` offloads all layers to the GPU; drop it for CPU-only runs.
- `-c` sets the context window; the prompts and JSON output need several thousand tokens.
- llama-server serves the one model it loaded, so `--model` takes any placeholder value.
- No API key is needed.

---

## Docker

`apps/pipeline/src/Biergarten.Pipeline/Dockerfile` builds and runs the generator CLI (a
two-stage build: `dotnet publish` on the SDK image, then the ASP.NET 10 runtime
image plus `libfontconfig1` for SkiaSharp; entrypoint `dotnet Biergarten.Pipeline.dll`).
`apps/database/Biergarten.Database.Pipeline/Dockerfile` builds and publishes the schema
dacpac, mirroring the Dockerfile pattern of `Biergarten.Database.Application`
exactly (`sqlpackage /Action:Publish` against `DB_SERVER`/`DB_NAME`/`DB_USER`/
`DB_PASSWORD`).

The dev, test and database-only compose files run both images as services, in
this order: `schema-pipeline`, then `pipeline` (`--mocked --truncate`), then
`pipeline-transform-load`. Each step waits for the previous one to exit
successfully. In the dev file, `api` also waits for the loader. CI also publishes both images. There's no GPU/RunPod story here: none of the three backends run inference
in-process, so there's nothing to containerize with CUDA or a bundled model.

---

## Architecture

### Pipeline stages

| Stage              | Implementation                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Load               | `ICuratedDataService` (`CuratedJsonDataService`) reads `locations.json` (joined to `citations.json`), `personas.json`, `forenames-by-country.json`, `surnames-by-country.json`, `wikidata-names-by-country.json`, and `beer-styles.json` (paths supplied via a `CuratedDataFilePaths` DTO) into typed records, caching each after its first load.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| Sample             | `PipelineOrchestrator.SampleCities()` samples `--location-count` locations per run (default `10`), through `ICitySamplingStrategy` (`RandomCitySamplingStrategy`: different cities at random, equal probability).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| Enrich             | `WikipediaEnrichmentService` reads the exact Wikipedia revision of each curated source of the city (city article, regional, country and continental beer articles, local-language articles). A source that cannot be read raises `EnrichmentException`. `--mocked` runs use `MockEnrichmentService` instead and skip Wikipedia entirely.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| Generate users     | Selects a persona (`IUserPersonaStrategy`: `RandomUserPersonaStrategy`) and samples a forename/surname pair per sampled city (skipping countries with no name data; a failed enrichment does not skip users), then `ChatClientDataGenerator` or `MockDataGenerator` produces a username, bio, and activity weight around the sampled name.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| Generate breweries | `BreweryBriefSelector` gives each brewery an opening subject, a building detail, an ending place, a brewing method, a founding year and a type. It uses every entry in each text list once before any entry repeats. `IFoundedYearStrategy` selects the year (`RandomFoundedYearStrategy`: random, 1960 to 2020), and `IBreweryTypeStrategy` selects the type (`ShuffledBreweryTypeStrategy`: each type once before any repeats). `ChatClientDataGenerator` puts them in the brewery prompt; `MockDataGenerator` does not use them. `ChatClientDataGenerator`/`MockDataGenerator` produces brewery names and descriptions in English and the local language, then `IAddressService.ReverseGeocodeAsync()` resolves a street address for the brewery's jittered coordinates. `IBreweryOwnerStrategy` selects the owner from the users that the run exported. `BreweryWebsite` builds a website under `example.com` from the English name; a name with no ASCII letter or digit fails that brewery. |
| Generate beers     | For each exported brewery, `IBeerStyleStrategy` (`RandomBeerStyleStrategy`) picks `--beers-per-brewery` distinct curated styles. `ChatClientDataGenerator` or `MockDataGenerator` then writes a name, description, ABV, and IBU for each. For model replies, `GenerationValidation.ValidateBeer` checks them against the style's ranges. Each model request lists the brewery's earlier beer names. The validator rejects a reply that repeats one, ignoring letter case and spaces at the start or end.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| Store              | `SqlServerExportService` writes each successful user, brewery, and beer straight into `Generated.User`/`Generated.Brewery`/`Generated.Beer`, tracking a `Metadata.GenerationBatch` row per entity type per run and a `Metadata.GenerationRequest` row per record. See [Saved prompts](#saved-prompts).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| Log                | `Microsoft.Extensions.Logging`'s simple console provider writes results and warnings to the console.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |

A failure for one city skips only the related record, and the pipeline
continues. A city without name data or with a failed user generation gets no
user. A city with a failed enrichment or brewery generation gets no brewery, and
it can still get a user. Users are generated and exported before
breweries, inside `PipelineOrchestrator.RunAsync()`.

These failures stop the run instead, because they affect every later record:

| Failure                                        | Raised as                                         | Example                                                                               |
| ---------------------------------------------- | ------------------------------------------------- | ------------------------------------------------------------------------------------- |
| The chat endpoint rejects or fails a request   | `GenerationEndpointException`                     | HTTP 400 for an unsupported parameter, a wrong model name or API key, a network fault |
| The pipeline database fails                    | `DbException`                                     | A lost connection                                                                     |
| The run exported no users to own its breweries | `InvalidOperationException`                       | No sampled city has name data                                                         |
| The owner strategy fails                       | The exception from the strategy                   | An error in a custom `IBreweryOwnerStrategy`                                          |
| Each requested beer fails                      | `InvalidOperationException`                       | Each model reply fails validation                                                     |
| The curated data has no personas               | `InvalidDataException`                            | An empty `personas.json`                                                              |
| `--beers-per-brewery` is more than the styles  | `InvalidOperationException`                       | A count larger than the list in `beer-styles.json`                                    |
| A curated data file is absent or invalid       | `FileNotFoundException` or `InvalidDataException` | A run from the wrong directory                                                        |

The CLI exits with code 1. If a batch is open, it is marked `Failed` with the message.
A model reply that fails validation after three attempts skips that record. If
each requested beer fails, the run stops.

### Key components

| Component                                | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| ---------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Program.cs`                             | Argument parsing (`System.CommandLine`) and the entry point. `Infrastructure/Hosting/HostApplicationBuilderExtensions.cs` holds the `Microsoft.Extensions.DependencyInjection` composition root.                                                                                                                                                                                                                                                                                                                                                              |
| `PipelineOrchestrator`                   | Samples cities, runs enrichment, and calls the user, brewery and beer stages in that order, passing the output of each stage to the next.                                                                                                                                                                                                                                                                                                                                                                                                                     |
| `BatchRunner`                            | Wraps each entity type's run in a `Metadata.GenerationBatch` that is marked `Running` → `Completed`, or `Failed` with the exception message recorded if generation throws. It also saves each request before the model call.                                                                                                                                                                                                                                                                                                                                  |
| `UserStage`, `BreweryStage`, `BeerStage` | Generate and export the users, breweries and beers of a run. Each stage takes the output of the stage before it as a parameter of `RunAsync`.                                                                                                                                                                                                                                                                                                                                                                                                                 |
| `CuratedJsonDataService`                 | Implements `ICuratedDataService`; takes a `CuratedDataFilePaths` DTO (locations/citations/personas/forenames/surnames/beer-styles paths, plus the locations and citations schema paths and the Wikidata names path) in its constructor and memoizes each `Load*()` result after its first call. There is no in-memory substitute — `--mocked` runs still read these JSON files from disk.                                                                                                                                                                     |
| `WikipediaEnrichmentService`             | Reads the pinned revision (`Citation.Revision`) of each entry in `City.Sources` from `https://{lang}.wikipedia.org/w/rest.php/v1/revision/{id}/html` and keeps the paragraph text (`WikipediaHtml.ToPlainText`). Caches each revision in the git-ignored `.cache/wikipedia/<lang>/<revid>.json`, so repeat runs make no requests. `MockEnrichmentService` is the no-network substitute used in `--mocked` runs.                                                                                                                                               |
| `ChatClientDataGenerator`                | Talks to any `Microsoft.Extensions.AI.IChatClient` — the same code path for `--openai` and `--ollama`. Requests schema-constrained JSON (`ChatResponseFormat.ForJsonSchema`) for the calls from `PrepareBrewery`, `PrepareUser`, and `PrepareBeer`, and retries malformed responses up to three attempts in total with the validation error replayed as corrective feedback.                                                                                                                                                                                  |
| `MockDataGenerator`                      | Uses stable FNV-hash-based output so the same city/persona/name input always produces the same brewery or user, and the same brewery and style always produce the same beer.                                                                                                                                                                                                                                                                                                                                                                                  |
| `NominatimAddressService`                | Reverse-geocodes each brewery's jittered coordinates into a street address (`AddressLine1`, `PostalCode`) via the public [Nominatim API](https://nominatim.openstreetmap.org), sharing a one-request-per-second rate limiter with `WikipediaEnrichmentService`. Falls back to a placeholder `AddressLine1` ("Address unavailable") and empty `PostalCode` when the lookup fails. `MockAddressService` is the no-network substitute used in `--mocked` runs. Only breweries get a resolved street address; users carry only a `CityID`, no coordinates at all. |
| `IBreweryOwnerStrategy`                  | Selects the user who owns each brewery. `HostApplicationBuilderExtensions` registers `RoundRobinBreweryOwnerStrategy`, which gives each brewery to the next exported user and starts again after the last user.                                                                                                                                                                                                                                                                                                                                               |
| `SqlServerExportService`                 | Writes each successful user, brewery, and beer into `Generated.User`/`Generated.Brewery`/`Generated.Beer`, inserts missing curated styles into `Reference.BeerStyle` once per run, and manages the `Metadata` tables: `GenerationBatch`, `GenerationBatchStatus`, `GenerationRequest`, and `SystemPrompt`.                                                                                                                                                                                                                                                    |
| Beer payloads                            | Beer payloads carry an LLM-generated name, description, ABV, and IBU. The ABV and IBU fall inside the range of the beer's curated style. Each row links to its `Generated.Brewery` and `Reference.BeerStyle` rows.                                                                                                                                                                                                                                                                                                                                            |
| Brewery/user payloads                    | Brewery payloads include English and local-language name and description fields, plus the resolved address and jittered coordinates. User payloads carry a sampled first/last name and gender, an LLM-generated username/bio/activity weight, and a programmatically generated (not LLM-authored) unique email and date of birth. Every row also carries a `GenerationRequestID`; that request row leads to the batch, which records the model and system prompt.                                                                                             |

### Runtime behaviour

| Component / behavior                            | Details                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| ----------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `WikipediaEnrichmentService`                    | Fetches one extract per curated source, in the order of `locations.json` `sources`. A revision text never changes, so a cache entry stays valid. A missing cache entry is a cache miss: the service fetches the revision and writes the entry. A corrupt entry, or one for another revision, is also a miss: the service logs a warning, fetches the revision again and overwrites the entry. A failed cache write logs a warning and returns the fetched text.                                                                                                                             |
| `GetLocationContextAsync()`                     | Throws `EnrichmentException` when the city has no sources, a revision request fails, or a revision has no paragraph text. The message has the city name, and the source URL when one source fails. The orchestrator logs the error and skips that city's brewery; the city still gets users, because the user prompt does not use the source text. The brewery prompt lists each extract under its IEEE citation. Each extract gets an equal share of `GenerationValidation.DefaultMaxTotalContextChars` (6,000 characters for all extracts), and at most `DefaultMaxContextChars` (2,000). |
| `ChatClientDataGenerator`                       | Validates model output as structured JSON (`GenerationValidation.ValidateBrewery`/`ValidateUser`/`ValidateBeer`). On validation failure it makes up to three attempts, replaying the previous error message in the next prompt so the model can self-correct.                                                                                                                                                                                                                                                                                                                               |
| `MockDataGenerator`                             | Uses stable hashes for repeatable output in demos and Storybook-style runs.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| `NominatimAddressService.ReverseGeocodeAsync()` | Shares a single `RequestThrottle` (one request per second) with `WikipediaEnrichmentService` through the `"rate-limited"` named `HttpClient` — the same global throttle serializes both kinds of lookup. Returns `null` (logged as a warning, not a skipped city) on failure or when no usable street address is present; the brewery is still generated and exported, just with a placeholder address.                                                                                                                                                                                     |
| `CuratedJsonDataService`                        | Memoizes each of `LoadCities()`, `LoadPersonas()`, `LoadForenamesByCountry()`, `LoadSurnamesByCountry()`, and `LoadBeerStyles()` independently the first time each is called, since `PipelineOrchestrator` owns a single `ICuratedDataService` instance for the whole run.                                                                                                                                                                                                                                                                                                                  |
| User generation                                 | Samples a forename/surname pair per city via `NameSampler.Sample()`, keyed by the city's ISO 3166-1 code. Countries present in `locations.json` but without both forenames and surnames in the merged name data are skipped, the same way a failed generation call skips a user; see [ethics-and-known-issues.md](../pipeline/ethics-and-known-issues/)'s Names-by-Country Dataset section.                                                                                                                                                                                                 |

---

## Generated output

Each successful run writes brewery rows into `Generated.Brewery`, user rows into
`Generated.User`, and beer rows into `Generated.Beer`, directly into the pipeline
database. The tables below show the brewery and user fields.

| Field                          | Meaning                                                                               |
| ------------------------------ | ------------------------------------------------------------------------------------- |
| `NameEn`/`DescriptionEn`       | Brewery name and description in English.                                              |
| `NameLocal`/`DescriptionLocal` | Brewery name and description in the local language.                                   |
| `AddressLine1`                 | Street address resolved via reverse geocoding, or a placeholder if resolution failed. |
| `PostalCode`                   | Postal code resolved via reverse geocoding, or empty if resolution failed.            |
| `Longitude`/`Latitude`         | Jittered coordinates within 5 km of the city centre.                                  |
| `PostedByUserAccountID`        | `UserAccountID` of the `Generated.User` row that owns the brewery.                    |
| `BreweryPostID`                | ID that the load gives the brewery post. The database assigns it.                     |

| Field                  | Meaning                                                                                |
| ---------------------- | -------------------------------------------------------------------------------------- |
| `FirstName`/`LastName` | Sampled forename/surname, copied from the curated name data (not LLM-invented).        |
| `Gender`               | Gender associated with the sampled forename in the source dataset.                     |
| `Username`             | Unique LLM-generated handle. A duplicate gets `_2`, `_3` and so on.                    |
| `Bio`                  | LLM-generated short biography.                                                         |
| `ActivityWeight`       | Relative check-in/activity weight, reserved for a future J-curve activity profile.     |
| `Email`                | Unique `@thebiergarten.app` address, generated programmatically from the sampled name. |
| `DateOfBirth`          | Randomized date of birth (age 19-48), generated programmatically.                      |

Both rows also carry `GenerationRequestID` and `GeneratedAt`, and both are tied
to a `CityID` in `Reference.City`. Users carry no coordinate pair at all — only the city
reference.

### Saved prompts

Each `Generated.User`, `Generated.Brewery`, and `Generated.Beer` row has a unique
`GenerationRequestID`. This ID leads to the prompts and the model:

| Table                        | Contents                                                                                                                     |
| ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| `Metadata.GenerationRequest` | One row per attempt to generate a record. It has the first user message (`UserPrompt`) and, after a failure, `ErrorMessage`. |
| `Metadata.GenerationBatch`   | The model and `SystemPromptID` for all requests of one entity type in a run.                                                 |
| `Metadata.SystemPrompt`      | One row per system prompt text. The SHA-256 `ContentHash` is unique, so batches with the same text share a row.              |

- The pipeline saves the request before it calls the model, so a failed request
  keeps its prompt. A database fault or a cancellation leaves the request
  `ErrorMessage` empty. The batch records a database fault, unless the fault also
  stops the write to the batch. After a cancellation, the batch stays `Running`
  ([#895](https://gitlab.com/aaronpo97/the-biergarten-app/-/issues/895)).
- `UserPrompt` contains the first user message only. It does not contain
  rejected replies or correction messages from retries.
- Both prompts are `NULL` for `--mocked` runs.
- `--truncate` deletes the requests and batches, and keeps the system prompts.
- Brewery prompts contain Wikipedia extracts and their citations. A database
  backup contains this text too.

### Consumer data shape

| Field                                  | Why it matters                                     |
| -------------------------------------- | -------------------------------------------------- |
| `CityName`, `StateProvince`, `Country` | Human-readable location labels and page headings   |
| `Iso3166_1`, `Iso3166_2`               | Filtering, regional grouping, locale matching      |
| `Longitude`, `Latitude`                | Map pins and nearby brewery views (breweries only) |
| `LocalLanguagesJson`                   | Locale-aware copy selection                        |
| `NameEn`, `DescriptionEn`              | Default English display content                    |
| `NameLocal`, `DescriptionLocal`        | Local-language display content                     |

---

## Tech stack

- .NET 10
- Dapper and `Microsoft.Data.SqlClient` for data access
- `Microsoft.Extensions.AI` / `Microsoft.Extensions.AI.OpenAI` — one chat client
  abstraction for OpenAI and any OpenAI-compatible endpoint (Ollama,
  llama-server, LM Studio, vLLM)
- `Microsoft.Extensions.Hosting` for configuration and DI
- `Microsoft.Extensions.Http` for named/rate-limited `HttpClient`s
- `System.CommandLine` for argument parsing
- Spectre.Console for the summary table printed at the end of a run
- SQL Server, via a `Biergarten.Database.Pipeline` SQL Database Project published
  with `sqlpackage` — the same tooling the main app schema uses (see
  [Database](../web/database/))

> **Code style:** C# follows csharpier, 4-space indent, 100 columns, same as the
> rest of the .NET code.

---

## Fixture strategy

- `--mocked` for stable fixtures, repeatable screenshots, and Storybook-style
  runs. `IDataGenerator`, `IEnrichmentService`, and `IAddressService` swap to
  mock implementations, but `ICuratedDataService` still reads the real JSON
  fixtures from disk — there's no in-memory substitute for it today.
- `--openai`/`--ollama` when geographically grounded content matters for demos.
- Keep `locations.json` structured enough to support discovery and future
  filtering.
- `personas.json`, `forenames-by-country.json`, `surnames-by-country.json`,
  `wikidata-names-by-country.json`, and
  `beer-styles.json` are curated/vendored fixture data, not LLM-generated; see
  [ethics-and-known-issues.md](../pipeline/ethics-and-known-issues/)'s
  Names-by-Country Dataset section for provenance.
- Treat `Generated`/`Reference` rows as seed material for the app's brewery and
  user domains, not production data. `Biergarten.Pipeline.TransformLoad` loads
  brewery, user, geography, beer style, and beer rows into the app's own schema
  today. Check-in, rating, and follow data has
  nothing to generate or load (see [Next steps](#next-steps)).

---

## Repo layout

| Path                                                                                                   | Purpose                                                                                                                                                                                                                                                                                          |
| ------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `apps/pipeline/src/Biergarten.Pipeline/`                                                               | The generator CLI: models, services, and orchestration.                                                                                                                                                                                                                                          |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/locations.json`                               | Curated city input (2,488 cities in 159 countries, 250 in Canada), copied to the build output. Each city lists citation IDs in `sources` (Wikipedia `oldid` permalinks), `location_sources` and `postal_code.sources`. Schema: `Json/schemas/locations.schema.json`.                             |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/citations.json`                               | IEEE citations keyed by citation ID (4,930 entries), copied to the build output. Schema: `Json/schemas/citations.schema.json`.                                                                                                                                                                   |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/schemas/*.schema.json`                        | JSON Schemas for `locations.json` and `citations.json`, copied to the build output. `CuratedJsonDataService.LoadCities` validates both files against them before it maps any city, and also checks that each `wp:<lang>:<revid>` ID agrees with its language, revision ID and `oldid` permalink. |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/personas.json`                                | Curated user persona archetypes, copied to the build output.                                                                                                                                                                                                                                     |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/forenames-by-country.json`                    | Vendored (CC0) forename data by ISO 3166-1 country code.                                                                                                                                                                                                                                         |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/surnames-by-country.json`                     | Vendored (CC0) surname data by ISO 3166-1 country code.                                                                                                                                                                                                                                          |
| `apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/wikidata-names-by-country.json` | Wikidata (CC0) names for the country lists that the vendored files do not have.                                                                                                                                                                                                                  |
| `.../Biergarten.Pipeline/Infrastructure/CuratedData/Json/beer-styles.json`                             | Curated beer style reference data, copied to the build output.                                                                                                                                                                                                                                   |
| `.../Biergarten.Pipeline/Infrastructure/Generation/prompts/`                                           | System prompts used by `ChatClientDataGenerator`.                                                                                                                                                                                                                                                |
| `apps/database/Biergarten.Database.Pipeline/`                                                          | SQL Database Project for the `Generated`/`Reference`/`Metadata` schemas.                                                                                                                                                                                                                         |
| `apps/database/Biergarten.Database.ApplicationStaging/`                                                | SQL Database Project owning the `Load` schema: cross-database synonyms into the pipeline database, plus the stored procedures that load its rows into the app schema.                                                                                                                            |
| `apps/pipeline/src/Biergarten.Pipeline.TransformLoad/`                                                 | Console app that runs the `Load.*` stored procedures against the app database (and, when restoring from a backup, re-uploads generated avatars).                                                                                                                                                 |
| `apps/pipeline/tests/Biergarten.Pipeline.Tests/`                                                       | Unit and live-database tests for the pipeline.                                                                                                                                                                                                                                                   |
| `docs/pipeline/diagrams/`                                                                              | Architecture and pipeline diagrams.                                                                                                                                                                                                                                                              |
| `docs/pipeline/ethics-and-known-issues.md`                                                             | Ethics, bias, hallucination analysis, mitigations.                                                                                                                                                                                                                                               |

---

## Code tour

Paths below are relative to `apps/pipeline/src/Biergarten.Pipeline/`.

| Path                          | Purpose                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Program.cs`                  | Argument parsing and entry point. `Infrastructure/Hosting/HostApplicationBuilderExtensions.cs` is the DI composition root.                                                                                                                                                                                                                                                                                                                                                                                                                            |
| `Domain/Models/`              | Domain records, grouped by entity (`Cities/`, `Breweries/`, `Users/`, `Beers/`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `Infrastructure/Cli/`         | `PipelineCommand` — flag definitions and `ApplicationOptions` binding.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| `Infrastructure/Options/`     | `ApplicationOptions`, `GeneratorOptions`, `PipelineOptions`, `GeneratorBackend`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `Infrastructure/CuratedData/` | `ICuratedDataService`/`CuratedJsonDataService`, and the free-function `NameSampler`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| `Infrastructure/Enrichment/`  | `IEnrichmentService`/`WikipediaEnrichmentService`/`MockEnrichmentService`, and the shared `RateLimitingHandler`.                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| `Infrastructure/Addresses/`   | `IAddressService`/`NominatimAddressService`/`MockAddressService`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| `Infrastructure/Generation/`  | `IDataGenerator`/`ChatClientDataGenerator`/`MockDataGenerator`, `GenerationValidation`, and `prompts/`.                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| `Infrastructure/Export/`      | `IExportService`/`SqlServerExportService`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| `Orchestration/`              | `PipelineOrchestrator`, `BatchRunner`, `BatchCounts`, `EnrichedCities`, `PipelineServices`, `PipelineStrategies`, `CoordinateJitter`, `UserIdentity`, `BreweryBriefSelector`, `BreweryWebsite`, `IBreweryOwnerStrategy`, `RoundRobinBreweryOwnerStrategy`, `ICitySamplingStrategy`, `RandomCitySamplingStrategy`, `IUserPersonaStrategy`, `RandomUserPersonaStrategy`, `IBeerStyleStrategy`, `RandomBeerStyleStrategy`, `IFoundedYearStrategy`, `RandomFoundedYearStrategy`, `IBreweryTypeStrategy`, `ShuffledBreweryTypeStrategy`, `PipelineResult`. |
| `Orchestration/Stages/`       | `UserStage`, `BreweryStage`, `BeerStage`, `UserStageResult`, `BreweryStageResult`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |

---

## Next steps

The pipeline currently produces city-aware brewery, user, and beer records in its own
`Generated`/`Reference` schemas.

For the detailed engineering breakdown of what's needed to reach the fuller
architecture — check-in/rating/follow generation, a policy/strategy layer,
and concurrency — see [Roadmap](../pipeline/roadmap/).

### Loading pipeline output into the app's schema

`Biergarten.Pipeline.TransformLoad` connects to the app database and runs
the `Load.*` stored procedures defined in
`Biergarten.Database.ApplicationStaging`, in order, in one transaction. They read `Generated.Brewery`/
`Generated.User`/`Generated.Beer`/`Reference.City`/`Reference.BeerStyle` from
the pipeline database through cross-database synonyms (`Load.StagingBrewery`,
`Load.StagingUser`, `Load.StagingBeer`, `Load.StagingCity`,
`Load.StagingBeerStyle`) and inserts them straight into the app's own domain
tables (`Auth.UserAccount`, `Auth.UserCredential`, `Social.UserProfile`,
`Social.UserAvatar`, `Media.Photo`, `Geolocation.*`, `Brewery.BreweryPost`,
`Brewery.BreweryPostLocation`, `Beer.BeerStyle`, `Beer.BeerPost`) with plain T-SQL — there's no MediatR or
`Features.*` repository involved in this path. See
[Roadmap §10](../pipeline/roadmap/#10-load--etl-generatedreference--app-schema)
for the details. Check-in, rating, and follow loading are unbuilt, since the
pipeline doesn't generate those entities yet.

The load is idempotent: each procedure inserts only the rows that are not in
the app schema yet, matched by the key of each table, so a re-run adds only new
data. See
[Roadmap §10](../pipeline/roadmap/#10-load--etl-generatedreference--app-schema)
for the key of each table.

### Beer generation

Done: each exported brewery gets `--beers-per-brewery` beers, each in a distinct
curated style, with a name, description, ABV, and IBU that fit the style.
Beers link back to their brewery, and through it to the city.
`Load.LoadBeers` loads them into `Beer.BeerPost`.

To do: color, aroma notes, and food pairing hints. Keep style coverage wide enough to exercise search, sort, and
category filters.

### Check-in system

Produce timestamped check-in events between users and breweries. Use a J-curve
activity profile: a small set of users accounts for most check-ins, the rest
appear occasionally. Add bursty behaviour around weekends and travel periods.

### Beer ratings

Generate rating events with a strong positive skew and a long tail of lower
scores. Avoid uniform distributions. Attach timestamps and user IDs so the app
can compute averages, trends, and per-style comparisons.
