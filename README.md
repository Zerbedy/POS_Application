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

- [ ] Staff PIN login
- [ ] Menu with categories and product buttons
- [ ] Open tabs, add and void items
- [ ] Take payment (cash / card recorded)
- [ ] End-of-shift cash-up
- [ ] Audit trail: voids, discounts and drawer opens per staff member, shortages per shift

Later: receipt and kitchen printers, card terminal integration, stock control, cloud sync.

## Running

Requires the .NET 10 SDK on Windows.

```
dotnet build
dotnet run --project src/PosApp
dotnet test
```
