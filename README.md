# Access Control

Access control system for residential buildings: a modular monolith built with ASP.NET Core (.NET 10), React 19 and PostgreSQL.

> A learning project, built stage by stage. Architecture decisions live in [`docs/`](docs/).

## Requirements

- .NET 10 SDK
- Node 26 (via fnm) + pnpm
- Docker Desktop

## Run the database

    cp .env.example .env   # then set your own password
    docker compose up -d