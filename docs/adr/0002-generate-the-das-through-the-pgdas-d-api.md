# 0002. Generate the monthly tax slip through the official PGDAS-D API

- **Status:** Accepted
- **Date:** 2026-12-14

## Context

Companies under *Simples Nacional* declare their revenue every month in the PGDAS-D and pay a single tax slip, the *Documento de Arrecadação do Simples Nacional* (DAS). Invoicing alone is not enough: the product must handle both the invoice and the DAS.

Options were a paid API from a government IT provider, or the free PGDAS-D API announced by Receita Federal (Brazil's federal revenue service), with the first release planned for January 2027.

## Decision

Use the free official PGDAS-D API (OAuth2 client credentials). The paid provider and the manual PGDAS-D web portal remain fallbacks.

Submitting a declaration cannot be undone (only replaced by an amended declaration), so this step always requires an explicit user confirmation in the UI.

The *Simples Nacional* activity code is modeled as a versioned table by validity period (until 2026, 2027–2032, from 2033), never as a fixed enum.

## Consequences

- No cost and the DAS is the same official document issued by the government portal.
- The API documentation is still under construction; the integration starts after it is published.
- The activity code is a business decision made with the accountant, never inferred by the system.
