---
title: 'Database Schema'
description: 'Entity-relationship diagrams for each SQL Server schema in the database.'
---

Six diagrams, one per SQL Server schema — mirrors the `Auth` / `Geolocation` /
`Media` / `Brewery` / `Beer` / `Social` schema split under
`apps/database/Biergarten.Database.Application/`. Every table except
`FeaturedBrewerySelectionStrategy`, `BreweryType`, `Country`, `StateProvince`, `City` and `BeerStyle` also has a `RowVersion ROWVERSION` column (optimistic concurrency), omitted below for
brevity. The `Social` diagram also draws the cover photo history and the profile location. For the tables that have no repository yet, see [Tables defined in
the schema but not yet wired to a feature
slice](../../database/#tables-defined-in-the-schema-but-not-yet-wired-to-a-feature-slice).

Boxes with no attribute list (e.g. `Photo` in the auth diagram) are owned by a
different schema and shown only to keep the relationship visible; see the
diagram named after that schema for its full definition.

## Auth (`Auth`)

```mermaid file=./database-schema/auth.mmd

```

## Social (`Social`)

```mermaid file=./database-schema/social.mmd

```

## Media (`Media`)

```mermaid file=./database-schema/media.mmd

```

## Geolocation (`Geolocation`)

```mermaid file=./database-schema/geolocation.mmd

```

## Brewery (`Brewery`)

```mermaid file=./database-schema/brewery.mmd

```

## Beer (`Beer`)

```mermaid file=./database-schema/beer.mmd

```
