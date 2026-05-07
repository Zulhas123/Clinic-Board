# Clinic Board

Clinic Board is a healthcare analytics & business intelligence platform for medical institutions (initially targeted at Japanese health screening workflows). The system focuses on revenue analytics, optional test analysis, CT/MRI utilization tracking, and operational reporting.

Built with ASP.NET Core MVC, Entity Framework Core, SQL Server, Clean Architecture (Domain/Application/Infrastructure/Web), SOLID, dependency injection, async APIs, and repository pattern.

## Implemented Features (current)

- User authentication (ASP.NET Core Identity)
  - Register / Login / Logout
  - Dev seed admin user (Development only)
- Dashboard (MVC)
  - Summary cards: Total revenue, CT count, MRI count
  - Date range filter (from/to)
- Master data management (MVC)
  - Organizations CRUD (create/edit/delete/list)
- CSV import (MVC)
  - Revenue CSV import + import report
  - Utilization CSV import + import report
  - Import history stored in database
- API authentication (JWT)
  - `POST /api/auth/token` to generate an access token (requires a configured signing key)

## Planned Features (from SRS / next)

- Screening course management
- Optional test management
- Revenue analysis views and reports
- Utilization analysis views and reports
- Organization/group analysis
- Statistical reporting
- Export reporting (PDF/Excel/CSV)
- Audit logging and role-based access control expansions
- Future integration: API sync + realtime/AI analytics (later scope)

## Tech Stack

- ASP.NET Core MVC (`src/ClinicBoard.Web`)
- Entity Framework Core + SQL Server provider (`src/ClinicBoard.Infrastructure`)
- ASP.NET Core Identity (EF stores)
- JWT Bearer authentication (for API endpoints)
- Docker Compose for local SQL Server + app containerization

## Solution Structure (Clean Architecture)

- `src/ClinicBoard.Domain`: Domain entities (core data model)
- `src/ClinicBoard.Application`: Interfaces/abstractions (repository + services contracts)
- `src/ClinicBoard.Infrastructure`: EF Core DbContext, Identity models, repositories, service implementations, DI wiring
- `src/ClinicBoard.Web`: MVC UI, controllers, views, API endpoints, app composition

## Dependencies (NuGet)

Installed via project references and package references (see `.csproj` files):

- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Design` (build-time/design-time)
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- `Microsoft.AspNetCore.Authentication.JwtBearer`

## Configuration

Primary settings live in:
- `src/ClinicBoard.Web/appsettings.json`

Environment variable overrides (recommended):
- `ConnectionStrings__SqlServer`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__SigningKey` (must be a strong secret; recommended 32+ chars)

Default connection string (dev) expects SQL Server on `localhost,1433` with `sa` user.

## Run Process (Local)

1. Start SQL Server (choose one option):
   - Option A: Use Docker SQL Server (recommended)
   - Option B: Use an existing local SQL Server instance and update `ConnectionStrings__SqlServer`
2. Set `Jwt__SigningKey` if you want to use `POST /api/auth/token` (otherwise the endpoint returns a configuration error).
3. Run the web app:
   - `dotnet run --project src/ClinicBoard.Web/ClinicBoard.Web.csproj`
4. Open the UI in your browser (Kestrel will print the URL).

Development seed user (Development environment only):
- Email: `admin@clinicboard.local`
- Password: `Admin1234`

## Run Process (Docker Compose)

1. Start everything:
   - `docker compose up --build`
2. Open:
   - Web: `http://localhost:8080`
   - SQL Server: `localhost:1433`

## CSV Formats

Revenue CSV (columns):
- `Date, Organization, Course(optional), OptionalTest(optional), Amount`

Utilization CSV (columns):
- `Date, Organization, EquipmentType(CT/MRI), Count`

## Database Initialization

- In Development, the app calls `EnsureCreated()` at startup to bootstrap the schema automatically.
- For production, switch to EF Core migrations + `Database.Migrate()` (recommended deployment approach).
