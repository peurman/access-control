# ADR-0003 · Database: PostgreSQL

- **Status:** Accepted
- **Date:** 2026-12-03

## Decision

PostgreSQL 17:
- **Development:** a Docker container (`docker-compose.yml`) with a persistent volume.
- **Production:** Neon, free plan.

The same major version runs in both environments so they behave the same.

## Alternatives considered

- **SQL Server:** more common in corporate .NET shops, but heavier and with fewer free hosting options.

## Consequences

- EF Core provider: `Npgsql.EntityFrameworkCore.PostgreSQL`.
- On Windows, Docker Desktop requires WSL 2.
- Local credentials live in `.env`, which is not versioned; `.env.example` documents the variables.
