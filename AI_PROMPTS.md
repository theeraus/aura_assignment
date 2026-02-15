# AI Prompts — Clinic POS Development Log

This file records all development prompts used during the Clinic POS project.

# 1. Master Prompt: Multi-tenant Clinic POS System

Role: Act as a Senior Full-Stack Engineer expert in .NET 10, Clean Architecture, and Next.js 15+.
Task: Design and develop a "Clinic POS" (Point of Sale) system supporting Multi-tenancy (one system, many owners) and Multi-branch (one owner, many branches).

### Technical Stack

- Backend: .NET 10 Web API using Clean Architecture (Domain, Application, Infrastructure, WebAPI).
- Core Patterns: CQRS with MediatR, Validation with FluentValidation, Mapping with Mapster/AutoMapper.
- Frontend: Next.js 15+ (App Router), Tailwind CSS, TanStack Query (React Query).
- Database: PostgreSQL (Column-based isolation).
- Cache: Redis for distributed caching.
- Messaging: RabbitMQ for event-driven architecture.
- Logging: Serilog with Structured Logging (JSON format).
- DevOps: Docker Compose with health checks.

### Core Requirements

#### A. Multi-tenancy & Database

- Isolation Strategy: Use a TenantId column in all tenant-specific tables.
- Patient Entity: Must include Id, Name, LastName, PhoneNumber, TenantId, and BranchId.
- Unique Constraint: PhoneNumber must be unique within the same Tenant.
- Global Query Filter: Implement EF Core Global Query Filters to automatically scope all queries by the logged-in user's TenantId.
- Branch Filtering: Allow optional filtering by BranchId.

#### B. Authentication & Authorization (RBAC)

- JWT Security: Tokens must contain TenantId, BranchId, and Role.
- Roles:
- Admin: Manage users within their tenant, Full CRUD for Patients and Appointments.
- User: Create/Edit/View Patients and Appointments.
- Viewer: Read-only access to Patients.
- Server-side Validation: Always verify permissions on the server for every request.

#### C. Business Logic

- Appointments: Prevent double-booking (same time/same branch) using Optimistic Concurrency (RowVersion).
- Event-Driven: Publish an AppointmentCreated event to RabbitMQ upon successful booking.
- Caching Strategy: Use Redis for the Patient List. Key format: tenant:{id}:patients. Implement cache invalidation (Purge) on any CUD (Create/Update/Delete) operations.

#### D. Logging & Observability

- Structured Logging: Use Serilog to output JSON logs.
- Tenant Enrichment: Every log entry must automatically include TenantId, BranchId, and CorrelationId.
- Global Exception Handling: A middleware to catch errors, log them with a unique Reference ID, and return a Problem Details (RFC 7807) response.

#### E. Frontend UI/UX

- Design: Flat design using Tailwind CSS and Google Sans font. Use a lightweight UI library (e.g., Shadcn/UI).
- Features: Responsive/Mobile-first, Login screen, User Management (Admin only), and Patient Management (CRUD).
- Validation: Handle form validation on the client and display structured errors from the Backend (e.g., duplicate phone number error).

#### F. Data Seeder

- Automatic Seeding: Upon startup, seed:
  - 2 Tenants (Tenant_A, Tenant_B), each with 2 Branches.
  - 3 Users per Tenant (Admin, User, Viewer) with password Password123!.
  - 10 Sample Patients per Tenant, randomly assigned to branches.

### 3. Implementation Tasks (Sequenced)

To ensure the best output, please follow these steps in order:

#### Phase 1: Project Scaffolding & Infrastructure

- Generate the Clean Architecture folder structure (/src/backend and /src/frontend).
- Create the docker-compose.yml file including PostgreSQL, Redis, RabbitMQ, and the App services with Healthchecks.
- Define the Domain entities and the DbContext with Global Query Filters and the Unique Constraint configuration.

#### Phase 2: Backend Core Logic (Application & Infrastructure)

- Implement JWT Authentication middleware and Authorization Policies for Roles.
- Develop the Patient CRUD using MediatR (Commands/Queries).
- Implement the Redis Caching Service and the RabbitMQ Producer for Appointments.
- Configure the Data Seeder to run automatically on migration.

#### Phase 3: Frontend Development

- Set up the Next.js project with Tailwind CSS and TanStack Query.
- Create the Auth Flow (Login/Logout/Token Management).
- Build the Patient Management Dashboard (List, Search, Add, Edit) with proper Role-based UI visibility.
- Implement client-side validation and backend error handling.
- Patient Management screen (Search/Create/Edit/Delete) according to Role permissions.

#### Phase 4: Testing & Documentation

- Write Integration Tests:
  - Test Tenant Isolation (User A cannot see Tenant B data).
  - Test Duplicate Phone Number constraint within a Tenant.
  - Test Frontend Smoke Test
- Create README.md with:
  - Mermaid.js diagrams (Architecture Flowchart & ERD & User roles & Multi-branch).
  - Environment variables (.env.example)
  - Setup instructions (One-command run).
  - API documentation (CURL examples).
  - Tech Stack.
  - Seeded users list & Login instructions.
  - How to run tests.

### Senior Engineer's Note:

    "Focus on writing SOLID and DRY code. Ensure that the TenantId is never sent from the client for write operations; instead, it should be extracted from the JWT Claims on the server to prevent ID spoofing. Please start with Phase 1 of the Tasks mentioned above. Once completed, I will ask you to proceed to the next phase."

# 2.Prompt: Responsive Role-Based Sidebar for Clinic POS & Fix Theme

Task: Create a responsive Sidebar component for the "Clinic POS" system using Next.js 15 (App Router), Tailwind CSS, and Lucide React icons.

## Technical Requirements:

### Visual Theme:

- Mode: Strictly Light Mode.
- Background: Use white (#ffffff) or a very light gray (#f9fafb) for the sidebar background.
- Primary Color: Use Blue (Tailwind's blue-600 or #2563eb) for active states, icons, and primary accents.
- Border: Use a subtle border-right (gray-200) instead of shadows for a clean "Flat Design" look.

### Navigation Logic:

- Define a navigation configuration array that includes title, path, icon, and requiredRoles.
- The Sidebar must filter menu items based on the user's Role (Admin, User, Viewer).

### Menu Items:

- Dashboard: /dashboard (All roles)
- Patients: /patients (All roles)
- Appointments: /appointments (All roles)

### Features:

- Active State: Highlight the current active route using a subtle background color and a primary color accent.
- Collapsible Desktop: Support a collapsed state (icons only) and expanded state.
- Mobile Responsive: On mobile, the sidebar should be a Sheet/Drawer (accessible via a hamburger menu).
- User Profile Section: At the bottom of the sidebar, display the user's name, role, and a "Logout" button.

### Tech Stack Integration:

- Use Shadcn/UI components if possible (specifically Button, Sheet, Tooltip).
- Use next/link for navigation and usePathname for active state detection.

### Deliverables:

- sidebar-config.ts: A configuration file for menu items.
- Sidebar.tsx: The main sidebar component.
- MobileNav.tsx: The mobile drawer version.
- SidebarItem.tsx: A sub-component for individual menu links.
