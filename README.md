# UserManagementAPI

A full-stack user management application featuring a **C# / .NET** API, an **Angular** frontend, and **PostgreSQL** persistence. The project is designed to demonstrate clear separation of concerns, structured data flow between frontend and backend, and best practices for local configuration without exposing credentials.

## Overview

- **User management:** create, read, update, and delete (CRUD) operations exposed by the API and consumed by the web interface.
- **Separation of layers and UI:** domain logic and data access are isolated from the HTTP layer and the presentation layer, making the codebase easier to maintain and evolve.

## Architecture

### Backend (.NET / C#)

Organized into layers to decouple business rules, persistence, and API exposure:

- **API (`UserManagementAPI.API`):** controllers, routes, HTTP contracts, OpenAPI/Scalar documentation, and startup configuration.
- **Domain (`UserManagementAPI.Domain`):** entities, business rules, and core abstractions.
- **Infrastructure (`UserManagementAPI.Infrastructure`):** PostgreSQL data access, mappings, and external integrations.

### Frontend (Angular)

Structured with reusable **components** and dedicated services for HTTP communication, forms, UI state, and navigation, keeping the interface decoupled from server-side rules.

## Tech Stack & Versions

- **Backend:** C#, .NET 10 (SDK `10.0.100`), OpenAPI + Scalar
- **Frontend:** Angular 22 (CLI `22.0.5`, component-based architecture)
- **Database:** PostgreSQL

## Running Locally

### Prerequisites

- .NET SDK `10.0.100` (or compatible .NET 10 SDK)
- Node.js and npm compatible with Angular 22
- PostgreSQL running locally

### 1. Backend and Local Credentials

Real credentials are not committed to source control; `appsettings.json` keeps placeholders only (such as `CHANGE_ME`). From the project root, configure the connection string using **User Secrets**:

```bash
cd Backend/UserManagementAPI.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=UserManagementDB;Username=postgres;Password=YOUR_REAL_PASSWORD"
```

If the database has not been created yet or uses Entity Framework Core migrations, apply them before starting the API (install `dotnet-ef` globally if needed via `dotnet tool install --global dotnet-ef`):

```bash
dotnet ef database update
```

Start the API:

```bash
dotnet run
```

The API will be available at `http://localhost:5031`, with interactive API documentation via **Scalar** (when enabled in development).

### 2. Frontend (Angular)

In a new terminal, from the project root:

```bash
cd Frontend
npm install
npm start
```

The application will be available at `http://localhost:4200/`.

### Checks Before Running

- **API URL:** make sure the base URL configured in your Angular services/environments points to `http://localhost:5031`.
- **CORS:** verify that the backend CORS policy allows requests from the frontend origin (`http://localhost:4200/`).

## Security and Version Control

- Local secrets stay out of the repository via **User Secrets** (or environment variables).
- Build artifacts and local dependencies (`bin/`, `obj/`, `node_modules/`, `.angular/`, `dist/`) are ignored by Git.