# 0005. Host on Microsoft Azure free tiers

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

Usage is a few minutes per month for a single company. Hosting must cost close to zero.

## Decision

| Component | Azure service | Plan |
| --- | --- | --- |
| Angular frontend | Static Web Apps | Free |
| Backend API | App Service (Linux) | Free F1 |
| Database | Azure SQL Database | Free offer, set to pause at the free limit |
| Certificate and credentials | Key Vault | Standard (pay per operation) |
| CI/CD | GitHub Actions / Azure DevOps Pipelines | Free minutes |

A budget alert of USD 1 is created before any resource. Container Apps (consumption plan) is the next step if F1 limits are reached.

## Consequences

- Estimated cost below USD 0.01 per month.
- Free tiers have no SLA, which is acceptable for this usage; the government web portals remain a manual fallback.
