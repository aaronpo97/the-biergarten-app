---
title: Domain rules
description: 'Rules that keep the domain model out of the public API contracts, and the
  tests that enforce them.'
lastUpdated: 2026-12-28
tags:
  - architecture
  - domain
  - api-contracts
---

This document gives the rules for the domain model in the backend. It also
gives the test that enforces each rule.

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
| DR2  | No public contract names a domain entity. This includes types nested in a contract.         | `ContractBoundaryTests`                                        |
| DR3  | A query returns a dedicated DTO, never a domain entity.                                     | `ContractBoundaryTests`                                        |
| DR4  | Each slice maps between entities and DTOs in its mapper (`Dtos/*Mapper.cs`) or its handler. | Planned test                                                   |
| DR5  | Code in `apps/api` reports a failure with a `Biergarten.Api.Domain.Exceptions` type.        | `ExceptionBoundaryTests`                                       |

The tests are in
`apps/api/tests/Biergarten.Api.Features.Tests/Architecture/`. A test for DR4 is
planned.

DR1 keeps other code out of the domain. DR2 and DR3 keep the domain out of the
API. DR4 gives the one place where entities and DTOs meet. DR5 makes sure that
`GlobalExceptionFilter` gives each failure the correct status.

Sources: `.claude/rules/backend.md` (Architecture), `.claude/CLAUDE.md` (Errors
and fallbacks) and the architecture tests.

## Contract boundary (DR2 and DR3)

`ContractBoundaryTests` starts at each controller action, MediatR request and
result, notification and DTO. It examines properties, generic arguments and
element types at all depths. The failure message gives the path to the entity.

To use a domain value in a contract:

1. Add a contract record in the slice `Dtos/` folder. Give it the same JSON
   shape as the domain type, so that the clients see no change.

   ```csharp
   public record CoordinatesDto(double Latitude, double Longitude);
   ```

2. Use the contract record in the contract member.
3. Map between the contract record and the domain type in the slice mapper or
   the handler (DR4).

## Exception boundary (DR5)

`ExceptionBoundaryTests` reads the source files in `apps/api/src`. It fails for:

- a new exception whose type is not in `Biergarten.Api.Domain.Exceptions`
- a target-typed `throw new(...)`
- a `ThrowIf...` helper of an exception class

`ValidationException` passes, which includes the FluentValidation type.

| Exception                     | HTTP status |
| ----------------------------- | ----------- |
| `ValidationException`         | 400         |
| `UnauthorizedException`       | 401         |
| `ForbiddenException`          | 403         |
| `NotFoundException`           | 404         |
| `ConflictException`           | 409         |
| `InvariantViolationException` | 500         |
| `ConfigurationException`      | 500         |
| `EmailDeliveryException`      | 500         |

A 500 response has a generic message. Do not add a 500 type to
`StatusCodesByExceptionType`, because that map sends the exception message to the
client.

The rule applies to `apps/api`. The `libs/` projects are shared with the data
pipeline and throw .NET exception types, for example `InvalidOperationException`
from `ConfigurationHelpers`.
