# CLAUDE.md

Touch-screen POS for bars and restaurants. C# / WPF / .NET 10 / EF Core + SQLite / xUnit.

## Start of every session

Read `docs/PROJECT_NOTES.md` first. It has the current step, decisions made and the to-do list.

## Working rules

- Business rules live in `src/PosApp.Core` (services), not in WPF code-behind, so they can be unit tested.
- Never delete sales data: void, deactivate or close instead. Sensitive actions write an `AuditEvent`.
- Add or update tests in `tests/PosApp.Core.Tests` for any rule change, and run `dotnet test` before committing.
- After each major change: update `docs/PROJECT_NOTES.md` (current step, Done, To do), commit, and push to `origin main` (github.com/Zerbedy/POS_Application).
- The user is learning. Explain changes in plain language.

## Commands

```
dotnet build
dotnet test
dotnet run --project src/PosApp
```
