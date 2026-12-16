# 0001. Issue invoices directly through the National NFS-e API

- **Status:** Accepted
- **Date:** 2026-12-15

## Context

Service invoices can be issued either directly through the government's free National NFS-e API (*Sefin Nacional*) or through a paid third-party invoicing platform that wraps the same API. The expected volume is about one invoice per month.

A third-party platform removes work (XML digital signature, mutual TLS with the certificate, payload compression), but it costs a fixed monthly fee and requires uploading the company's digital certificate to an external provider.

## Decision

Integrate directly with the National NFS-e API. Keep the integration behind a gateway interface in the application layer so that a third-party provider can be plugged in as a fallback without changing the domain.

## Consequences

- No fixed cost and the certificate never leaves our infrastructure.
- We own the XML signature (XMLDSig, RSA-SHA256) and mutual TLS code, covered by tests against the official XSD schemas and the government test environment.
- A third-party provider remains a plan B if the direct integration is blocked.
