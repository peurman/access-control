# ADR-0007 · Monorepo and local environment

- **Status:** Accepted
- **Date:** 2026-12-03

## Decision

A single repo with this structure:

```
access-control/
  backend/              .NET
  frontend/             React
  docs/                 vision, roadmap and ADRs
  docker-compose.yml    local Postgres
  Dockerfile            multi-stage: frontend build (Node) + .NET publish → a single image
  .github/workflows/    CI
```

Tooling (Windows):
- Git, .NET 10 SDK and Docker Desktop (WSL 2).
- Node 26 LTS managed with **fnm**; `.node-version` pins the repo's version.
- pnpm.
- Cursor.

Conventions:
- **Everything in the repo is in English**: code, comments, docs, commit messages and PRs.
- `.gitattributes` with `eol=lf`, so files behave the same on Windows and in Linux containers.
- `.editorconfig` generated with `dotnet new editorconfig`.

## Consequences

- A single `git clone` is enough to run everything.
- The root `Dockerfile` is the same one deployed to Render.
