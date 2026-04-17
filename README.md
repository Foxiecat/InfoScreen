# InfoScreen

A digital wayfinding and company directory application for displaying tenant information on info screens and kiosks. Built with a Blazor frontend and ASP.NET Core API backend.

## Features

- Company directory with search functionality
- Company detail pages (logo, floor, phone, email, map)
- Home page with image slider carousel
- Admin panel for managing companies (add, edit, delete)
- Kiosk mode for read-only public displays
- Vertical and horizontal layout modes
- Demo mode with example company data
- Customizable branding (name, tagline, colors)

## Tech Stack

| Layer      | Technology                    |
| ---------- | ----------------------------- |
| Frontend   | Blazor (WebAssembly + Server) |
| Backend    | ASP.NET Core (.NET 10)        |
| Database   | PostgreSQL 17                 |
| ORM        | Entity Framework Core         |
| Auth       | JWT                           |
| Containers | Docker & Docker Compose       |
| CI/CD      | GitLab CI                     |

## Project Structure

```
InfoScreen/
├── Client/                  # Blazor frontend
│   ├── InfoScreen/          # Main web app (components, pages, services)
│   ├── InfoScreen.Client/   # Shared WASM library
│   └── InfoScreen.Tests/    # Frontend tests
├── Server/
│   ├── InfoScreen.Api/      # ASP.NET Core API
│   └── InfoScreen.Api.Tests/# Backend tests
├── Database/
│   └── init.sql             # Database schema
├── docker-compose.yml
├── Dockerfile.Server
└── Dockerfile.Client
```

## Getting Started

### Prerequisites

- [Docker](https://docs.docker.com/get-docker/) and Docker Compose
- Or [.NET 10 SDK](https://dotnet.microsoft.com/download) for local development

### Running with Docker Compose

```bash
docker-compose up
```

This starts three services:

| Service  | URL                     |
| -------- | ----------------------- |
| Client   | <http://localhost:8081> |
| API      | <http://localhost:8080> |
| Database | localhost:5432          |

### Running Locally

```bash
# Restore dependencies
dotnet restore InfoScreen.slnx

# Run the API
dotnet run --project Server/InfoScreen.Api

# Run the Client (in a separate terminal)
dotnet run --project Client/InfoScreen/InfoScreen
```

### Running Tests

```bash
dotnet test Server/InfoScreen.Api.Tests/InfoScreen.Api.Tests.csproj
dotnet test Client/InfoScreen.Tests/InfoScreen.Tests.csproj
```

## Configuration

The following environment variables can be set in `docker-compose.yml` or via a `.env` file:

| Variable                | Default                  | Description                  |
| ----------------------- | ------------------------ | ---------------------------- |
| `POSTGRES_DB`           | `InfoScreenDb`           | Database name                |
| `POSTGRES_USER`         | `postgres`               | Database user                |
| `POSTGRES_PASSWORD`     | `postgres`               | Database password            |
| `KIOSK_MODE`            | `false`                  | Enable read-only kiosk mode  |
| `BRAND_NAME`            | `Northbound Directory`   | Display name shown in the UI |
| `BRAND_TAGLINE`         | `Wayfinding made simple` | Tagline shown in the UI      |
| `USE_EXAMPLE_COMPANIES` | `true`                   | Load demo data on startup    |

## License

MIT License - see [LICENSE](https://gitlab.com/Foxiecat/infoscreen/-/blob/main/LICENSE) for details.
