# ADR-0009 · Data conventions

- **Status:** Accepted
- **Date:** 2026-12-11

## Decision

- **Primary keys:** `Guid` version 7 (`Guid.CreateVersion7()`), generated in the application.
- **Naming:** snake_case tables and columns via `EFCore.NamingConventions`.
- **Mapping:** one `IEntityTypeConfiguration<T>` per entity, next to the entity, applied with `ApplyConfigurationsFromAssembly`.
- **Dates:** `DateOnly` for calendar dates (tenancies, ownership), `DateTimeOffset` in UTC for timestamps.
- **Deletes:** cascade from a unit to its ownerships and tenancies; restrict when deleting a person who still owns or rents.

## Alternatives considered

- **Integer identity keys:** smaller and faster, but predictable in URLs (`/units/57` → try 58).
- **Random GUIDs (v4):** not enumerable, but they fragment B-tree indexes on insert.
- **Default PascalCase names:** they force quoted identifiers in every hand-written SQL query in Postgres.

## Consequences

- IDs can be created before saving, which is useful for the seed and for tests.
- SQL written by hand stays readable (`select * from units where building_id = ...`).