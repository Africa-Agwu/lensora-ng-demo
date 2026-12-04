# ADR 0001: Modular Monolith with Vertical Slice Architecture and Wolverine

## Status
Accepted

## Context
Lensora is evolving from an in-memory/SQLite single-node demonstration application into a commercial multi-tenant photography and videography marketplace and studio management SaaS. The platform requires high transactional consistency for bookings, payments, and calendar scheduling, while accommodating multiple distinct business domains: Identity, Studios, Discovery, Services, Bookings, Payments, Messaging, Galleries, Reviews, and Subscriptions.

A distributed microservices architecture at this stage would introduce prohibitive operational overhead, network latency, distributed transaction complexity, and fragile consistency without offering business value for current scale. Conversely, an unstructured layered monolith ("controller-service-repository") quickly degrades into cross-domain coupling and god objects.

## Decision
We adopt a **Modular Monolith** organized with **Vertical Slice Architecture**, powered by **Wolverine (`WolverineFx`)** on **ASP.NET Core 10**.

1. **Modular Boundaries:**
   - The application is partitioned into business-aligned modules (`Identity`, `Studios`, `Discovery`, `Services`, `Availability`, `Bookings`, `Payments`, `Messaging`, `Galleries`, `Reviews`, `Subscriptions`, `Notifications`).
   - Modules do not reference each other's persistence entities or database models directly.
   - Cross-module interactions occur strictly via:
     - Wolverine in-process asynchronous command and event messages.
     - Wolverine request/response contracts for synchronous domain queries.
     - Outbox pattern for reliable domain event dispatching.

2. **Vertical Slice Architecture:**
   - Features within modules are organized by functional operations (e.g., `CreateBooking`, `ConfirmDeposit`, `PublishGallery`) rather than horizontal technical layers.
   - Each vertical slice contains its request model, handler, business rules, validation, and response DTO.
   - Wolverine HTTP endpoints (`Wolverine.Http`) bind HTTP requests directly to handler methods, eliminating boilerplate API controllers.

3. **No Secondary Mediator:**
   - Wolverine serves as both the in-process mediator, HTTP endpoint dispatcher, and durable message broker. MediatR is not used.

## Consequences

### Positive
- High cohesion within feature slices; adding or modifying a feature touches localized files.
- Clear module boundaries prevent architectural erosion and allow future extraction into standalone services if specific scalability bottlenecks demand it.
- Wolverine provides built-in transactional middleware (`AutoApplyTransactions`), transactional outbox, durable retries, and clean endpoint generation.
- Rapid testability with isolated unit tests and in-memory/Testcontainers integration tests.

### Negative / Trade-offs
- Developers must maintain discipline regarding cross-module boundary boundaries; referencing another module's DbContext directly is forbidden.
- Wolverine introduces conventions (method signatures like `Handle`, `LoadAsync`) that team members must learn.
