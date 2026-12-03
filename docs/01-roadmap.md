# 01 · Roadmap

> Every stage ends with something that works, plus its commit or PR.

| # | Stage | Deliverable | Status |
|---|---|---|---|
| 0 | **Decisions and documentation** | Vision, ADRs and this roadmap | ✅ |
| 1 | **Environment and repo** | Tooling on Windows; GitHub repo; Postgres in Docker | 🔄 |
| 2 | **Backend + database + seed** | .NET 10 API connected to Postgres; entities, migrations and a seed of 3 buildings × ~100 units; OpenAPI + Scalar | ⏳ |
| 3 | **Buildings, units and residents API** | Endpoints with pagination, filtering and search; validation; integration tests | ⏳ |
| 4 | **Auth and roles** | Identity with cookies; login and logout; Admin and Security roles | ⏳ |
| 5 | **Admin frontend** | React 19 + Vite; design system with tokens; login; lists and detail views; types generated from OpenAPI | ⏳ |
| 6 | **Access control and elevators** | Credentials, access points, rules, event log and a reader simulator; elevator zones | ⏳ |
| 7 | **CI/CD and deployment** | GitHub Actions; multi-stage Dockerfile; Render + Neon | ⏳ |
| 8 | **(Optional) Mobile app** | Resident app | ⏳ |

## How each stage works

1. What we build and why.
2. Steps with commands and code.
3. Verification checklist and commit.
4. Any new decision gets an ADR in `docs/adr/`.
