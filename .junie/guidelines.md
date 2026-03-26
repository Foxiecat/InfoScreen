# Project Guidelines

## Project Overview

RG15 is an ASP.NET Core solution targeting `net10.0`, with a Blazor-based client and a separate API server.

### Main components

- `Client/RG15.Client` – Blazor frontend (Razor components/pages, HTTP clients, authentication helpers, static assets in `wwwroot`).
- `Server/RG15.Api` – ASP.NET Core backend API with feature-based structure (`Features/Auth`, `Features/Firmaer`, shared utilities, middleware, EF migrations).
- `Database/Data` – project database-related files/data.

### Solution and infrastructure

- `RG15.slnx` – solution file for the client/server projects.
- `docker-compose.yml` – container orchestration/configuration for local infrastructure.
- `logs/` and `Server/RG15.Api/logs/` – runtime logs.

### Domain orientation (high level)

- The app centers around `Firma` management flows (create, edit, view, delete) and authentication.
- Client pages/components call backend endpoints through typed HTTP clients under `Client/RG15.Client/HttpClients`.
