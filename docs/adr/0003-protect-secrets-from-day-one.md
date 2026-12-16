# 0003. Protect certificates and secrets from the first commit

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

The most sensitive asset is the company's e-CNPJ A1 digital certificate: with the file and its password, anyone can issue and cancel invoices on the company's behalf. API credentials and taxpayer data (LGPD, Brazil's data protection law) must also stay private.

## Decision

Mandatory from the first commit (V1):

- `.gitignore` blocks certificates and keys (`*.pfx`, `*.p12`, `*.pem`, `*.key`), `.env` files, local databases, logs, and invoice files (`*.xml`, `*.pdf`); runtime data is written to an ignored `data/` folder.
- A forbidden-files check fails the commit and the CI pipeline if any of those files is forced in with `git add -f`.
- Secrets only in environment variables; `.env.example` documents the variable names with empty values.
- The certificate file lives outside the repository.
- [gitleaks](https://github.com/gitleaks/gitleaks) runs as a pre-commit hook and in the CI pipeline to block committed secrets.
- Logs never contain passwords, tokens or full signed XML.

Later versions:

- **V2:** secrets move to Azure Key Vault, read through a managed identity; database encryption at rest.
- **V3:** one secret per user, key rotation and an audit trail, required before serving other companies.

## Consequences

- No secret is ever written in the code or pushed to GitHub, even by mistake.
- Local setup needs one extra step: copy `.env.example` to `.env`.
