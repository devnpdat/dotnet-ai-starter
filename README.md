# dotnet-ai-starter

[![ci](https://github.com/devnpdat/dotnet-ai-starter/actions/workflows/ci.yml/badge.svg)](https://github.com/devnpdat/dotnet-ai-starter/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![License: MIT](https://img.shields.io/badge/license-MIT-green)

A small ASP.NET Core minimal API template set up so that **AI coding agents produce verifiable work**, not just plausible-looking diffs.

Most agent mistakes in backend code are not syntax errors — they are a missing 404, a validation rule nobody tested, a race on shared state, or "done" reported without running the tests. This template makes those mistakes visible:

- **`AGENTS.md` / `CLAUDE.md`** — one verify block, a tests-first workflow, HTTP contract rules and a "done means" checklist the agent must satisfy.
- **Tests first, through the real HTTP pipeline** — `WebApplicationFactory<Program>` integration tests plus a concurrency test for the store.
- **Strict build** — warnings as errors, recommended analyzers, `dotnet format` enforced in CI.
- **Pre-approved verify loop** — `.claude/settings.json` allows `dotnet build/test/format` so Claude Code can iterate without permission prompts, and denies reading local secret files.

## Quick start

```sh
dotnet test                                   # 15 tests
dotnet run --project src/Starter.Api          # then: curl localhost:5xxx/health
```

Requires the .NET 10 SDK.

## The sample API

| Method | Route | Result |
|---|---|---|
| GET | `/health` | `200 {"status":"ok"}` |
| GET | `/todos` | `200` list, creation order |
| GET | `/todos/{id}` | `200` or `404` |
| POST | `/todos` `{ "title": "..." }` | `201` + `Location`, or `400` ValidationProblem |
| PATCH | `/todos/{id}` `{ "title"?, "done"? }` | `200`, `400` or `404` |
| DELETE | `/todos/{id}` | `204` or `404` |

Storage is an in-memory `ITodoStore`; replace it with a database behind the same interface.

## Using it with an agent

Ask for a feature the way you would ask a colleague:

> Add a `dueDate` to todos. Reject dates in the past.

`AGENTS.md` steers the agent to write failing tests first (`TimeProvider` makes "the past" testable), implement, run the verify block and report the test output — so reviewing the result starts from evidence.

## Layout

```
src/Starter.Api/          Program.cs + one folder per feature (Todos/)
tests/Starter.Api.Tests/  HTTP-level tests + store unit tests
AGENTS.md  CLAUDE.md      agent instructions (CLAUDE.md imports AGENTS.md)
.claude/settings.json     Claude Code permissions
.github/workflows/ci.yml  build → format check → test
```

## Contributing

Issues and PRs welcome. Keep the template small: changes should make agent output easier to verify, not add framework layers.

## License

[MIT](LICENSE)
