# ADR-0004 · Frontend: React 19 + Vite + TypeScript

- **Status:** Accepted
- **Date:** 2026-12-03

## Decision

| Need | Choice |
|---|---|
| Build / dev server | Vite |
| Language | Strict TypeScript |
| Routing | React Router |
| Server state | TanStack Query |
| Client state (if needed) | Zustand |
| Forms | React Hook Form + Zod |
| UI | Tailwind CSS + Radix (via shadcn/ui), with custom tokens as CSS variables |
| Tables | TanStack Table + server-side pagination |
| API types | Generated from OpenAPI (`openapi-typescript`) |
| Tests | Vitest + React Testing Library + MSW; Playwright for E2E |
| Package manager | pnpm |

## Consequences

- The code is organized by feature (`features/buildings`, `features/residents`), with a `shared/ui` folder for the design system.
- Tokens have three levels (primitive → semantic → component), which enables a per-client theme (white label).
