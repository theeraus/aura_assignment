# Clinic POS — Multi-tenant Point of Sale System

A modern, multi-tenant Clinic Point of Sale (POS) system built with **.NET 10** (Clean Architecture) and **Next.js 16** (App Router). Designed to support multiple clinics (Tenants) and branches with strict data isolation, role-based access, and event-driven architecture.

---

## 🏗️ Tech Stack

### Backend

| Category         | Technology                                                          |
| :--------------- | :------------------------------------------------------------------ |
| **Framework**    | .NET 10 Web API                                                     |
| **Architecture** | Clean Architecture (Domain → Application → Infrastructure → WebAPI) |
| **Database**     | PostgreSQL 17 (Column-based Tenant Isolation)                       |
| **Caching**      | Redis 7 (via `IDistributedCache`)                                   |
| **Messaging**    | RabbitMQ 4 (Event-Driven Architecture)                              |
| **ORM**          | Entity Framework Core (Npgsql)                                      |
| **Patterns**     | CQRS (MediatR), Domain-Driven Design (DDD)                          |
| **Validation**   | FluentValidation (Pipeline Behavior)                                |
| **Auth**         | JWT Bearer Tokens (Role-based Policies)                             |
| **Logging**      | Serilog (Structured Logging, Console Sink)                          |
| **API Docs**     | Scalar (OpenAPI UI)                                                 |

### Frontend

| Category        | Technology                             |
| :-------------- | :------------------------------------- |
| **Framework**   | Next.js 16.1.6 (App Router, Turbopack) |
| **UI Library**  | Shadcn/UI + Radix Primitives           |
| **Styling**     | Tailwind CSS v4                        |
| **State**       | TanStack Query (React Query)           |
| **HTTP Client** | Axios                                  |
| **Icons**       | Lucide React                           |

### Infrastructure

| Category          | Technology                                           |
| :---------------- | :--------------------------------------------------- |
| **Orchestration** | Docker Compose                                       |
| **Services**      | PostgreSQL 17, Redis 7 Alpine, RabbitMQ 4 Management |
| **Health Checks** | Built-in for all services                            |

---

## 🏛️ Architecture

### High-Level System Architecture

```mermaid
graph TD
    Browser([Browser]) -->|HTTPS| NextJS["Next.js 16 Frontend<br/>(Port 3000)"]
    NextJS -->|REST API| WebAPI[".NET 10 Web API<br/>(Port 5000)"]

    subgraph "Backend — Clean Architecture"
        WebAPI -->|"JWT Auth<br/>+ Tenant Context"| Middleware["Middleware Pipeline"]
        Middleware --> Controllers
        Controllers -->|"Commands / Queries"| MediatR["MediatR + FluentValidation"]
        MediatR -->|"Read / Write"| EFCore["EF Core"]
        EFCore -->|"Tenant-filtered"| Postgres[("PostgreSQL 17")]
        MediatR -->|"Cache Get/Set"| Redis[("Redis 7")]
        MediatR -->|"Publish Events"| RabbitMQ["RabbitMQ 4"]
    end

    subgraph "Data Isolation"
        Postgres --- TenantFilter["Global Query Filter<br/>WHERE TenantId = @current"]
    end
```

### User Roles & Authorization Flow

```mermaid
flowchart LR
    subgraph "Role Hierarchy"
        Admin["🔴 Admin<br/>Full Access"]
        User["🟡 User<br/>Create / Edit"]
        Viewer["🟢 Viewer<br/>Read Only"]
    end

    Admin -->|includes| User
    User -->|includes| Viewer

    subgraph "API Policies"
        AdminPolicy["AdminPolicy<br/>Admin only"]
        UserPolicy["UserPolicy<br/>Admin + User"]
        ViewerPolicy["ViewerPolicy<br/>Admin + User + Viewer"]
    end

    Admin --> AdminPolicy
    Admin --> UserPolicy
    Admin --> ViewerPolicy
    User --> UserPolicy
    User --> ViewerPolicy
    Viewer --> ViewerPolicy
```

### Multi-Branch Data Flow

```mermaid
flowchart TD
    subgraph "Tenant A — Clinic Alpha"
        A_Branch1["Branch: Alpha HQ"]
        A_Branch2["Branch: Alpha Satellite"]
        A_Admin["Admin<br/>admin@alpha.com"]
        A_User["User<br/>user@alpha.com"]
        A_Viewer["Viewer<br/>viewer@alpha.com"]
        A_Admin --- A_Branch1
        A_User --- A_Branch1
        A_Viewer --- A_Branch2
    end

    subgraph "Tenant B — Clinic Beta"
        B_Branch1["Branch: Beta Main"]
        B_Branch2["Branch: Beta Branch 2"]
        B_Admin["Admin<br/>admin@beta.com"]
        B_User["User<br/>user@beta.com"]
        B_Viewer["Viewer<br/>viewer@beta.com"]
        B_Admin --- B_Branch1
        B_User --- B_Branch1
        B_Viewer --- B_Branch2
    end

    Isolation["🔒 Complete Data Isolation<br/>Tenant A cannot see Tenant B data"]
    A_Branch1 -.- Isolation
    B_Branch1 -.- Isolation
```

### Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    Tenant ||--|{ Branch : "has many"
    Tenant ||--|{ User : "has many"
    Tenant ||--|{ Patient : "has many"
    Branch ||--|{ Patient : "assigned to"
    Branch ||--|{ Appointment : "scheduled at"
    Patient ||--|{ Appointment : "books"

    Tenant {
        uuid Id PK
        string Name
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt
    }

    Branch {
        uuid Id PK
        uuid TenantId FK
        string Name
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt
    }

    User {
        uuid Id PK
        uuid TenantId FK
        uuid BranchId FK
        string Email UK
        string FullName
        string PasswordHash
        enum Role "Admin | User | Viewer"
        datetime CreatedAt
    }

    Patient {
        uuid Id PK
        uuid TenantId FK
        uuid BranchId FK
        string Name
        string LastName
        string PhoneNumber "Unique per Tenant"
        datetime CreatedAt
        datetime UpdatedAt
    }

    Appointment {
        uuid Id PK
        uuid TenantId FK
        uuid BranchId FK
        uuid PatientId FK
        date AppointmentDate
        time StartTime
        time EndTime
        string Notes
        enum Status "Scheduled | Completed | Cancelled | NoShow"
        int RowVersion "Optimistic Concurrency"
        datetime CreatedAt
        datetime UpdatedAt
    }
```

---

## ⚙️ Environment Variables

Copy `.env.example` to `.env` in the project root. Docker Compose will read from it automatically.

```env
# PostgreSQL
POSTGRES_DB=clinicpos
POSTGRES_USER=clinicpos
POSTGRES_PASSWORD=clinicpos_secret

# Redis
REDIS_HOST=localhost
REDIS_PORT=6379

# RabbitMQ
RABBITMQ_USER=clinicpos
RABBITMQ_PASSWORD=clinicpos_secret
RABBITMQ_HOST=localhost

# .NET Application (Backend)
ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=clinicpos;Username=clinicpos;Password=clinicpos_secret"
JwtSettings__Secret="SuperSecretKeyForDevelopmentOnly123!"
JwtSettings__Issuer="ClinicPOS"
JwtSettings__Audience="ClinicPOS-Client"
JwtSettings__ExpiryMinutes=60
```

---

## 🚀 Setup & Run

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) — for PostgreSQL, Redis, RabbitMQ
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/)

### Step 1 — Start Infrastructure

```bash
docker-compose up -d
```

Wait until all containers are healthy (approx. 30 seconds). Verify:

```bash
docker-compose ps
```

### Step 2 — Run Backend

The backend auto-migrates and seeds the database on startup.

```bash
cd src/backend/ClinicPOS.WebAPI
dotnet run
```

✅ Backend API: `http://localhost:5000`
✅ Scalar API Docs: `http://localhost:5000/scalar`
✅ Health Check: `http://localhost:5000/health`

### Step 3 — Run Frontend

```bash
cd src/frontend
npm install
npm run dev
```

✅ Frontend: `http://localhost:3000`
✅ Login Page: `http://localhost:3000/login`

---

## 🔐 Seeded Users & Login

The database is auto-seeded with **2 Tenants**, **4 Branches**, **6 Users**, and sample Patients.

**Default password for all users:** `Password123!`

### Tenant A: "Clinic Alpha" (2 Branches)

| Role       | Email              | Branch          | Permissions                             |
| :--------- | :----------------- | :-------------- | :-------------------------------------- |
| **Admin**  | `admin@alpha.com`  | Alpha HQ        | Full Access: CRUD all, Delete patients  |
| **User**   | `user@alpha.com`   | Alpha HQ        | Create/Edit patients & appointments     |
| **Viewer** | `viewer@alpha.com` | Alpha Satellite | Read-only: View patients & appointments |

### Tenant B: "Clinic Beta" (2 Branches)

| Role       | Email             | Branch        | Permissions                         |
| :--------- | :---------------- | :------------ | :---------------------------------- |
| **Admin**  | `admin@beta.com`  | Beta Main     | Full Access (isolated to Beta data) |
| **User**   | `user@beta.com`   | Beta Main     | Create/Edit (isolated to Beta data) |
| **Viewer** | `viewer@beta.com` | Beta Branch 2 | Read-only (isolated to Beta data)   |

### Login Instructions

1. Navigate to `http://localhost:3000/login`
2. Enter email and password from the table above
3. The JWT token is stored in `localStorage` and sent automatically with API requests
4. The sidebar and action buttons will adapt based on the user's role

---

## 📡 API Endpoints (cURL Examples)

> **Base URL:** `http://localhost:5000`

### Authentication

#### Login — `POST /api/Auth/login`

```bash
curl -s -X POST http://localhost:5000/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@alpha.com",
    "password": "Password123!"
  }'
```

**Response:**

```json
{ "token": "eyJhbGciOiJIUzI1NiIs..." }
```

Save the token for subsequent requests:

```bash
TOKEN="<paste-token-here>"
```

---

### Patients (CRUD)

#### Get All Patients — `GET /api/Patients` (Viewer+)

```bash
curl -s http://localhost:5000/api/Patients \
  -H "Authorization: Bearer $TOKEN"
```

Optional query parameters: `?branchId=<guid>&search=<name-or-phone>`

```bash
curl -s "http://localhost:5000/api/Patients?search=John" \
  -H "Authorization: Bearer $TOKEN"
```

#### Get Patient by ID — `GET /api/Patients/{id}` (Viewer+)

```bash
curl -s http://localhost:5000/api/Patients/a3000000-0000-0000-0000-000000000001 \
  -H "Authorization: Bearer $TOKEN"
```

#### Create Patient — `POST /api/Patients` (User+)

```bash
curl -s -X POST http://localhost:5000/api/Patients \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John",
    "lastName": "Doe",
    "phoneNumber": "081-999-8888",
    "branchId": "a1000000-0000-0000-0000-000000000001"
  }'
```

#### Update Patient — `PUT /api/Patients/{id}` (User+)

```bash
curl -s -X PUT http://localhost:5000/api/Patients/<patient-id> \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "id": "<patient-id>",
    "name": "John",
    "lastName": "Smith",
    "phoneNumber": "081-999-8888",
    "branchId": "a1000000-0000-0000-0000-000000000001"
  }'
```

#### Delete Patient — `DELETE /api/Patients/{id}` (Admin only)

```bash
curl -s -X DELETE http://localhost:5000/api/Patients/<patient-id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### Appointments

#### Get All Appointments — `GET /api/Appointments` (Viewer+)

```bash
curl -s http://localhost:5000/api/Appointments \
  -H "Authorization: Bearer $TOKEN"
```

Optional query parameters: `?branchId=<guid>&date=2026-02-15&status=Scheduled`

#### Create Appointment — `POST /api/Appointments` (User+)

```bash
curl -s -X POST http://localhost:5000/api/Appointments \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "patientId": "<patient-id>",
    "branchId": "a1000000-0000-0000-0000-000000000001",
    "appointmentDate": "2026-02-20",
    "startTime": "10:00",
    "endTime": "10:30",
    "notes": "Follow-up checkup"
  }'
```

#### Update Appointment — `PUT /api/Appointments/{id}` (User+)

```bash
curl -s -X PUT http://localhost:5000/api/Appointments/<appointment-id> \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "id": "<appointment-id>",
    "patientId": "<patient-id>",
    "branchId": "a1000000-0000-0000-0000-000000000001",
    "appointmentDate": "2026-02-20",
    "startTime": "11:00",
    "endTime": "11:30",
    "notes": "Rescheduled",
    "status": "Scheduled",
    "rowVersion": 0
  }'
```

#### Cancel Appointment — `DELETE /api/Appointments/{id}` (User+)

```bash
curl -s -X DELETE http://localhost:5000/api/Appointments/<appointment-id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### Branches

#### Get All Branches — `GET /api/Branches` (Viewer+)

```bash
curl -s http://localhost:5000/api/Branches \
  -H "Authorization: Bearer $TOKEN"
```

---

## 🧪 Testing

### Run Integration Tests

```bash
cd src/backend/ClinicPOS.Tests
dotnet test --verbosity normal
```

### Test Scenarios

| Test                 | Description                                                             | Validates                          |
| :------------------- | :---------------------------------------------------------------------- | :--------------------------------- |
| **Tenant Isolation** | Admin from Tenant A queries patients → Only Tenant A patients returned  | Data isolation via TenantId filter |
| **Duplicate Phone**  | Create 2 patients with same phone in same tenant → Returns 409 Conflict | Unique constraint per tenant       |
| **Auth Required**    | Anonymous request to patients endpoint → Returns 401 Unauthorized       | JWT authentication enforcement     |

### Quick Manual Test — Verify Tenant Isolation

```bash
# Login as Alpha Admin
ALPHA_TOKEN=$(curl -s -X POST http://localhost:5000/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@alpha.com","password":"Password123!"}' | jq -r '.token')

# Login as Beta Admin
BETA_TOKEN=$(curl -s -X POST http://localhost:5000/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@beta.com","password":"Password123!"}' | jq -r '.token')

# Alpha sees only Alpha patients
curl -s http://localhost:5000/api/Patients -H "Authorization: Bearer $ALPHA_TOKEN" | jq length

# Beta sees only Beta patients
curl -s http://localhost:5000/api/Patients -H "Authorization: Bearer $BETA_TOKEN" | jq length
```

---

## 📂 Project Structure

```
clinic-pos/
├── docker-compose.yml                    # PostgreSQL, Redis, RabbitMQ
├── .env.example                          # Environment variables template
├── README.md
│
├── src/backend/
│   ├── ClinicPOS.Domain/                 # Entities, Enums, Value Objects
│   │   ├── Entities/                     # Tenant, Branch, User, Patient, Appointment
│   │   └── Enums/                        # UserRole, AppointmentStatus
│   │
│   ├── ClinicPOS.Application/            # Use Cases (CQRS)
│   │   ├── DTOs/                         # Data Transfer Objects
│   │   ├── Interfaces/                   # IApplicationDbContext, ICacheService, etc.
│   │   ├── Patients/                     # Commands, Queries, Handlers, Validators
│   │   ├── Appointments/                 # Commands, Queries, Handlers, Validators
│   │   └── Behaviors/                    # ValidationBehavior (MediatR Pipeline)
│   │
│   ├── ClinicPOS.Infrastructure/         # External Concerns
│   │   ├── Persistence/                  # EF Core DbContext, Configurations
│   │   └── Services/                     # JWT, Redis Cache, RabbitMQ Publisher, DataSeeder
│   │
│   ├── ClinicPOS.WebAPI/                 # Entry Point
│   │   ├── Controllers/                  # Auth, Patients, Appointments, Branches
│   │   ├── Middleware/                   # GlobalException, CorrelationId, TenantLogEnrichment
│   │   └── Program.cs                   # App configuration & DI
│   │
│   └── ClinicPOS.Tests/                  # Integration Tests (xUnit + WebApplicationFactory)
│
├── src/frontend/
│   ├── src/app/                          # Next.js Pages & Layouts
│   │   ├── login/                        # Login page
│   │   └── dashboard/                    # Dashboard layout + pages
│   │       ├── patients/                 # Patients CRUD page
│   │       └── appointments/             # Appointments page
│   ├── src/components/                   # UI Components
│   │   ├── Sidebar/                      # Responsive role-based sidebar
│   │   ├── ui/                           # Shadcn/UI primitives
│   │   └── booking-dialog.tsx            # Appointment booking dialog
│   ├── src/hooks/                        # React Query hooks
│   └── src/lib/                          # Auth context, API client, types
│       ├── auth.tsx                      # JWT decode, role hierarchy, AuthProvider
│       ├── api.ts                        # Axios instance with interceptors
│       └── types.ts                      # TypeScript interfaces
└── AI_PROMPTS.md                         # Original assignment requirements
```
