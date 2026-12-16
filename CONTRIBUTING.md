# Contributing

## Branches and promotion flow

| Branch | Purpose |
| --- | --- |
| `develop` | Integration branch. Every change lands here first and is validated by CI. |
| `main` | Production. Protected: changes arrive only through a pull request from `develop`. |
| `feat/*`, `fix/*` | Short-lived branches for a single change, merged into `develop`. |

```mermaid
flowchart LR
    F[feat/* or fix/*] -->|pull request| D[develop]
    D -->|CI passes| P{Pull request<br/>develop → main}
    P -->|CI + promotion guard pass| M[main / production]
```

1. Create a branch from `develop`, commit and push.
2. Open a pull request into `develop`. CI must pass (lint, build, unit and end-to-end tests, secret and fiscal data scan).
3. When `develop` is green and ready to release, open a pull request from `develop` into `main`.
4. `main` accepts the merge only when CI passes and the source branch is `develop`. Direct pushes to `main` are blocked.

## Commit messages

[Conventional Commits](https://www.conventionalcommits.org/): `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`, `ci:`.

## Before the first commit

Read [SECURITY.md](SECURITY.md) and enable the pre-commit hooks:

```bash
pip install pre-commit
pre-commit install
```
