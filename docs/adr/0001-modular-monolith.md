# ADR-0001 · Modular monolith

- **Status:** Accepted
- **Date:** 2026-12-03

## Context

The product starts from scratch, the team is one person, and the reference system uses a monolithic architecture.

## Decision

One repository, one process, one deployment. The ASP.NET Core backend exposes the API and, in production, also serves the React build from the same origin.

The code is organized **by module/feature** (`Buildings`, `Residents`, `Access`, `Elevators`), with clear boundaries between them.

## Alternatives considered

- **Microservices:** add operational complexity (networking, deployments, observability, consistency) with no benefit at this scale.
- **Separate frontend and backend deployments:** viable, but requires CORS and cross-site cookies, plus one more deployment.

## Consequences

- **Performance:** no worse, even better, because there are no network calls between services. At this scale the bottleneck is the database.
- The risk is coupling between modules. It is mitigated by organizing the code by feature, so a module can be extracted later if needed.
