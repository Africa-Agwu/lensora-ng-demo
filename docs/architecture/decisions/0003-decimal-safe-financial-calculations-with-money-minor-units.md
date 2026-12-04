# ADR 0003: Decimal-Safe Financial Calculations with Integer Minor Units

## Status
Accepted

## Context
Financial transactions on Lensora involve marketplace commission deductions (default 12%), booking deposits (default 35%), studio payouts, subscription billing, and multi-currency transactions (commencing in Nigerian Naira `NGN` with future expansion to `USD`, `GBP`, `EUR`).

Floating-point numbers (`float`, `double`) introduce catastrophic rounding errors due to binary floating-point representation. Furthermore, calculating percentages using naive division or standard round-half-up operations across multiple splits can create "missing kobo/cents" discrepancies where:
$$\text{Deposit} + \text{Remaining Balance} \neq \text{Total Price}$$
or
$$\text{Studio Payout} + \text{Platform Commission} \neq \text{Collected Amount}$$

Such discrepancies compromise financial ledgers, auditability, and regulatory compliance.

## Decision
We enforce strict financial precision across the domain model using an immutable `Money` value object backed by 64-bit integer minor units (`long AmountInMinorUnits`).

1. **Minor Unit Storage:**
   - All monetary values are represented as integer minor units:
     - 1 NGN = 100 Kobo (represented as `100L`)
     - 1 USD = 100 Cents (represented as `100L`)
   - Floating-point types (`float`, `double`) are strictly prohibited in financial entities, domain services, DTOs, and persistence schemas.
   - Standard database columns store monetary amounts as `BIGINT` (or `numeric(18,0)`).

2. **Strict Currency Pairing:**
   - The `Money` value object encapsulates both `long AmountInMinorUnits` and `string Currency` (ISO 4217 standard).
   - Arithmetic operations (`+`, `-`, comparisons) between mismatched currencies throw an `InvalidOperationException`.

3. **Rounding Rules and Percentage Allocations:**
   - Percentage calculations (commissions, deposits) use high-precision intermediate `decimal` calculations and explicit rounding strategies:
     $$\text{MinorUnits} = \text{round}\left(\frac{\text{AmountInMinorUnits} \times \text{Percentage}}{100}, \text{MidpointRounding.ToEven}\right)$$
   - When splitting an amount (e.g., Deposit vs Balance), the remaining balance is computed by subtraction rather than an independent percentage calculation:
     $$\text{Balance} = \text{Total} - \text{Deposit}$$
     This guarantees that the sum of parts is mathematically identical to the whole.

4. **Client-Side Financial Trust:**
   - Client applications (browser, mobile) never dictate price totals, commission amounts, or deposit sums.
   - The backend recalculates all package prices, add-on costs, deposits, and platform fees authoritatively from the service catalog.

## Consequences

### Positive
- Zero rounding drift or missing minor units across all transactions.
- Fully compliant with international financial accounting standards.
- Safe arithmetic across 64-bit bounds ($> 9 \times 10^{16}$ minor units, exceeding quadrillions in major units).

### Negative / Trade-offs
- Developers must convert between major units (for user-facing display) and minor units (for domain calculations and storage). Display formatting utilities (`Money.ToString()`) handle this explicitly.
