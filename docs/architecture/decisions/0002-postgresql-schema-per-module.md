# ADR 0002: PostgreSQL Schema-per-Module Data Isolation

## Status
Accepted

## Context
Lensora serves two distinct business models: a customer-facing creative services marketplace and a studio management SaaS. While all modules reside within a single deployment unit (Modular Monolith), sharing a single default `public` schema in PostgreSQL invites accidental cross-module joins, foreign keys across module boundaries, and tightly coupled database migrations. 

However, provisioning separate physical databases for each module would introduce distributed transaction coordination (2PC) and operational burdens that are inappropriate for the current phase.

## Decision
We implement a **Single PostgreSQL Database with Schema-per-Module Isolation** managed by Entity Framework Core 10.

1. **Schema Partitioning:**
   - Each business module owns a dedicated schema in PostgreSQL:
     - `identity`
     - `studios`
     - `services`
     - `availability`
     - `bookings`
     - `payments`
     - `messaging`
     - `galleries`
     - `reviews`
     - `subscriptions`
     - `notifications`
   - The default `public` schema is reserved for shared system extensions (e.g., `uuid-ossp`, `pg_trgm`) and Wolverine outbox tables.

2. **Foreign Key Boundaries:**
   - No cross-schema foreign keys are permitted.
   - Cross-module relationships are stored as raw foreign identifiers (e.g., `bookings.bookings.studio_id UUID NOT NULL` stores the studio's ID, without a foreign key constraint referencing `studios.studios.id`).
   - Referential consistency across modules is enforced at the domain/application layer and verified asynchronously via domain events and idempotent saga handlers.

3. **EF Core Configuration:**
   - Each module defines its own entity configurations and maps them to its designated schema using `builder.ToTable("TableName", "schema_name")`.
   - The unified `LensoraDbContext` discovers and applies all module entity configurations during model creation.

## Consequences

### Positive
- Enforces strong logical isolation between module data domains.
- Prevents database-level coupling and unauthorized ad-hoc cross-boundary SQL joins.
- Enables independent migration and zero-downtime schema evolution per module.
- Simplifies future data partitioning or extraction to microservices if ever needed.

### Negative / Trade-offs
- No cascading deletes across module boundaries; orphaned data cleanup must be handled via domain events or background reconciliation jobs.
- Test environments using SQLite (for in-memory fast integration tests) do not enforce PostgreSQL schemas natively, requiring schema prefixes to be handled gracefully in SQLite mode.
