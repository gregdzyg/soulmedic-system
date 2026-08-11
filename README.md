# SoulMedic System

Cross-platform appointment management system for a mental health clinic. The project combines a React Native mobile application with a .NET 8 REST API and a SQL Server database.

SoulMedic was developed as a university business mobile application project. It covers a complete appointment flow instead of a single demo screen: users can register or sign in, browse specialists and services, find available dates, book and cancel appointments, while specialists can manage their availability and view scheduled visits.

## Highlights

- separate patient and specialist experiences
- registration and JWT-based sign-in
- passwords stored using ASP.NET Core's password hasher
- specialist and service discovery
- booking by service, specialization, specialist or nearest available date
- appointment history and cancellation
- specialist availability management
- REST API with Entity Framework Core migrations and seeded demo data
- provider and MediatR-based backend structure
- Dockerized SQL Server for local development

## Main user flows

### Patient

1. Register or sign in.
2. Browse specialists, specializations and services.
3. Compare offers and available dates.
4. Select a slot and confirm an appointment.
5. Review upcoming and previous appointments or cancel a visit.

### Specialist

1. Sign in with a specialist account.
2. Review upcoming appointments.
3. View and manage availability slots.

## Technology stack

| Area | Technologies |
| --- | --- |
| Mobile | React Native 0.85, React 19, TypeScript, React Navigation |
| Backend | .NET 8, ASP.NET Core Web API, Entity Framework Core, MediatR, Mapster |
| Security | JWT Bearer authentication, ASP.NET Core password hashing |
| Database | SQL Server 2022, EF Core migrations and data seeding |
| Local environment | Docker Compose, Swagger/OpenAPI |

## Architecture

```mermaid
flowchart LR
    Mobile["React Native mobile app"] -->|"HTTP / JSON + JWT"| Api["ASP.NET Core REST API"]
    Api --> Features["Commands, queries and providers"]
    Features --> Ef["Entity Framework Core"]
    Ef --> Db["SQL Server in Docker"]
```

The repository is organized into three main areas:

```text
soulmedic-system/
├── backend/SoulMedic/          # .NET API, migrations and Docker Compose
├── mobile/SoulMedicMobile/     # React Native application
└── docs/                       # domain model, use cases and project overview
```

## Run locally

### Requirements

- .NET 8 SDK
- Docker Desktop
- Node.js 22.13 or newer compatible release
- Android Studio with an Android emulator

### 1. Start SQL Server

```bash
cd backend/SoulMedic
docker compose up -d
```

The Compose file creates a local development database on port `1434`. Its credentials are intentionally development-only and must not be reused outside a local environment.

### 2. Configure and start the API

The JWT signing key is not committed to the repository. Provide a local key containing at least 32 bytes.

macOS/Linux:

```bash
cd backend/SoulMedic/SoulMedic.Api
Jwt__Key='replace-this-with-a-local-key-of-at-least-32-characters' dotnet run --launch-profile http
```

PowerShell:

```powershell
cd backend/SoulMedic/SoulMedic.Api
$env:Jwt__Key='replace-this-with-a-local-key-of-at-least-32-characters'
dotnet run --launch-profile http
```

At startup, the API applies EF Core migrations and creates demo data. Swagger is available at [http://localhost:5020/swagger](http://localhost:5020/swagger).

### 3. Start the Android application

```bash
cd mobile/SoulMedicMobile
npm ci
npm run android
```

The Android emulator connects to the host API through `http://10.0.2.2:5020`. The iOS simulator uses `http://localhost:5020`. A physical device requires replacing the development host in `src/services/apiService.ts` with the computer's local network address.

## Demo accounts

| Role | Email | Password |
| --- | --- | --- |
| Patient | `patient@soulmedic.pl` | `Test123!` |
| Specialist | `specialist@soulmedic.pl` | `Test123!` |

These accounts are created only as local seed data. Legacy plaintext values from an earlier tutorial stage are automatically converted to password hashes on the next API startup.

## Verification

Backend:

```bash
dotnet build backend/SoulMedic/SoulMedic.slnx
```

Mobile application:

```bash
cd mobile/SoulMedicMobile
npm test -- --runInBand
npm run lint
npx tsc --noEmit
```

The mobile test suite contains focused checks of the API client, including Bearer token propagation and error handling.

## Current scope

This is an educational portfolio project, not a production medical system. It demonstrates the core domain and end-to-end mobile workflow. Fine-grained authorization policies, production secret management, automated backend tests, notifications and payments remain outside the current scope.

More design context is available in [project overview](docs/project-overwiew.md), [use cases](docs/use-cases.md) and [domain model](docs/model-domain.md).
