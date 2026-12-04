# Lensora Implementation Roadmap

This document outlines the phased transition of Lensora from an interactive demo to a production-grade photography & videography marketplace and studio management SaaS.

---

## Phase 0: Discovery & Assessment (Completed)
- [x] Inspect existing React frontend architecture, routes, mock state, and API client.
- [x] Audit existing Node.js demo server and JSON-in-SQLite persistence.
- [x] Document existing endpoints, data shapes, and contracts.
- [x] Identify reusable components and security/scalability gaps.
- [x] Produce `docs/architecture/existing-system-assessment.md`.

## Phase 1: Architecture & Backend Foundation (Completed)
- [x] Design Modular Monolith with Vertical Slice Architecture.
- [x] Establish schema-per-module database design (`docs/architecture/database-design.md`).
- [x] Define module boundaries and Wolverine communication rules (`docs/architecture/module-boundaries.md`).
- [x] Set up .NET 10 solution (`Lensora.slnx`), `Lensora.SharedKernel`, `Lensora.Infrastructure`, `Lensora.Api`.
- [x] Implement 64-bit integer minor unit `Money` value object with decimal percentage allocations.
- [x] Configure Serilog, OpenTelemetry, Health checks, and ProblemDetails error handling.
- [x] Establish isolated xUnit unit test and in-memory WebApplicationFactory integration test harnesses.
- [x] Author ADRs (0001, 0002, 0003), `.env.example`, and local development guide.

## Phase 2: Identity & Studios (In Progress)
- [ ] Create `Lensora.Modules.Identity`:
  - User entity, password hashing (ASP.NET Core Identity password hasher).
  - Secure HttpOnly session cookie authentication.
  - Registration (Customer & Creative/Studio Owner), login, logout, current user `/api/auth/me`.
- [ ] Create `Lensora.Modules.Studios`:
  - Studio entity, slug generation, profile management, team roles, verification state.
  - Public booking URL resolution: `GET /api/studios/{slug}`.
  - Studio settings update: `PUT /api/studios/{id}`.
- [ ] Unit & integration tests for Identity registration/authentication and Studio lifecycle.

## Phase 3: Discovery, Services & Availability
- [ ] Create `Lensora.Modules.Discovery`:
  - Public creative catalog search and filter by city, category, price range, and verification.
  - Studio showcase listings matching existing frontend cards.
- [ ] Create `Lensora.Modules.Services`:
  - Service categories, photography/videography packages, add-ons, deliverable specifications.
- [ ] Create `Lensora.Modules.Availability`:
  - Studio working days, blackout dates, schedule slots, booking conflict checks.

## Phase 4: Bookings & Financial Ledger
- [ ] Create `Lensora.Modules.Bookings`:
  - Booking aggregate with state machine: `Draft`, `Requested`, `DepositPending`, `Confirmed`, `InProduction`, `Delivered`, `Completed`, `Cancelled`.
  - Authoritative server-side price calculation and deposit determination (35%).
  - Concurrency checks preventing double-booking of same studio slot.
- [ ] Create `Lensora.Modules.Payments`:
  - Payment intent creation, Paystack payment gateway abstraction.
  - Webhook ingestion with cryptographic signature validation.
  - Financial ledger recording gross transaction, 12% marketplace commission, and studio payable balance.

## Phase 5: Messaging, Galleries & Reviews
- [ ] Create `Lensora.Modules.Messaging`:
  - Direct customer-studio conversation channels tied to bookings or inquiries.
  - Real-time event notifications.
- [ ] Create `Lensora.Modules.Galleries`:
  - Digital asset delivery, proofing, client favorites, and download permissions.
  - S3/MinIO pre-signed URL generation.
- [ ] Create `Lensora.Modules.Reviews`:
  - Post-booking verified client ratings and reviews.
  - Aggregation of studio rating metrics.

## Phase 6: Subscriptions & Admin SaaS
- [ ] Create `Lensora.Modules.Subscriptions`:
  - Studio SaaS tiers (Free Starter vs Pro Studio vs Agency).
- [ ] Administration & audit reporting endpoints.

## Phase 7: Frontend Integration & End-to-End Verification
- [ ] Connect existing React frontend (`AppContext.tsx`, API client) to live ASP.NET Core endpoints.
- [ ] Verify complete user journeys (Sign up -> Discover -> Book -> Pay Deposit -> Message -> Deliver Gallery).
- [ ] Run full automated test suite (Unit, Integration, and Browser Verification).
