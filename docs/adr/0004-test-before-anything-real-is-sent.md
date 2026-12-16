# 0004. Nothing real is sent before it passes a test environment or simulation

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

An authorized invoice and a submitted tax declaration have legal effect. Mistakes are costly to reverse.

## Decision

- Invoices are first issued in the government's **restricted production** environment, which has no fiscal value, and generated XML is validated against the official XSD schemas in automated tests.
- Tax amounts are calculated locally and compared with previously paid slips before any submission.
- The first real month runs in parallel with the accountant, who reviews the invoice and the slip before they are sent.

## Consequences

- Every release path has a verifiable "definition of done" before touching production.
- Test fixtures are built from anonymized data only; real invoices never enter the repository.
