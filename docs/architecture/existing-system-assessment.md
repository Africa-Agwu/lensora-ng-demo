# Lensora — Existing System Assessment

**Document Version:** 1.0.0  
**Date:** November 23, 2026  
**Author:** Principal Software Architect & Engineering Team  
**Status:** Approved for Architecture & Phase 1 Execution  

---

## Executive Summary

Lensora is currently structured as an interactive Nigerian creative photography and videography booking marketplace demo. The current implementation consists of a single-page React 19 / TypeScript application built with Vite and Tailwind CSS, backed by a local Node.js loopback HTTP server that persists sandboxed sessions as serialized JSON documents inside a SQLite database (`node:sqlite`).

While this architecture served well as an interactive prototype and validation vehicle, it operates as an isolated multi-world sandbox rather than a true multi-tenant, concurrent commercial marketplace. This assessment details the existing architecture, catalogs all API contracts, reviews workflows and tests, identifies reusable frontend assets, and defines the structural requirements for transitioning to an enterprise-grade ASP.NET Core 10 Modular Monolith with PostgreSQL, Wolverine, and clean architecture boundaries.

---

## 1. Existing Frontend Architecture & State Management

### 1.1 Technology Stack
* **Framework:** React 19 (`19.3.1`), TypeScript (`~7.0.2`), Vite (`8.3.6`).
* **Styling:** Tailwind CSS (`3.4.17`), custom responsive utility classes in `src/index.css`.
* **Icons & Animation:** Lucide React (`1.78.0`), Canvas Confetti (`1.9.4`).
* **Formatting:** `src/lib/format.ts` implementing `Intl.NumberFormat` for Nigerian Naira (`NGN`) and `Intl.DateTimeFormat` for West Africa Time (`WAT`, `Africa/Lagos`).

### 1.2 Routing & Navigation
The application uses an in-memory view router managed within `AppContext.tsx` (`currentView` state) rather than a browser history router:
* `explore`: Marketplace discovery catalog with category filters, city dropdowns, price sorting, and search.
* `creative-profile` (triggered by `selectedCreativeId`): Detailed creative profile displaying biography, gear bag, service packages, portfolio lightbox, and client reviews.
* `client-dashboard`: Client booking overview displaying scheduled shoots, status badges, timelines, and action shortcuts.
* `creative-dashboard`: Studio management portal displaying booking status progress actions, availability toggle, and package listings.
* `client-gallery` (triggered by `activeGalleryBookingId`): Private delivered photo and video proofing gallery with favorite toggles, fullscreen view, simulated ZIP download, and review submission.
* `messages`: Direct messaging interface between clients and creative studios.
* `how-it-works`: Explanatory guide detailing the booking journey and platform standards.

### 1.3 State Management & Client Store
* **Context:** `src/context/AppContext.tsx` provides a central `useStore()` hook providing `State` (`creatives`, `bookings`, `messages`, `currentUser`).
* **Data Fetching:** On mount, `load()` executes `GET /api/state` with credentials (cookie).
* **Mutations:** A unified `mutate(endpoint, body)` helper posts JSON to `/api/{endpoint}`, catches server error responses (`{ error: string }`), and atomically synchronizes the local state with the returned `{ state, result }`.
* **Error Handling:** Centralized `error` state rendered at the top of the viewport with reconnect and dismissal actions.

---

## 2. Existing API Endpoints & Request/Response Contracts

The current server (`server/index.mjs`) operates on port `3001` and binds strictly to `127.0.0.1`. Requests are authenticated via an `HttpOnly`, `SameSite=Strict` cookie named `lensora_session`.

### 2.1 Endpoint Catalog

| Method | Endpoint | Description | Auth / Role Required | Input Payload | Response Structure |
|---|---|---|---|---|---|
| `GET` | `/api/health` | Service health check | None | None | `{ ok: true, storage: "sqlite" }` |
| `GET` | `/api/state` | Retrieves full session sandbox state | Session Cookie (or auto-generates new) | None | Full JSON state: `{ creatives, bookings, messages, currentUser }` |
| `POST` | `/api/role` | Switches demo perspective (client vs creative) | Active session | `{ role: "client" \| "creative", creativeId?: string }` | `{ state: State, result: null }` |
| `POST` | `/api/reset` | Resets active session to seed defaults | Active session | `{}` | `{ state: State, result: null }` |
| `POST` | `/api/bookings` | Creates a new booking with simulated deposit | `role: "client"` | Booking payload (details below) | `{ state: State, result: Booking }` |
| `POST` | `/api/status` | Advances booking lifecycle status | `role: "creative"` (must own booking) | `{ bookingId: string, status: BookingStatus }` | `{ state: State, result: null }` |
| `POST` | `/api/messages` | Sends a message in active thread | Any authenticated session | `{ receiverId: string, content: string }` | `{ state: State, result: null }` |
| `POST` | `/api/profile` | Updates creative availability | `role: "creative"` (must own profile) | `{ creativeId: string, acceptingBookings: boolean }` | `{ state: State, result: null }` |
| `POST` | `/api/favorite` | Toggles favorite status of delivered photo | `role: "client"` (must own booking) | `{ bookingId: string, photoId: string }` | `{ state: State, result: null }` |
| `POST` | `/api/review` | Submits client review for delivered shoot | `role: "client"` (must own booking) | `{ bookingId: string, rating: number, comment: string }` | `{ state: State, result: null }` |

### 2.2 Contract Specifications

#### Booking Creation (`POST /api/bookings`)
* **Request:**
  ```json
  {
    "creativeId": "cr-julian-vance",
    "packageId": "pkg-jv-1",
    "shootDate": "2026-12-15",
    "address": "Studio Daylight 4B, Victoria Island, Lagos",
    "creativeBrief": "High-fashion lookbook portraits",
    "clientName": "Ada Johnson",
    "clientEmail": "ada@example.test",
    "clientPhone": "+2348012345678"
  }
  ```
* **Validation & Business Logic:**
  * `shootDate` must be valid ISO date string $\ge$ today (`Africa/Lagos` timezone).
  * Creative must have `acceptingBookings: true`.
  * `shootDate` must match creative's `workingDays` and not fall in `blackoutDates`.
  * Date conflict check: rejects if creative already has an active booking on that date within the session.
  * Phone must match Nigerian format `^(?:\+234|0)[789][01]\d{8}$`.
  * Server calculates `totalAmount` from package price and `depositPaid` as $35\%$ of total (rounded integer).
* **Response:** `{ state: State, result: Booking }` with status `'confirmed'`.

#### Booking Status Transition (`POST /api/status`)
* **Allowed Sequence:** `'confirmed'` $\rightarrow$ `'in_production'` $\rightarrow$ `'gallery_delivered'` $\rightarrow$ `'completed'`.
* **Side Effect on `gallery_delivered`:** Automatically synthesizes a sample delivered gallery with items sourced from the creative's portfolio if one is not present.

---

## 3. Existing Workflows

### 3.1 Creative Discovery & Search Workflow
1. Client accesses `/api/state`, loading 6 curated Nigerian creatives across Lagos, Abuja, and Port Harcourt.
2. User filters by Category (Editorial, Weddings, Fashion, Cinematography, Drone, Commercial, Portraits), City (Lagos, Abuja, Port Harcourt), or keyword search.
3. User selects a creative card to view portfolio imagery, camera gear list, client reviews, and service packages.

### 3.2 Booking & Simulated Payment Workflow
1. Client selects a package in `BookingModal.tsx`.
2. Client inputs shoot date, address, brief, and Nigerian phone number.
3. Client reviews itemized pricing (Base Price, 35% Deposit, Remaining Balance).
4. Client checks confirmation box ("Simulated checkout, no real money collected").
5. Server validates availability, creates booking record with unique reference code (`LEN-XXXXXXXX`), and sets status to `'confirmed'`.

### 3.3 Messaging Workflow
1. Client or studio accesses Messages tab.
2. Messages are appended to session state via `POST /api/messages`.
3. UI separates client bubbles from studio bubbles and updates unread indicators.

### 3.4 Production & Gallery Delivery Workflow
1. Studio logs in via demo controls, views booking pipeline.
2. Studio advances status: Confirmed $\rightarrow$ In Production $\rightarrow$ Gallery Delivered.
3. Client views delivered gallery, toggles favorites on photos, simulates 4K ZIP download, and posts a verified review with star rating.

---

## 4. Review of Existing Integration Tests

The test suite in `server/api.test.mjs` uses Node's native test runner (`node:test`) and asserts:
* Session isolation: two distinct browsers (`a` and `other`) receive independent sessions with distinct SQLite records.
* Server validation: rejects invalid phone numbers, past dates, non-existent packages, and malformed dates.
* Date conflict: duplicate booking on same date for same creative returns HTTP `409 Conflict`.
* Authorization: non-owner client cannot favorite another client's photos; creative cannot modify booking unless switched to matching studio persona.
* Status machine: enforces sequential transitions (`confirmed` $\rightarrow$ `in_production` $\rightarrow$ `gallery_delivered`).
* Security controls: rejects cross-origin requests from disallowed origins (`403 Forbidden`) and rejects payloads $>64\text{ KB}$ (`413 Payload Too Large`).
* Persistence across server restart: reopening the SQLite database retains state.

---

## 5. Reusable Frontend Assets

The React frontend has strong visual polish and clear interaction design. The following components and views are highly reusable:
1. **Views:**
   * `ExploreView.tsx`: Clean discovery grid with responsive category filtering.
   * `CreativeProfileView.tsx`: Portfolio grid, package cards, gear bag, and review display.
   * `ClientDashboardView.tsx`: Booking card layouts, status badges, and milestone timeline trackers.
   * `CreativeDashboardView.tsx`: Studio pipeline and status action buttons.
   * `ClientGalleryView.tsx`: Photo grid with favorite hearting and review submission modal.
   * `MessagesView.tsx`: Multi-contact layout with chat thread and quick prompt chips.
   * `HowItWorksView.tsx`: FAQ accordion and process explanation.
2. **Components:**
   * `BookingModal.tsx`: 3-step booking flow dialog.
   * `CreativeCard.tsx`: Tile with category badge, location, and starting price.
   * `PortfolioLightbox.tsx`: Fullscreen photo/video inspector with camera EXIF details.
   * `Navbar.tsx` & `Footer.tsx`: Header navigation and platform footer.
3. **Formatters:**
   * `format.ts`: `money()` and `localDate()`.

---

## 6. Functional & Architectural Changes Required for Production

| Area | Existing Prototype Behavior | Required Production Architecture |
|---|---|---|
| **Identity & Authentication** | Simulated persona switcher stored in session JSON | Real ASP.NET Core Identity with secure HttpOnly cookies, password hashing, MFA readiness, email verification |
| **Data Isolation** | Isolated sandbox per browser session | Shared multi-tenant relational marketplace with customer accounts, studio profiles, and team memberships |
| **Authorization** | Client checks active role string in session state | Policy-based and resource-based authorization on the server |
| **Database Persistence** | Single `sessions` table containing serialized JSON | Fully normalized PostgreSQL schema with foreign keys, indexes, and concurrency controls |
| **Scheduling Capacity** | Hardcoded 1 booking per creative per day | Configurable studio working hours, buffer times, multi-team capacity, and blackout calendar |
| **Financial Transactions** | Simulated 35% deposit, no ledger | Paystack payment gateway abstraction, webhook processing, idempotent ledger records, deposit/balance tracking |
| **Messaging** | Polled JSON array | Real-time SignalR hubs backed by persisted PostgreSQL messages |
| **Media Assets** | External Unsplash URLs directly linked | S3-compatible object storage (MinIO for local dev), pre-signed upload URLs, background thumbnail generation |
| **Studio URLs** | In-memory ID selection | Unique public slug routes (e.g., `lensora.com/studio/adevisuals`) for external sharing |

---

## 7. Security, Financial Integrity & Scalability Concerns

1. **Financial Integrity:**
   * The current prototype does not record immutable financial transactions.
   * Production must track: Total Booking Value, Customer Payments, Platform Commission (12% baseline configurable), Processing Fees, Studio Earnings, and Settlement Status.
   * Paystack webhook processing must be cryptographically verified (`X-Paystack-Signature` HMAC-SHA512) and strictly idempotent.
2. **Double-Booking & Race Conditions:**
   * Concurrent requests for the same creative date must be guarded by database transactions and reservation hold expiration timers.
3. **Media Security & Private Proofing:**
   * Proofing galleries must not expose public unauthenticated asset URLs. Signed S3 URLs with short TTLs must be used.
4. **Data Isolation & Tenant Security:**
   * Studio team members must only access resources belonging to their studio.
   * Customers must only access bookings and messages they participate in.

---

## 8. ASP.NET Core Modular Monolith Migration Strategy

### Target Architecture
* **Framework:** ASP.NET Core 10 (`net10.0`), C# 13.
* **Architecture:** Modular Monolith with Vertical Slice Architecture.
* **Command & Query Dispatch:** Wolverine (`WolverineFx`) for in-process mediator commands, queries, domain events, and asynchronous messaging with durable inbox/outbox.
* **Persistence:** Entity Framework Core 10 with Npgsql (PostgreSQL).
* **API Documentation:** OpenAPI / Scalar / Swagger.
* **Testing:** xUnit, FluentAssertions, Testcontainers for PostgreSQL.

### Module Plan
1. **Identity & Access:** Users, roles, authentication cookies, registration, login.
2. **Studios:** Studio profiles, verification, public slugs, team members.
3. **Discovery:** Studio and service search, category navigation.
4. **Services & Packages:** Service offerings, packages, pricing rules, add-ons.
5. **Availability:** Operating schedules, exception dates, slot reservation holds.
6. **Bookings:** State machine, lifecycle transitions, concurrency management.
7. **Payments:** Payment gateway abstraction (Paystack + Simulated Dev), webhooks, financial ledger.
8. **Messaging:** Conversations, messages, SignalR real-time distribution.
9. **Galleries:** Digital assets, proofing galleries, favorite selections.
10. **Reviews:** Verified booking reviews, aggregation, moderation.
11. **Subscriptions:** SaaS tiers (Starter, Pro, Business), feature entitlements.
12. **Notifications:** Event-driven email and communication notifications.
13. **Administration:** Platform oversight, verification, dispute management.

---

## 9. Phase 1 Implementation Plan

Phase 1 establishes the rock-solid foundation for the entire backend:
1. Initialize `.slnx` solution structure in `backend/` with modular layout.
2. Configure `Lensora.SharedKernel` (domain primitives, error handling, result types, money structures).
3. Configure `Lensora.Infrastructure` (PostgreSQL EF Core setup, configuration binding, Serilog logging, health checks, OpenTelemetry).
4. Configure `Lensora.Api` (ASP.NET Core 10 entry point, Wolverine dispatch pipeline, OpenAPI, CORS, ProblemDetails).
5. Provide Docker Compose for local PostgreSQL and development services.
6. Build xUnit unit and integration test suite to verify the foundation.
7. Verify compilation and test suite execution.
