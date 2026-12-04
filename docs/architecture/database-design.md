# Lensora — Database Architecture & Schema Specification

**Database:** PostgreSQL 17  
**ORM:** Entity Framework Core 10 (Npgsql.EntityFrameworkCore.PostgreSQL)  
**Schema Model:** Multi-schema by Module domain  

---

## 1. Schema Namespaces

To enforce strict module boundaries at the database level, tables are partitioned into PostgreSQL schemas rather than all residing in `public`:

* `identity`: User accounts, credentials, refresh tokens, studio memberships.
* `studios`: Studio business profiles, verification records, locations, team members.
* `services`: Service categories, packages, deliverables, add-ons.
* `availability`: Studio schedules, recurring availability rules, blackout dates, slot reservation holds.
* `bookings`: Bookings, line items, status history audit trail.
* `payments`: Payment attempts, Paystack transactions, refunds, ledger double-entry bookkeeping, payouts.
* `messaging`: Conversations, participants, messages, read states.
* `galleries`: Digital media assets, proofing galleries, favorite selections.
* `reviews`: Verified client reviews, rating aggregates.
* `subscriptions`: SaaS tiers (Starter, Pro, Business), studio subscriptions, feature entitlements.
* `notifications`: Queued notifications, email templates, delivery log.
* `audit`: Immutable administrative action logs.

---

## 2. Table Schemas & Key Fields

### 2.1 `identity` Schema
* `users`
  * `id UUID PRIMARY KEY`
  * `email VARCHAR(255) UNIQUE NOT NULL`
  * `password_hash VARCHAR(500) NOT NULL`
  * `first_name VARCHAR(100) NOT NULL`
  * `last_name VARCHAR(100) NOT NULL`
  * `phone_number VARCHAR(30)`
  * `email_confirmed BOOLEAN NOT NULL DEFAULT FALSE`
  * `role VARCHAR(50) NOT NULL` (`Customer`, `StudioOwner`, `PlatformAdmin`)
  * `is_active BOOLEAN NOT NULL DEFAULT TRUE`
  * `created_at_utc TIMESTAMPTZ NOT NULL`
  * `updated_at_utc TIMESTAMPTZ NOT NULL`
* `studio_members`
  * `id UUID PRIMARY KEY`
  * `studio_id UUID NOT NULL` (Index)
  * `user_id UUID NOT NULL REFERENCES identity.users(id)`
  * `member_role VARCHAR(50) NOT NULL` (`Owner`, `Manager`, `TeamMember`)
  * `joined_at_utc TIMESTAMPTZ NOT NULL`
  * `UNIQUE(studio_id, user_id)`

### 2.2 `studios` Schema
* `studios`
  * `id UUID PRIMARY KEY`
  * `owner_id UUID NOT NULL REFERENCES identity.users(id)`
  * `name VARCHAR(200) NOT NULL`
  * `slug VARCHAR(100) UNIQUE NOT NULL` (Index, e.g. `adevisuals`)
  * `headline VARCHAR(300)`
  * `bio TEXT`
  * `cover_image_url VARCHAR(1000)`
  * `avatar_url VARCHAR(1000)`
  * `primary_category VARCHAR(100) NOT NULL`
  * `city VARCHAR(100) NOT NULL` (Index)
  * `country VARCHAR(100) NOT NULL DEFAULT 'Nigeria'`
  * `country_code VARCHAR(3) NOT NULL DEFAULT 'NG'`
  * `is_verified BOOLEAN NOT NULL DEFAULT FALSE`
  * `is_accepting_bookings BOOLEAN NOT NULL DEFAULT TRUE`
  * `created_at_utc TIMESTAMPTZ NOT NULL`

### 2.3 `services` Schema
* `packages`
  * `id UUID PRIMARY KEY`
  * `studio_id UUID NOT NULL` (Index)
  * `name VARCHAR(200) NOT NULL`
  * `tagline VARCHAR(300)`
  * `category VARCHAR(100) NOT NULL`
  * `base_price_minor_units BIGINT NOT NULL` (e.g. `18500000` = ₦185,000)
  * `currency VARCHAR(3) NOT NULL DEFAULT 'NGN'`
  * `duration_hours INT NOT NULL`
  * `turnaround_days INT NOT NULL`
  * `is_popular BOOLEAN NOT NULL DEFAULT FALSE`
  * `is_active BOOLEAN NOT NULL DEFAULT TRUE`
  * `deliverables JSONB NOT NULL DEFAULT '[]'`
* `package_add_ons`
  * `id UUID PRIMARY KEY`
  * `package_id UUID NOT NULL REFERENCES services.packages(id)`
  * `name VARCHAR(200) NOT NULL`
  * `price_minor_units BIGINT NOT NULL`
  * `description TEXT`

### 2.4 `availability` Schema
* `schedules`
  * `id UUID PRIMARY KEY`
  * `studio_id UUID NOT NULL` (Index)
  * `working_days INT[] NOT NULL` (e.g. `[1, 2, 3, 4, 5]`)
  * `start_time TIME NOT NULL DEFAULT '09:00:00'`
  * `end_time TIME NOT NULL DEFAULT '18:00:00'`
* `blackout_dates`
  * `id UUID PRIMARY KEY`
  * `studio_id UUID NOT NULL` (Index)
  * `date DATE NOT NULL`
  * `reason VARCHAR(255)`
  * `UNIQUE(studio_id, date)`
* `reservation_holds`
  * `id UUID PRIMARY KEY`
  * `studio_id UUID NOT NULL`
  * `customer_id UUID NOT NULL`
  * `date DATE NOT NULL`
  * `expires_at_utc TIMESTAMPTZ NOT NULL` (Index for sweep)

### 2.5 `bookings` Schema
* `bookings`
  * `id UUID PRIMARY KEY`
  * `booking_reference VARCHAR(30) UNIQUE NOT NULL` (Index, e.g. `LEN-849201`)
  * `studio_id UUID NOT NULL` (Index)
  * `customer_id UUID NOT NULL REFERENCES identity.users(id)`
  * `package_id UUID NOT NULL`
  * `package_name VARCHAR(200) NOT NULL`
  * `package_duration_hours INT NOT NULL`
  * `shoot_date DATE NOT NULL` (Index)
  * `time_slot VARCHAR(100) NOT NULL`
  * `location_type VARCHAR(50) NOT NULL` (`Studio`, `OnLocation`, `Destination`)
  * `venue_address VARCHAR(500) NOT NULL`
  * `city VARCHAR(100) NOT NULL`
  * `creative_brief TEXT NOT NULL`
  * `moodboard_url VARCHAR(1000)`
  * `base_price_minor_units BIGINT NOT NULL`
  * `addons_total_minor_units BIGINT NOT NULL DEFAULT 0`
  * `service_fee_minor_units BIGINT NOT NULL DEFAULT 0`
  * `tax_minor_units BIGINT NOT NULL DEFAULT 0`
  * `total_minor_units BIGINT NOT NULL`
  * `deposit_required_minor_units BIGINT NOT NULL`
  * `deposit_paid_minor_units BIGINT NOT NULL DEFAULT 0`
  * `balance_remaining_minor_units BIGINT NOT NULL`
  * `currency VARCHAR(3) NOT NULL DEFAULT 'NGN'`
  * `status VARCHAR(50) NOT NULL` (`Draft`, `PendingPayment`, `Confirmed`, `InProgress`, `Production`, `Delivered`, `Completed`, `Cancelled`)
  * `created_at_utc TIMESTAMPTZ NOT NULL`
  * `updated_at_utc TIMESTAMPTZ NOT NULL`
* `booking_status_history`
  * `id UUID PRIMARY KEY`
  * `booking_id UUID NOT NULL REFERENCES bookings.bookings(id)`
  * `from_status VARCHAR(50)`
  * `to_status VARCHAR(50) NOT NULL`
  * `changed_by_user_id UUID`
  * `notes VARCHAR(500)`
  * `timestamp_utc TIMESTAMPTZ NOT NULL`

### 2.6 `payments` Schema
* `payment_attempts`
  * `id UUID PRIMARY KEY`
  * `booking_id UUID NOT NULL REFERENCES bookings.bookings(id)`
  * `gateway VARCHAR(50) NOT NULL` (`Paystack`, `SimulatedDev`)
  * `transaction_reference VARCHAR(100) UNIQUE NOT NULL` (Index)
  * `amount_minor_units BIGINT NOT NULL`
  * `currency VARCHAR(3) NOT NULL DEFAULT 'NGN'`
  * `status VARCHAR(50) NOT NULL` (`Initiated`, `Verified`, `Failed`, `Abandoned`)
  * `raw_payload JSONB`
  * `created_at_utc TIMESTAMPTZ NOT NULL`
  * `verified_at_utc TIMESTAMPTZ`
* `ledger_entries`
  * `id UUID PRIMARY KEY`
  * `booking_id UUID NOT NULL REFERENCES bookings.bookings(id)`
  * `entry_type VARCHAR(50) NOT NULL` (`DepositReceived`, `CommissionDeducted`, `StudioEarningsCredited`, `PayoutDisbursed`, `RefundIssued`)
  * `account VARCHAR(100) NOT NULL` (`Customer`, `Escrow`, `PlatformRevenue`, `StudioPayable`)
  * `debit_minor_units BIGINT NOT NULL DEFAULT 0`
  * `credit_minor_units BIGINT NOT NULL DEFAULT 0`
  * `currency VARCHAR(3) NOT NULL DEFAULT 'NGN'`
  * `description VARCHAR(300) NOT NULL`
  * `created_at_utc TIMESTAMPTZ NOT NULL`

---

## 3. Financial Consistency & Concurrency Protection

1. **Integer Minor Units:** All monetary values stored as 64-bit integer (`BIGINT`) minor units (e.g. kobo for NGN, cents for USD/EUR). No floating-point operations.
2. **Double-Booking Prevention:** An explicit unique conditional index on `(studio_id, shoot_date) WHERE status NOT IN ('Cancelled', 'Refunded')` prevents simultaneous active bookings on conflicting slots.
3. **Optimistic Concurrency:** Bookings and Reservation records carry an `xmin` / `concurrency_token` column to detect and reject concurrent updates.
