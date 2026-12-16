# Brazil Service Invoicing

[![CI](https://github.com/GabrielPedrosoFerreira/brazil-service-invoicing/actions/workflows/ci.yml/badge.svg)](https://github.com/GabrielPedrosoFerreira/brazil-service-invoicing/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Angular](https://img.shields.io/badge/Angular-planned-DD0031)
![License](https://img.shields.io/badge/license-MIT-green)

**Full stack application that lets small Brazilian companies issue their service invoices in one click, following the new national government standard and the 2026 tax reform.**

**Keywords:** .NET 10 · C# · ASP.NET Core · RESTful Application Programming Interface (REST API) · Angular · TypeScript · Domain-Driven Design (DDD) · Command Query Responsibility Segregation (CQRS) · Clean Architecture · Test-Driven Development (TDD) · xUnit · Continuous Integration/Continuous Deployment (CI/CD) · GitHub Actions · Microsoft Azure

> **In plain words:** in Brazil, every company that sells a service must issue an electronic invoice to the government, called *Nota Fiscal de Serviço Eletrônica* (**NFS-e**), the electronic service invoice. Until recently each city had its own system; now there is a single national one, and new taxes are being added to every invoice. This project automates that process, from filling in the invoice to sending it to the government and keeping its records.

> **Status:** early stage — foundation, architecture and first domain rules. See the [roadmap](#roadmap).

## The story behind it

**Situation:** Brazil is replacing hundreds of city-level invoicing systems with one **National NFS-e** standard, while a tax reform (2026–2033) adds two new taxes to every invoice: **IBS** (*Imposto sobre Bens e Serviços*, a goods and services tax) and **CBS** (*Contribuição sobre Bens e Serviços*, a federal goods and services contribution). Small businesses that issue a few invoices a month still do it by hand in a government portal or pay for third-party platforms.

**Task:** Build a small, reliable issuer that a micro-company under the *Simples Nacional* regime (Brazil's simplified tax system for small businesses) can use every month without tax knowledge, while staying correct as the rules change.

**Action:** Model the tax rules in a well-tested domain layer with DDD, separate writes from reads with CQRS, integrate with the official government REST API, and keep certificates and credentials out of the code.

**Result so far:**

- Built a `Cnpj` value object in C# that validates the *Cadastro Nacional da Pessoa Jurídica* (CNPJ), the Brazilian company registration number, including the new alphanumeric format adopted in July 2026, covered by 18 xUnit tests with 100% line coverage and 96% branch coverage.
- Set up a CI pipeline in GitHub Actions that builds the .NET 10 solution, runs every test and publishes the coverage report on each push, with compiler warnings treated as errors.

**Result (target):** Monthly invoicing reduced to a single click from a saved template, with the new tax fields filled in automatically and an auditable history of every invoice sent.

## Features

- Issue invoices through the official **National NFS-e API**.
- Keep an invoice template per customer, so recurring invoices take one click.
- Calculate and display the new IBS/CBS tax fields.
- Store every issued invoice and its Extensible Markup Language (XML) file for auditing.
- Submit the monthly *Simples Nacional* tax declaration through the *Programa Gerador do Documento de Arrecadação do Simples Nacional – Declaratório* (PGDAS-D) and generate the tax payment slip, the *Documento de Arrecadação do Simples Nacional* (DAS), after an explicit user confirmation.

## Engineering principles

- **Correctness first:** tax rules live in the domain layer and are covered by unit tests, written test-first (TDD).
- **Simplicity:** no feature or abstraction before there is a real need for it.
- **Security:** digital certificates (e-CNPJ A1) and API credentials are never stored in the repository; they are loaded from a secret store (Azure Key Vault).
- **Traceability:** every request sent to government APIs is logged and can be audited.

## Planned architecture

The backend follows **Clean Architecture** with **DDD** and **CQRS**, keeping each layer focused on a single responsibility.

```mermaid
flowchart LR
    UI[Angular single-page application] -->|HTTPS / REST| API[ASP.NET Core API]
    API --> APP[Application<br/>commands and queries]
    APP --> DOM[Domain<br/>entities, value objects, rules]
    APP --> INF[Infrastructure<br/>persistence, gateways]
    INF --> DB[(Database)]
    INF --> NFSE[National NFS-e API]
    INF --> KV[Secret store<br/>certificate and credentials]
```

| Layer | Responsibility |
| --- | --- |
| **Domain** | Entities, value objects and business rules (e.g. `Cnpj`, service invoice, tax breakdown). No external dependencies. |
| **Application** | Use cases as commands (`IssueServiceInvoice`) and queries (`GetIssuedInvoices`), validation and orchestration. |
| **Infrastructure** | Database access, National NFS-e API client, XML signing with the e-CNPJ certificate. |
| **API** | ASP.NET Core endpoints, versioned (`/api/v1`) and documented with OpenAPI. |
| **Web** | Angular single-page application (SPA) in TypeScript for issuing and browsing invoices. |

## Tech stack

| Area | Technology |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core (REST API, minimal APIs) |
| Frontend | Angular, TypeScript (planned) |
| Testing | xUnit, code coverage with Coverlet |
| API docs | OpenAPI (Swagger) |
| CI/CD | GitHub Actions (Azure DevOps Pipelines also considered) |
| Cloud | Microsoft Azure (App Service, Key Vault) — planned |

## Getting started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/GabrielPedrosoFerreira/brazil-service-invoicing.git
cd brazil-service-invoicing
dotnet build
dotnet test
dotnet run --project src/NfseIssuer.Api
```

The API exposes a health check at `GET /health` and, in development, the OpenAPI document at `GET /openapi/v1.json`.

## Project structure

```text
src/
  NfseIssuer.Api/         ASP.NET Core API (entry point)
  NfseIssuer.Domain/      Domain model and business rules
tests/
  NfseIssuer.Domain.Tests/ Unit tests for the domain
```

New layers (Application, Infrastructure, Web) will be added when the first use case needs them.

## Roadmap

Small stages, each with a verifiable definition of done. Nothing real is sent before it passes a test environment or simulation ([ADR 0004](docs/adr/0004-test-before-anything-real-is-sent.md)).

- [x] **Foundation:** repository, solution skeleton, CI pipeline, secret scanning and Architecture Decision Records (ADRs)
- [x] **First domain rule:** `Cnpj` value object supporting the alphanumeric format (July 2026)
- [ ] **Stage 0 – Prerequisites:** e-CNPJ A1 certificate, government API credentials, tax setup confirmed with the accountant
- [ ] **Stage 1 – Invoice spike:** build, validate (official XSD schemas) and sign a service declaration, then send it to the restricted production environment
- [ ] **Stage 2 – Tax slip spike:** calculate the monthly DAS locally and match it against previously paid slips
- [ ] **Stage 3 – Domain and tests:** service invoice, Simples Nacional assessment and DAS models, with CQRS commands and queries
- [ ] **Stage 4 – First test invoice:** issue, query and cancel commands with idempotency, authorized in the test environment
- [ ] **Stage 5 – Angular UI:** monthly screen with pre-filled invoice, tax preview, explicit confirmation before submission, XML/PDF download and certificate expiry alert
- [ ] **Stage 6 – Parallel run:** first real month reviewed by the accountant before submission
- [ ] **Stage 7 – Go live:** fully autonomous monthly cycle

Later versions: Azure Key Vault and encryption at rest (V2); multi-user support with per-user secrets and audit trail (V3).

## Security

- Certificates, keys, `.env` files, local databases and issued invoices are blocked by [`.gitignore`](.gitignore).
- Secrets come from environment variables; see [`.env.example`](.env.example).
- [gitleaks](https://github.com/gitleaks/gitleaks) scans every push in CI and can run locally as a pre-commit hook (`pip install pre-commit && pre-commit install`).
- Details in [ADR 0003](docs/adr/0003-protect-secrets-from-day-one.md).

## Architecture decisions

Key decisions are recorded as ADRs in [`docs/adr`](docs/adr): direct integration with the National NFS-e API, the official PGDAS-D API for the monthly tax slip, secret protection, test-first releases and Azure free-tier hosting.

## Conventions

- **Commits:** [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`, `ci:`).
- **Code:** official [C# coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) and the [Angular style guide](https://angular.dev/style-guide); warnings are treated as errors.
- **Tests:** `Method_Scenario_ExpectedResult` naming; domain rules are written test-first.

## License

Distributed under the [MIT License](LICENSE).
