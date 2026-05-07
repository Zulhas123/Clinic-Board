# Clinic Board

Healthcare analytics & business intelligence platform (ASP.NET Core MVC + EF Core + SQL Server) following Clean Architecture, SOLID, and repository pattern.

## Features (current)

- Authentication (ASP.NET Core Identity)
- Dashboard summary (total revenue, CT/MRI counts)
- Master data: Organizations (CRUD)
- CSV imports:
  - Revenue CSV: `Date, Organization, Course(optional), OptionalTest(optional), Amount`
  - Utilization CSV: `Date, Organization, EquipmentType(CT/MRI), Count`
- JWT token endpoint for APIs: `POST /api/auth/token`

## Architecture

- `src/ClinicBoard.Domain`: Entities (core business data)
- `src/ClinicBoard.Application`: Abstractions (repositories, services contracts)
- `src/ClinicBoard.Infrastructure`: EF Core + Identity + implementations (repositories/services)
- `src/ClinicBoard.Web`: ASP.NET Core MVC presentation layer

## Run (local)

1. Ensure SQL Server is available (local instance or Docker).
2. Update the connection string in `src/ClinicBoard.Web/appsettings.json` or set environment variable:
   - `ConnectionStrings__SqlServer`
3. Run:
   - `dotnet run --project src/ClinicBoard.Web/ClinicBoard.Web.csproj`

Dev seed user (Development environment):
- Email: `admin@clinicboard.local`
- Password: `Admin1234`

## Run (Docker Compose)

- `docker compose up --build`
- App: `http://localhost:8080`
- SQL Server: `localhost:1433` (SA password in `docker-compose.yml`)

## Notes

- In Development the app calls `EnsureCreated()` to bootstrap the database schema automatically.
- For production, add EF Core migrations and use `Database.Migrate()` during deployment.

