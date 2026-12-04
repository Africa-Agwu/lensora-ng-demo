# Lensora — Module Boundaries & Architecture Specification

**Document Version:** 1.0.0  
**Date:** November 23, 2026  
**Pattern:** Modular Monolith with Vertical Slice Architecture & Wolverine  

---

## 1. Architectural Philosophy

Lensora is engineered as an **ASP.NET Core 10 Modular Monolith**. The business domain is partitioned into loosely coupled, highly cohesive modules organized around business capabilities.

### 1.1 Invariants
1. **No Shared Database Entities:** A module must never reference or query Entity Framework entity classes belonging to another module.
2. **Persistence Isolation:** Each module owns its schema tables within the PostgreSQL database (e.g. `identity.users`, `studios.studios`, `bookings.bookings`, `payments.ledger`).
3. **Cross-Module Communication:**
   * **Synchronous Read Models / Commands:** Dispatched via strongly-typed contracts and handlers orchestrated by Wolverine in-process mediation.
   * **Asynchronous Integration Events:** Published as domain events via Wolverine's durable outbox pattern (e.g., `BookingConfirmedEvent`, `PaymentCapturedEvent`, `GalleryDeliveredEvent`).
4. **Vertical Slices:** Within each module, features are implemented as vertical slices containing command/query request contracts, handlers, domain logic, validation, and endpoint mappings together.

---

## 2. Solution Structure & Module Responsibilities

```text
backend/
├── Lensora.slnx
└── src/
    ├── Lensora.SharedKernel/        # Domain primitives, Money, Result<T>, Error types, Clock
    ├── Lensora.Infrastructure/      # DB Context, Serilog, OpenTelemetry, Health checks
    ├── Lensora.Modules.Identity/    # Users, Studio Memberships, Auth, Cookies
    ├── Lensora.Modules.Studios/     # Studio Profiles, Locations, Verification, Slugs
    ├── Lensora.Modules.Discovery/   # Search indices, filters, location/category queries
    ├── Lensora.Modules.Services/    # Service offerings, Packages, Add-ons, Pricing
    ├── Lensora.Modules.Availability/# Operating hours, Blackout dates, Reservation holds
    ├── Lensora.Modules.Bookings/    # Booking state machine, milestones, concurrency
    ├── Lensora.Modules.Payments/    # IPaymentGateway, Paystack, Webhooks, Ledger
    ├── Lensora.Modules.Messaging/   # Conversations, Messages, SignalR Hub
    ├── Lensora.Modules.Galleries/   # S3 Object Storage, Proofing, Favorites
    ├── Lensora.Modules.Reviews/     # Verified Booking Reviews, Rating aggregation
    ├── Lensora.Modules.Subscriptions/# SaaS tiers (Starter, Pro, Business), Entitlements
    ├── Lensora.Modules.Notifications/# Event-driven email & alerts
    └── Lensora.Api/                 # ASP.NET Core 10 Entry Point, OpenAPI, Wolverine Setup

tests/
├── Lensora.UnitTests/               # Domain invariants, Money, State machine, Pricing
├── Lensora.IntegrationTests/        # Wolverine handlers, EF Core repository, API flows
└── Lensora.ArchitectureTests/       # NetArchTest verifying module boundary enforcement
```

---

## 3. Module Inventory & Key Contracts

### 3.1 `Lensora.SharedKernel`
* **Money Value Object:** Decimal-safe minor unit storage (e.g., `Money.FromMajor(185000, "NGN")` stored as `18500000` minor units).
* **Result<T>:** Railway-oriented programming return types avoiding unexpected exceptions for expected domain failures.
* **IDateTimeProvider:** UTC time abstraction allowing simulated test time manipulation.

### 3.2 `Identity` Module
* **Responsibilities:** ASP.NET Core Identity user accounts, hashed credentials, role management (`Customer`, `StudioOwner`, `StudioManager`, `PlatformAdmin`), HttpOnly cookie issuance.
* **Cross-Module Export:** `IUserContext` (Current User ID, Tenant Studio IDs, Roles).

### 3.3 `Studios` Module
* **Responsibilities:** Studio profile creation, business slug registration (`/studio/adevisuals`), branding, verification documents.
* **Contracts:** `GetStudioSummaryQuery`, `VerifyStudioOwnershipQuery`.

### 3.4 `Services` Module
* **Responsibilities:** Studio package management, deliverables list, package add-ons, baseline duration.
* **Contracts:** `GetPackagePricingQuery(PackageId, StudioId) -> PackagePricingResult`.

### 3.5 `Availability` Module
* **Responsibilities:** Studio weekly schedule, blackout dates, capacity slots, temporary reservation holds ($15\text{-minute}$ hold during checkout).
* **Contracts:** `ReserveTimeSlotCommand`, `ReleaseTimeSlotCommand`, `CheckAvailabilityQuery`.

### 3.6 `Bookings` Module
* **Responsibilities:** Booking lifecycle state machine, timeline events, concurrent booking conflict resolution.
* **States:** `Draft` $\rightarrow$ `PendingPayment` $\rightarrow$ `Confirmed` $\rightarrow$ `InProgress` $\rightarrow$ `Production` $\rightarrow$ `Delivered` $\rightarrow$ `Completed` (or `Cancelled`, `Refunded`).
* **Events:** `BookingRequestedEvent`, `BookingConfirmedEvent`, `BookingStatusChangedEvent`.

### 3.7 `Payments` Module
* **Responsibilities:** `IPaymentGateway` abstraction, Paystack provider integration, local simulated dev provider, HMAC-SHA512 webhook signature verification, immutable financial ledger.
* **Financial Ledger Structure:**
  * Debit / Credit accounts: Customer Paid, Escrow Held, Platform Commission, Payment Gateway Fee, Studio Payable, Studio Paid.
* **Events:** `PaymentInitiatedEvent`, `PaymentCapturedEvent`, `PayoutProcessedEvent`.

### 3.8 `Messaging` Module
* **Responsibilities:** Booking-linked conversation threads, message persistence, SignalR `ChatHub` distribution.

### 3.9 `Galleries` Module
* **Responsibilities:** S3/MinIO media metadata, pre-signed upload URLs, private client proofing gallery, favorites selection.

### 3.10 `Reviews` Module
* **Responsibilities:** Review submission eligibility check (must be completed booking), rating aggregation.

---

## 4. Cross-Module Communication Diagram

```text
[HTTP Request] ---> [Lensora.Api]
                         |
           (Wolverine Message Bus)
           /           |           \
          v            v            v
     [Identity]    [Studios]    [Bookings]
                                    |
                    (Domain Event: BookingConfirmed)
                                    |
                           (Wolverine Outbox)
                            /               \
                           v                 v
                      [Payments]       [Notifications]
                  (Creates Ledger)    (Dispatches Email)
```
