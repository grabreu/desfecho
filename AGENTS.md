# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Result pattern implementation for .NET, published as two NuGet packages.

| Path                      | What                                         | Stack    |
| ------------------------- | -------------------------------------------- | -------- |
| `src/Desfecho`            | `Desfecho` package                           | .NET     |
| `src/Desfecho.AspNetCore` | `Desfecho.AspNetCore` package (minimal APIs) | .NET     |
| `tests`                   | Unit tests                                   | .NET     |
| `docs/adr`                | Decision records                             | Markdown |

## Before you start

1. Read the README of the area you are changing.
2. Check `docs/adr` for decisions related to your change.

## Ground rules

- **Language:** all code, comments, docs, commit messages and PR descriptions in English.
- **Secrets:** never commit secrets or tokens.
- **Dependencies:** do not add new packages without a clear reason stated in the PR.
- **Decisions:** add an ADR for a new pattern.

## Do not

- Push directly to `main`, force-push, or rewrite history.
- Edit workflows in `.github/workflows` unless the task is about CI/CD.
- Edit accepted ADRs. Supersede them with a new ADR instead.

## Verifying changes

Run the checks in the README of each area you changed.

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org) as `type: summary`, e.g. `docs: update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
- Docs: update the relevant README when behavior, commands or configuration change.
