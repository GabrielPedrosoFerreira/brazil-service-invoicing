# Security and data protection

This repository is public. **Real fiscal data, certificates and credentials must never be committed.** This covers the maintainer's own company and any future customer: taxpayer data is confidential and protected by LGPD (*Lei Geral de Proteção de Dados*, Brazil's data protection law).

## What is protected, and how

| Risk | Protection |
| --- | --- |
| Digital certificate (e-CNPJ A1) or private keys committed | `.gitignore` blocks `*.pfx`, `*.p12`, `*.pem`, `*.key`, `*.cer`, `*.crt`; the certificate file lives outside the repository |
| Passwords, API keys or tokens committed | Secrets only in environment variables (`.env`, ignored; `.env.example` has names only); [gitleaks](https://github.com/gitleaks/gitleaks) in pre-commit and CI; GitHub secret scanning |
| Issued invoices (XML, PDF), exports or local database committed | The application writes all runtime data to `DATA_DIR` (default `./data`, ignored); `.gitignore` also blocks `*.xml`, `*.pdf`, `*.csv`, `*.xlsx`, `*.db`, `*.sqlite`, logs |
| A blocked file forced in with `git add -f` | [`scripts/check-forbidden-files.sh`](scripts/check-forbidden-files.sh) fails the commit (pre-commit) and the pipeline (CI) |
| Sensitive data in logs | Logs never contain passwords, tokens or full signed XML |

Test fixtures must be **anonymized** and are allowed only under `backend/test/fixtures/`.

## Production

- Secrets and the certificate move to **Azure Key Vault**, read through a managed identity (V2).
- Invoices and customer data live in the database and storage of the deployment, never in the repository.
- Multi-customer use requires one secret per customer, encryption at rest and an audit trail (V3).

See [ADR 0003](docs/adr/0003-protect-secrets-from-day-one.md).

## Local setup

```bash
pip install pre-commit
pre-commit install
cp .env.example .env
```

## Reporting a vulnerability

Please do not open a public issue. Contact the maintainer privately through the GitHub profile.
