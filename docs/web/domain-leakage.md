---
title: Domain rules and current leaks
description: 'Rules that keep the domain model out of the public API contracts, and the
  places where the API breaks those rules today.'
lastUpdated: 2026-12-28
tags:
  - architecture
  - domain
  - api-contracts
---

This document gives the rules for the domain model in the backend. It also lists
the places where the code breaks those rules today.

## Terms

The **domain** is the `Biergarten.Api.Domain` project. It has two namespaces:

| Namespace                          | Contents                                                                    | Where the types can go                                                      |
| ---------------------------------- | --------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| `Biergarten.Api.Domain.Entities`   | Entities and value records, for example `BreweryPost` and `CoordinateData`. | Handlers, mappers and repositories. Not public contracts.                   |
| `Biergarten.Api.Domain.Exceptions` | Exception types, for example `NotFoundException` and `ConflictException`.   | All backend code. `GlobalExceptionFilter` maps each type to an HTTP status. |

A **public contract** is a type whose shape a client sees or sends. The API has
five contract surfaces:

| Surface                                                   | Example                                        |
| --------------------------------------------------------- | ---------------------------------------------- |
| Controller action signatures (return type and parameters) | `BreweryController.GetById`                    |
| Request bodies bound with `[FromBody]`                    | `CreateBreweryRequest`, `UpdateBreweryRequest` |
| MediatR commands and queries                              | `CreateBreweryCommand`, `GetBreweryByIdQuery`  |
| Response DTOs and the response envelope                   | `BreweryDto`, `ResponseBody<T>`                |
| Types nested in any of the above                          | `BreweryLocationDto`, `CreateBreweryLocation`  |

A **domain leak** is a public contract that names a type from
`Biergarten.Api.Domain.Entities`. A leak ties the JSON wire format to the domain
model. If an entity changes, the change breaks the API clients.

## Domain rules

| Rule | Statement                                                                                   | Enforced by                                                    |
| ---- | ------------------------------------------------------------------------------------------- | -------------------------------------------------------------- |
| DR1  | The domain does not depend on feature code, data-access code or ASP.NET Core.               | `SliceBoundaryTests.Domain_DependsOnNoFeatureOrDataAccessCode` |
| DR2  | No public contract names a domain entity. This includes types nested in a contract.         | Planned test                                                   |
| DR3  | A query returns a dedicated DTO, never a domain entity.                                     | Planned test                                                   |
| DR4  | Each slice maps between entities and DTOs in its mapper (`Dtos/*Mapper.cs`) or its handler. | Planned test                                                   |
| DR5  | Backend code reports a failure with a `Biergarten.Api.Domain.Exceptions` type.              | Planned test                                                   |

Architecture tests for DR2 to DR5 are planned. Each test goes in
`apps/api/tests/Biergarten.Api.Features.Tests/Architecture/`, next to
`SliceBoundaryTests`. The DR2 test must examine property types recursively,
because the current leaks are in nested types. Until these tests exist, use the
procedure in [How to find leaks](#how-to-find-leaks).

DR1 keeps other code out of the domain. DR2 and DR3 keep the domain out of the
API. DR4 gives the one place where entities and DTOs meet. DR5 makes sure that
`GlobalExceptionFilter` maps each failure to the correct status. An unmapped
exception, for example `ArgumentException`, gives a 500 response.

Sources: `.claude/rules/backend.md` (Architecture), `.claude/CLAUDE.md` (Errors
and fallbacks) and
`apps/api/tests/Biergarten.Api.Features.Tests/Architecture/SliceBoundaryTests.cs`.

## Current leaks (DR2)

The domain record `CoordinateData` is declared in
`apps/api/src/Biergarten.Api.Domain/Entities/BreweryPostLocation.cs` (line 3).
Three public contracts in the Breweries slice use this record:

| Contract member                     | File and line                                                                                      | Path from the controller                                                                                                                                                                                 |
| ----------------------------------- | -------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `BreweryLocationDto.Coordinates`    | `apps/api/src/Biergarten.Api.Features/Breweries/Dtos/BreweryDto.cs:22`                             | `BreweryController.GetById`, `GetAll`, `Create` and `Update` return → `ResponseBody<BreweryDto>` (or `ResponseBody<IEnumerable<BreweryDto>>`) → `BreweryDto.Location` → `BreweryLocationDto.Coordinates` |
| `CreateBreweryLocation.Coordinates` | `apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery/CreateBreweryCommand.cs:18` | `BreweryController.Create` parameter → `CreateBreweryRequest.Location` → `CreateBreweryLocation.Coordinates`                                                                                             |
| `UpdateBreweryLocation.Coordinates` | `apps/api/src/Biergarten.Api.Features/Breweries/Commands/UpdateBrewery/UpdateBreweryCommand.cs:22` | `BreweryController.Update` parameter → `UpdateBreweryRequest.Location` → `UpdateBreweryLocation.Coordinates`                                                                                             |

`CoordinateData` has two fields, `Latitude` and `Longitude`. The JSON shape of
the three members is `{ "latitude": ..., "longitude": ... }`. The leaks are one
level below the top-level contract types. A check that reads only the top-level
types does not find them.

`SliceBoundaryTests` does not find these leaks. The three tests in that file
check slice-to-slice, `Common`-to-slice and domain-outward dependencies.

## Other open violations (DR5)

Thirteen places throw an exception type that is not in
`Biergarten.Api.Domain.Exceptions`:

| File and line                                                                                              | Exception                   |
| ---------------------------------------------------------------------------------------------------------- | --------------------------- |
| `apps/api/src/Biergarten.Api.Features/Beers/Commands/CreateBeer/CreateBeerHandler.cs:41`                   | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Beers/Dtos/BeerDtoMapper.cs:21`                                      | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Beers/Dtos/BeerDtoMapper.cs:26`                                      | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Beers/Dtos/BeerDtoMapper.cs:31`                                      | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Breweries/Commands/CreateBrewery/CreateBreweryHandler.cs:50`         | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/BreweryRepository.cs:310`                       | `ArgumentException`         |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/CoordinateDataTypeHandler.cs:23`                | `NotSupportedException`     |
| `apps/api/src/Biergarten.Api.Features/Emails/Services/SmtpEmailProvider.cs:109`                            | `InvalidOperationException` |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs:32`                | `ArgumentException`         |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs:121`               | `ArgumentException`         |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedBreweryRepository.cs:225`               | `ArgumentException`         |
| `apps/api/src/Biergarten.Api.Features/Breweries/Repository/FeaturedDatesTypeHandler.cs:22`                 | `NotSupportedException`     |
| `apps/api/src/Biergarten.Api.Features/Breweries/BackgroundServices/FeaturedBreweryBackgroundService.cs:95` | `InvalidOperationException` |

The `CoordinateDataTypeHandler` exception is a guard against a programming
error. Dapper calls `SetValue` only if code binds a `CoordinateData` value as a
query parameter, and no code does this.

## How to remove a leak

1. Add a contract record in the slice `Dtos/` folder. Give it the same JSON
   shape as the domain type, so that the clients see no change.

   ```csharp
   public record CoordinatesDto(double Latitude, double Longitude);
   ```

2. Use the contract record in the contract member, in place of the domain type.
3. Map between the contract record and the domain type in the slice mapper or
   the handler (DR4).
4. Compare the JSON response before and after the change. If a property name
   changes, update the clients in `apps/web`.

## How to find leaks

No automated test checks DR2 today. A test is planned (see
[Domain rules](#domain-rules)). To find candidate files, search the contract
folders for the entities namespace:

```bash
grep -rln "Biergarten.Api.Domain.Entities" \
  apps/api/src/Biergarten.Api.Features/*/Controllers \
  apps/api/src/Biergarten.Api.Features/*/Commands \
  apps/api/src/Biergarten.Api.Features/*/Queries \
  apps/api/src/Biergarten.Api.Features/*/Dtos
```

The search also returns handlers and mappers, which can use entities (DR4). For
each file, examine only the public contract types. Then follow each contract
type to the types it holds.
