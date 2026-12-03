# ADR-0008 · CI/CD with GitHub Actions

- **Status:** Accepted
- **Date:** 2026-12-03

## Decision

- **CI** on every PR: backend build and tests; frontend lint, type-check, tests and build.
- **CD:** every merge to `main` triggers an automatic deployment on Render.
- How EF Core migrations are applied in production is defined in stage 7.

## Alternatives considered

- **Azure DevOps:** more corporate, but adds nothing essential for learning.

## Consequences

- `main` is always deployable.
- Work happens on feature branches with PRs, even with a one-person team.
