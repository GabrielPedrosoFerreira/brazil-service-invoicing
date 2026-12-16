# 0006. Use TypeScript end to end: NestJS backend and Angular frontend

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

The project takes an open-source (MIT) National NFS-e issuer written in TypeScript as its main reference for building, validating and signing service declarations. Porting that logic to another language adds the risk of interpreting a tax rule differently from the reference.

## Decision

- **Backend:** Node.js with NestJS, which provides modules, dependency injection and an official CQRS module.
- **Frontend:** Angular.
- One language (TypeScript) across the whole stack.

## Consequences

- Rules can be compared side by side with the reference implementation, lowering the porting risk.
- Shared types between backend and frontend are possible.
- The domain layer stays framework-free, so business rules are tested without NestJS.
