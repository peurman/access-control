# ADR-0006 · Authentication: ASP.NET Core Identity with cookies

- **Status:** Accepted
- **Date:** 2026-12-03

## Context

The frontend and the API share the same origin (ADR-0001).

## Decision

ASP.NET Core Identity with the session in an **HttpOnly cookie**, and the `Admin` and `Security` roles. The `Resident` role arrives with the mobile app.

## Alternatives considered

- **JWT:** will be needed for the mobile app. It can be added later as a second authentication scheme.
- **External provider (Auth0, Entra ID):** an unnecessary dependency and cost for this scope.

## Consequences

- No tokens in `localStorage`; standard CSRF protection.
- Permissions are always enforced in the backend; the frontend only hides or disables what a role cannot do.
