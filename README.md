# Generic .NET 10 + React Boilerplate (MedRepTracking foundation)

This repository is a reusable boilerplate foundation built from an existing .NET 10 + React codebase. It keeps the generic platform capabilities (auth/security, user management, dynamic RBAC, generic admin dashboard, audit infrastructure) and removes domain-specific business workflows.

## Retained Generic Capabilities

- Authentication & account security: register, login/logout, refresh token flow, password change/reset/forgot flows, email confirmation, 2FA, external login support (configurable), profile endpoints.
- Authorization: ASP.NET Identity + permission-based dynamic RBAC (roles, permissions, role-permission assignment, user-role assignment).
- Admin UI: dashboard, user management, roles & permissions.
- Backend architecture: ASP.NET Core Web API + EF Core + MediatR/CQRS-style feature organization.
- Infrastructure: validation, centralized error handling, logging, audit log infrastructure, file storage abstractions, database startup/migration/seeding options.

Business-specific MedRep/visit/expense/doctor request workflows were removed from the active product surface.

## Prerequisites

- .NET SDK 10.0 (project targets `net10.0`)
- Node.js + npm (for the `Client/` Vite/React app)
- SQL Server (local instance or reachable SQL Server)
- Optional: EF Core CLI (`dotnet tool install --global dotnet-ef`) for migration commands

## Repository Layout

- `Server/MedRepTracking.API` - ASP.NET Core Web API host/controllers/startup
- `Server/MedRepTracking.Core` - application logic (CQRS/MediatR, abstractions, validation, options)
- `Server/MedRepTracking.Entities` - entities/enums/domain models
- `Server/MedRepTracking.Infrastructure` - EF Core DbContext, repositories, migrations, seeding, services
- `Server/MedRepTrackingProject.slnx` - backend solution
- `Client/` - React + Vite frontend

## Backend Setup

### 1. Configure connection string and secrets

Set configuration via user-secrets or environment variables (do not commit secrets).

Required/important settings:
- `ConnectionStrings:DefaultConnection` - SQL Server connection string
- `Jwt:Secret` - JWT signing secret (required for token issuing/validation)
- `Jwt:Issuer`, `Jwt:Audience`, token lifetimes (defaults exist in `appsettings.json`)

Optional bootstrap admin (first SuperAdmin) seeding:
- `AdminDefaults:Email`
- `AdminDefaults:UserName`
- `AdminDefaults:Password`
- `AdminDefaults:FirstName`
- `AdminDefaults:LastName`

The admin seeder is idempotent and only creates the bootstrap user when the configured email does not already exist and all required `AdminDefaults` values are provided.

### 2. Database migrations

The repository contains a generic baseline migration:
- `Server/MedRepTracking.Infrastructure/Migrations/20261206204925_InitialGenericBoilerplateBaseline.cs`

Apply migrations (example):
```powershell
dotnet ef database update --project Server/MedRepTracking.Infrastructure --startup-project Server/MedRepTracking.API --context AppDbContext
```

### 3. Startup seeding

`DatabaseStartup` options (see `appsettings.json`):
- `DatabaseStartup:ApplyMigrationsOnStartup` (default `false`)
- `DatabaseStartup:RunSeedOnStartup` (default `true`)

Development config enables `RunSeedOnStartup` for local bootstrap. Seeding includes role/permission baseline and optional bootstrap SuperAdmin (only when `AdminDefaults` are configured).

### 4. Run the API

```powershell
dotnet run --project Server/MedRepTracking.API/MedRepTracking.API.csproj
```

Default local URLs are defined by the API project profile/configuration. In local smoke runs, the API was run on `http://localhost:5048`.

## Frontend Setup (`Client/`)

### 1. Configure environment

The client reads API settings from Vite env (`API_BASE_URL` / `HUB_API_URL`, with `VITE_*` fallbacks).

Example local `.env` values:
```env
API_BASE_URL=http://localhost:5048
HUB_API_URL=http://localhost:5048/hubs
```

### 2. Install and run

```powershell
cd Client
npm install
npm run dev
```

Vite dev server default is local (e.g. `http://localhost:5173`).

### 3. Build

```powershell
npm run build
```

## Generic Architecture Notes

- **CQRS/MediatR:** feature handlers/commands/queries under `Server/MedRepTracking.Core/Features/*`.
- **Auth/RBAC:** Identity-backed users/roles; permissions and role-permission assignments are dynamic and API-driven.
- **API surface:** generic controllers for auth/profile/users/roles/permissions/dashboard (and supporting services).
- **Frontend:** route config in `Client/src/routes/routeConfig.jsx`; API calls via `Client/src/api/*`; admin pages under `Client/src/pages/admin/*`.

## Security Notes

- Do not commit real secrets, JWT keys, or passwords.
- Configure the first SuperAdmin through environment/user-secrets, not source control.
- Review CORS, rate limits, external auth providers, and production secrets before any real deployment.

## Local Verification Status (this workspace)

- Backend build: passed (`dotnet build Server\MedRepTrackingProject.slnx -v minimal`).
- Frontend build: passed (`npm run build` in `Client/`).
- EF migration list: passed (single generic baseline migration).
- Runtime smoke/E2E: partial (admin login/dashboard/users/roles UI and RBAC checks verified locally; some flows remain not fully E2E-tested).

See phase reports in conversation/history for detailed verification evidence and remaining limitations.
