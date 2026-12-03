# 00 · Vision and Scope

> A learning project: an end-to-end **access control web app for residential buildings** (backend, frontend, database, CI/CD and deployment). Every stage is documented.

## Goals

- Learn the full stack by running every step by hand.
- Ship a clean public repo: code, architecture decisions (ADRs) and a README that explains the *why*.
- Share the process stage by stage.

## Product

A solution to manage residential buildings and control who can go where:

- **Buildings and units**: towers, floors and apartments.
- **Residents**: owners and tenants of each unit.
- **Access control**: credentials (card, QR, PIN), access points (doors, amenities) and an event log.
- **Elevators**: which floors each credential can select.
- **Visitors**: temporary authorizations (later stage).
- **Resident mobile app**: out of scope for now; planned for the end.

## Roles

| Role | Responsibilities | Client |
|---|---|---|
| **Admin** | Manages one or more buildings: units, residents, credentials and rules | Web |
| **Security** (front desk) | Looks up residents, registers visitors, reviews the access log | Web |
| **Resident** | Views their credentials and authorizes visitors | Mobile (future) |

## Initial domain model

```
Building
  └─ Unit ── floor, number ("12B")
        ├─ Ownership ── Person + since + ownership %
        └─ Tenancy   ── Person + start/end date
Person ── first name, last name, document, email, phone
```

- A person can own several units, or own one unit and rent another.
- **Resident** = whoever lives in the unit: the tenant if there is an active tenancy, otherwise the owner.

Coming later: `Credential`, `AccessPoint`, `AccessRule`, `AccessEvent`, `ElevatorZone` and `Visitor`.

## Seed data

- **3** fictional buildings with **~100 units** each (25 floors × 4 apartments, A to D).
- Each unit has 1 or 2 owners; ~40% are rented, with 1 to 3 tenants.
- Generated with **Bogus** using a **fixed seed**, so the data is always the same and reproducible.
- All data is fake.

## Out of scope (for now)

- Mobile app.
- Real hardware integration (readers, turnstiles, elevator controllers): simulated through endpoints.
- Multi-tenancy with per-client branding: considered in the design, implemented later.

## Constraints

- Infrastructure cost: zero or close to zero (see ADR-0005).
- Development on Windows with Cursor.
