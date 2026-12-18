# Tektürk Sağlık – Health Management System (Backend API)

REST API for a health management system with patient, doctor and admin roles. It covers departments, appointments, examinations with diagnoses and prescriptions, and vaccination records.

Frontend: [tekturk-saglik-frontend](https://github.com/ekintekturk/tekturk-saglik-frontend)

## Features

- **Three roles** with JWT authentication: `Patient`, `Doctor`, `Admin`
- **Patients:** registration, profile, a detail view with appointments, diagnoses, prescriptions and vaccinations
- **Doctors and departments:** doctor registration and management; departments managed by admins
- **Appointments:** create, update, delete, list
- **Examinations:** a doctor completes an examination by recording a diagnosis and a prescription (medication, dosage, instructions)
- **Vaccination records**
- **Dashboard statistics**
- Demo accounts are protected from password changes

## Tech stack

| Layer | Technologies |
|---|---|
| Backend | C#, .NET 8, ASP.NET Core Web API, Entity Framework Core |
| Database | PostgreSQL |
| Auth | JWT bearer tokens, role-based authorization, salted password hashes |
| API docs | Swagger (with JWT support) in development |
| DevOps | Docker, GitHub Actions |

## Architecture

N-tier structure following Clean Architecture ideas:

```
Tekturk.Domain          → entities, DTOs, enums
Tekturk.Core            → generic repository base, result types, hashing
Tekturk.DataAccess      → data access layer (repositories)
Tekturk.Infrastructuree → EF Core entity configurations
Tekturk.Business        → services, business rules, JWT helper
Tekturk.API             → REST controllers, auth, Swagger and DI setup
```

## Running locally

**Requirements:** .NET 8 SDK, PostgreSQL

1. Set the database connection in `Tekturk.API/appsettings.json`, or with the environment variable `ConnectionStrings__DefaultConnection`.
2. Run the API. Pending migrations are applied automatically on startup.
   ```bash
   dotnet run --project Tekturk.API
   ```
3. Open Swagger at `/swagger` to try the endpoints.

The JWT key in `appsettings.json` is for local development only. In production, set it with the environment variable `Jwt__SecurityKey`.

## Deployment history

The system was first deployed on AWS with an RDS PostgreSQL database. To cut hosting costs it was then moved to a VPS, running in Docker containers and deployed by a GitHub Actions workflow over SSH. The live demo has been taken offline, so the workflow now runs only when triggered manually.
