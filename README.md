# Lensora — Photography & Videography Marketplace

Lensora is a production-grade, two-sided creative services marketplace and studio management SaaS platform built with **ASP.NET Core 10**, **C# 13**, **Wolverine**, and **React 19 + TypeScript + Vite**.

It connects clients with verified photographers, videographers, and creative studios while offering creative professionals SaaS tooling to run their studios, publish packages, manage calendars, take bookings, issue invoices, deliver proofing galleries, and receive payments.

---

## Architecture Overview

Lensora is architected as a **Modular Monolith with Vertical Slice Architecture** enforcing strict schema-per-module isolation and clean architectural boundaries:

```text
Lensora/
├── backend/
│   ├── Lensora.slnx
│   ├── src/
│   │   ├── Lensora.Api/                  # Host, Wolverine HTTP, OpenAPI, Serilog, Demo Compatibility
│   │   ├── Lensora.Infrastructure/       # EF Core, PostgreSQL / SQLite DbContext, OpenTelemetry
│   │   ├── Lensora.SharedKernel/         # Money value object, Primitives, Contracts
│   │   └── Lensora.Modules/
│   │       ├── Identity/                 # ASP.NET Core Identity, HttpOnly Cookie Sessions, RBAC
│   │       ├── Studios/                  # Studio profiles, verification, custom URLs (/studio/{slug})
│   │       ├── Services/                 # Packages, add-ons, pricing with deliverables
│   │       ├── Availability/             # Weekly schedules, blackout dates, reservation holds
│   │       ├── Discovery/                # Faceted search, filtering, featured studio catalog
│   │       ├── Bookings/                 # State machine, server-side pricing, 35% deposit rule
│   │       ├── Payments/                 # Paystack gateway abstraction, double-entry financial ledger
│   │       ├── Messaging/                # Real-time client-studio threads & direct communication
│   │       ├── Galleries/                # High-res proofing galleries, client favorites
│   │       └── Reviews/                  # Verified reviews, automated studio rating recalculation
│   └── tests/
│       ├── Lensora.UnitTests/            # Financial logic & Money arithmetic unit tests
│       └── Lensora.IntegrationTests/     # Modular monolith & compatibility integration test suite
├── src/                                  # React 19 + TypeScript + Vite frontend application
├── docs/                                 # Architectural assessment, schema designs, ADRs, roadmaps
├── docker-compose.yml                    # Multi-container orchestration (PostgreSQL 17, MinIO S3)
└── .gitlab-ci.yml                        # GitLab CI/CD automated test, build, and packaging pipeline
```

### Key Architectural Highlights

1. **Precision Financial Correctness:** All monetary values are strictly modeled using the `Money` value object backed by 64-bit integer minor units (e.g. kobo for NGN, cents for USD/EUR), eliminating floating-point rounding errors. Deposits (35%) and platform commissions (12%) are calculated and verified server-side.
2. **Schema-Per-Module Isolation:** In PostgreSQL production mode, each business module owns its isolated schema (`identity`, `studios`, `services`, `availability`, `discovery`, `bookings`, `payments`, `messaging`, `galleries`, `reviews`). In local development and testing, SQLite is supported with table prefixes (`studios_`, `bookings_`, etc.).
3. **Double-Entry Financial Ledger:** Every transaction logs immutable double-entry ledger entries across accounts (`ClientEscrow`, `PlatformCommission`, `StudioPayable`).
4. **Seamless Frontend Compatibility:** The ASP.NET Core 10 backend provides backwards-compatible endpoints (`/api/state`, `/api/role`, `/api/status`, `/api/profile`, `/api/favorite`, `/api/review`, `/api/reset`), allowing the interactive demo UI to run out of the box while simultaneously exposing the full modular production API.

---

## Running Locally

### Prerequisites
- **.NET 10 SDK**
- **Node.js 24+**
- **Docker** (optional, for running PostgreSQL 17 and MinIO)

### 1. Start the ASP.NET Core 10 API
```bash
# From repository root:
dotnet run --project backend/src/Lensora.Api --urls "http://127.0.0.1:3001"
```
The API automatically seeds default accounts, studios (e.g., Ade Visuals), packages, and schedules into a local SQLite database (`lensora_dev.db`).

### 2. Start the Frontend
```bash
# In a separate terminal:
npm install
npm run dev:web
```
Open [http://localhost:5173](http://localhost:5173). Vite proxies `/api` requests directly to `http://127.0.0.1:3001`.

---

## Running with Docker Compose (PostgreSQL 17 & MinIO)

To run production infrastructure locally:
```bash
docker compose up -d
```
This spins up:
- **PostgreSQL 17**: `localhost:5432` (`postgres:postgres`, database `lensora`)
- **MinIO S3**: `localhost:9000` (Console at `localhost:9001`)

To point the API to PostgreSQL, set:
```bash
$env:DatabaseProvider = "PostgreSQL"
dotnet run --project backend/src/Lensora.Api
```

---

## Running Tests

### .NET Unit and Integration Tests (49 Passing Tests)
```bash
dotnet test backend/Lensora.slnx
```
The test suite runs against an isolated, fast in-memory SQLite provider using `LensoraApiFactory` and `Testcontainers`, exercising:
- Financial arithmetic and currency mismatch guards (`MoneyTests`)
- Authentication, session cookies, and registration (`AuthEndpointsTests`)
- Studio management, slugs, and verification (`StudioEndpointsTests`)
- Discovery search and package availability (`DiscoveryServicesAvailabilityTests`)
- Booking lifecycle and payment gateway processing (`BookingsPaymentsTests`)
- Messaging threads, gallery favorites, and reviews (`MessagingGalleriesReviewsTests`)
- Interactive frontend session lifecycle & demo state endpoints (`FrontendCompatibilityTests`)

### Frontend Build & Linting
```bash
npm run lint      # Fast Oxlint static analysis
npm run build     # TypeScript type-check and Vite production bundling
```

---

## API Documentation & OpenAPI

When running in Development mode, OpenAPI endpoints and schemas are available at:
- `http://127.0.0.1:3001/openapi/v1.json`
- `http://127.0.0.1:3001/api/health` — System status and health probe

---

## CI/CD Pipeline

The repository includes a complete `.gitlab-ci.yml` pipeline with 4 stages:
1. **lint**: Runs `oxlint` on the React frontend.
2. **build**: Parallel builds for the .NET 10 solution and React frontend.
3. **test**: Executes the complete .NET test suite with JUnit XML reporting.
4. **package**: Builds the multi-stage Docker container image (`backend/src/Lensora.Api/Dockerfile`).
