# POS Application

A touch-first point-of-sale system for bars and restaurants, built by someone who works behind the bar.

Lightweight Windows desktop app designed for touch-screen terminals: big targets, few taps, readable in a dark, busy venue, and it keeps working when the internet doesn't.

## Stack

- C# / WPF on .NET 10
- SQLite (local, offline-first)
- xUnit for tests

## Project layout

```
src/PosApp          WPF touch UI
src/PosApp.Core     Domain models, business rules, data access
tests/PosApp.Core.Tests
```

## Roadmap (v1)

- [x] Staff PIN login
- [x] Menu with categories and product buttons
- [x] Open tabs, add and void items
- [x] Take payment (cash / card recorded)
- [x] Dark and light themes
- [ ] End-of-shift cash-up
- [ ] Audit trail: voids, discounts and drawer opens per staff member, shortages per shift

Later: receipt and kitchen printers, card terminal integration, stock control, cloud sync.

## Your data

Everything lives in one SQLite file at `%LocalAppData%\PosApp\pos.db`. Back it up by copying it, or open it in [DB Browser for SQLite](https://sqlitebrowser.org/) to query it directly. Table and column names are plain English and statuses are stored as words (`Paid`, `Card`, `Void`).

| Table | What's in it |
|---|---|
| `Staff` | Names, roles, hashed PINs |
| `Categories`, `Products` | The menu |
| `Tabs` | Each open or closed tab |
| `TabLines` | Every item rung up, including voided ones (with who voided it and why) |
| `Payments` | Cash and card payments against tabs |
| `AuditEvents` | Sign-ins, voids, discounts, cash drawer opens |

Development builds use a separate `pos-dev.db` seeded with a demo bar menu and known PINs: Admin `000000`, Manager `1234`, Bartender `1111`. Release builds start empty and ask the owner to create an admin on first run.

Progress, decisions and next steps are in [docs/PROJECT_NOTES.md](docs/PROJECT_NOTES.md).

## Running

Requires the .NET 10 SDK on Windows.

```
dotnet build
dotnet run --project src/PosApp
dotnet test
```
