# Insurer Backend (ASP.NET Core + EF Core + SQL Server)

This repository contains the backend API for the Policy Management exercise.

Focus: .NET 8 Web API, EF Core, repository pattern, async CRUD with transactions, and JWT-based API security. An SQL Server runs via Docker.

## Prerequisites

- .NET SDK 8.x
- Docker Desktop (or Docker Engine)

## Getting Started

1) Start SQL Server in Docker

```
docker compose up -d
```

This runs SQL Server on `localhost:1433` with SA password `Your_password123`.

2) Update the database (create schema)

The initial migration is already included in:

- `Insurer.Infrastructure/Persistence/Migrations/20250902_InitialCreate.cs`
- `Insurer.Infrastructure/Persistence/Migrations/InsurerDbContextModelSnapshot.cs`

Apply the migration from the solution root:

```
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef database update -p Insurer.Infrastructure -s Insurer.Api
```

Notes:
- The API uses the connection string `DefaultConnection` from `Insurer.Api/appsettings.json`.
- If you change the DB password/port, update the connection string accordingly.

3) Run the API

```
dotnet run --project Insurer.Api
```

Browse Swagger UI at http://localhost:5222/swagger (http profile) or https://localhost:7194/swagger (https profile).

## Authentication

JWT bearer authentication is configured for the API, but the Policies endpoints are currently open (no auth required) for development and testing.

- To re-enable auth for Policies, uncomment the attribute in:
  - `Insurer.Api/Controllers/PoliciesController.cs:11`
    - `// [Authorize]` → `[Authorize]`

You can still obtain a demo token (for other secured endpoints, if any):

1) Obtain a token

```
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Password123!"
}
```

2) Use the token

Copy the `token` from the response and set it in the `Authorize` dialog in Swagger (as `Bearer <token>`) or add header `Authorization: Bearer <token>` to requests.

## API Endpoints

- GET `/api/policies?pageNumber=1&pageSize=10` — paginated list
- GET `/api/policies/{id}` — policy by id
- POST `/api/policies` — create
- PUT `/api/policies/{id}` — update
- DELETE `/api/policies/{id}` — delete

Payloads (examples):

Create/Update body:

```
{
  "name": "Family Policy",
  "description": "Covers family members",
  "effectiveDate": "2025-01-01T00:00:00Z",
  "expiryDate": "2026-01-01T00:00:00Z",
  "policyType": "1a111111-1111-1111-1111-111111111111"
}
```

Validation: `expiryDate` must be after `effectiveDate`.

## Policies API (No Auth Required)

Below are example curl requests for the Policies endpoints. Replace host/port with your actual run profile.

- List (paged):

```
curl -s \
  "http://localhost:5222/api/policies?pageNumber=1&pageSize=10"
```

- Get by id:

```
curl -s \
  "http://localhost:5222/api/policies/1"
```

- Create:

```
curl -s -X POST \
  -H "Content-Type: application/json" \
  -d '{
        "name": "Family Policy",
        "description": "Covers family members",
        "effectiveDate": "2025-01-01T00:00:00Z",
        "expiryDate": "2026-01-01T00:00:00Z",
        "policyType": "1a111111-1111-1111-1111-111111111111"
      }' \
  "http://localhost:5222/api/policies"
```

- Update:

```
curl -s -X PUT \
  -H "Content-Type: application/json" \
  -d '{
        "name": "Family Policy (Updated)",
        "description": "Covers family members - updated",
        "effectiveDate": "2025-01-01T00:00:00Z",
        "expiryDate": "2026-06-01T00:00:00Z",
        "policyType": "1a111111-1111-1111-1111-111111111111"
      }' \
  "http://localhost:5222/api/policies/1"
```

- Delete:

```
curl -s -X DELETE \
  "http://localhost:5222/api/policies/1"
```

## Project Structure

- `Insurer.Domain` — Entities: `Policy`, `PolicyMember`, `SubmittedClaim` (+ `ClaimStatus`)
- `Insurer.Application` — DTOs, interfaces: repositories, unit of work, policy service contract
- `Insurer.Infrastructure` — EF Core DbContext, repository implementations, unit of work, service implementation
- `Insurer.Api` — REST controllers, DI wiring, JWT setup, Swagger

## Configuration

Edit `Insurer.Api/appsettings.json`:
- `ConnectionStrings:DefaultConnection` — SQL Server connection string
- `Jwt` — Issuer, Audience, Key, ExpiresMinutes

## Notes

- Database operations are async and use transactions for create/update/delete via Unit of Work.
- Repository pattern abstracts EF Core access.
- Swagger is enabled in Development.

## Deployment (Optional)

- Build Docker images for API or deploy to Azure App Service. Ensure connection string points to a reachable SQL Server.
- Set environment variables for `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, and connection string securely in your hosting environment.

## Database Details

- Engine: Microsoft SQL Server 2022 (Docker image: `mcr.microsoft.com/mssql/server:2022-latest`)
- Host/Port: `localhost:1433`
- Credentials: `sa / Your_password123`
- Default Database: `InsurerDb` (created by EF migration)

### Step-by-step: Run and link database

1) Launch SQL Server

```
docker compose up -d
```

2) Verify container

```
docker ps --filter name=insurer-mssql
```

3) Ensure connection string in `Insurer.Api/appsettings.json` matches:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=InsurerDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;"
}
```

4) Apply migration (create schema)

```
dotnet ef database update -p Insurer.Infrastructure -s Insurer.Api
```

5) Run API

```
dotnet run --project Insurer.Api --launch-profile http
```

6) Test connection

Open Swagger at `http://localhost:5222/swagger`, authenticate, and exercise `/api/policies` endpoints.
