# ADR-0005 · Hosting: Render (app) + Neon (database)

- **Status:** Accepted
- **Date:** 2026-12-03

## Context

The budget is zero or close to zero.

## Decision

- **App:** a Docker image on a free **Render** web service. Render has no native .NET runtime, but it accepts any Docker image.
- **Database:** **Neon** free plan (permanent, no credit card, 1 GB per project).

## Alternatives considered

- **Render's free Postgres:** expires after 30 days.
- **Railway:** the free plan includes very little monthly usage; anything useful requires a paid plan.
- **Azure:** would fit this stack well, but it has a cost.

## Consequences

- Render's free service spins down after 15 minutes without traffic and takes about a minute to wake up. Acceptable for a demo; noted in the README.
- A paid instance can be used later to avoid it.
