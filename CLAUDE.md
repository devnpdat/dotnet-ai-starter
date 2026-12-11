# CLAUDE.md

@AGENTS.md

## Claude Code specifics

- `dotnet build`, `dotnet test` and `dotnet format` are pre-approved in `.claude/settings.json`, so the verify loop runs without prompts.
- For anything larger than a one-file change, write a short plan (files to touch, tests to add) before editing.
