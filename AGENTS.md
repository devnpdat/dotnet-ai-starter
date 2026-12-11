# Agent guide

Instructions for AI coding agents (Claude Code, Cursor, Copilot, Codex…) working in this repo.
Humans: this is also the shortest accurate description of how the project works.

## Verify — run before saying "done"

```sh
dotnet build                          # warnings are errors
dotnet test                           # must be all green
dotnet format --verify-no-changes     # style is enforced in CI
```

If any of these fail, the task is not finished. Never report success from reading code alone.

## Workflow: tests first

1. Write or change a test in `tests/Starter.Api.Tests` that describes the behaviour. Run it and watch it **fail**.
2. Make the smallest change in `src/Starter.Api` that turns it green.
3. Run the full verify block above.
4. In your summary, list the tests you added and paste the final `dotnet test` line.

Bug fix = first a test that reproduces the bug, then the fix.

## Layout

| Path | What |
|---|---|
| `src/Starter.Api/Program.cs` | Composition root: DI, middleware, endpoint mapping. Keep it short. |
| `src/Starter.Api/<Feature>/` | One folder per feature: records, store interface, `Map<Feature>Endpoints()`. |
| `tests/Starter.Api.Tests/` | `*ApiTests` boot the real app with `WebApplicationFactory<Program>`; `*StoreTests` are plain unit tests. |

To add a feature, copy the shape of `Todos/` — do not add controllers, MediatR, or a repository base class.

## Rules

- **HTTP contract:** `201 + Location` on create, `204` on delete, `404` for unknown ids, `400 ValidationProblem` (RFC 9457) for bad input. Every rule needs a test.
- **Validation** lives at the endpoint edge; return field-keyed errors (`{ "title": [...] }`).
- **Time:** inject `TimeProvider`, never call `DateTime.Now` / `DateTimeOffset.UtcNow` in `src/`.
- **State:** shared state must be thread-safe; prove it with a concurrency test (see `InMemoryTodoStoreTests`).
- **Dependencies:** do not add NuGet packages without saying why in the summary.
- **Secrets:** never commit connection strings or keys; use user-secrets or environment variables.
- **Scope:** change only what the task needs. No drive-by refactors, no reformatting untouched files.

## Done means

- [ ] Verify block passes locally
- [ ] New behaviour has a test that failed before the change
- [ ] README updated if a public endpoint changed
