# Project notes

Running notes on what's been built, what's being worked on, and what comes next.
Update this at the end of every work session so anyone (including Claude) can pick up where we left off.

**Last updated:** 2026-12-17

---

## Where we are right now

**Current step:** Data layer and admin sign-in are done. No screens yet: running the app shows an empty window.

**Next step:** Build the sign-in screen (big number pad) and the main order screen.
Still to decide: dark or light theme.

---

## What this project is

A touch-screen POS for bars and restaurants, built as a CV project by someone who works behind the bar.

Three goals guide every decision:

1. **Easy to use:** one main screen, big buttons, two taps or fewer for anything a bartender does.
2. **Easy to change:** managers edit the menu, prices and colours on the till itself. Developers change one model class to add a field.
3. **Easy to get data from:** one SQLite file, plain-English table names, every action recorded with who and when, CSV/Excel export.

What should make it stand out: the **cash story**. Every void, discount and drawer opening is recorded against a staff member, and cash-up shows shortages per shift.

---

## Decisions made (and why)

| Decision | Why |
|---|---|
| C# + WPF on .NET 10 | Already know C#; WPF is light on modest Windows machines and supports touch. .NET 10 is the long-term support release. |
| SQLite, one local file | Works with no internet. Easy to back up (copy the file) and to inspect (DB Browser for SQLite). |
| EF Core | Change the database by editing a C# class. Common in job adverts. |
| Enums stored as words | Database shows `Card`, `Void`, `Paid` instead of 0/1/2, so it's readable without the code. |
| Tab lines copy name and price at sale time | Changing a price later doesn't rewrite past sales. |
| Nothing is deleted | Voided items, retired products and inactive staff stay in the database so history and audits are complete. |
| PIN-only sign-in | Fastest at a busy bar. PINs therefore must be unique. |
| PINs hashed (PBKDF2), not stored | Someone opening the database file can't read PINs. |
| Card payments recorded only | Use a separate card machine for now. Integration comes later. |

### Admin access

- **Roles:** `Bartender`, `Manager` and `Admin`. Admin has owner-level access to staff, menu, settings and all data.
- **No default admin code in release builds.** A fresh install has no staff. The app must show a first-run setup screen where the owner creates the admin (`StaffService.NeedsSetup()` / `CreateFirstAdmin()`).
- **Development builds** (Debug, which is what Visual Studio runs by default) use a separate database file and are seeded with known PINs:

  | Who | Role | PIN |
  |---|---|---|
  | Admin | Admin | `000000` |
  | Manager | Manager | `1234` |
  | Sam | Bartender | `1111` |

- **PIN rules:** admin PINs are 6–8 digits and staff PINs are 4–8. Easy guesses like `1111` or `123456` are refused, and every PIN must be unique. The demo PINs skip these rules because they're development-only.
- **Lockout:** after 5 wrong PINs, sign-in is blocked for 30 seconds. Every failed attempt is written to `AuditEvents`.
- **Only an admin can add staff.**

### Database files

| Build | File |
|---|---|
| Debug (development) | `%LocalAppData%\PosApp\pos-dev.db` |
| Release (real use) | `%LocalAppData%\PosApp\pos.db` |

The database is created with `EnsureCreated()` on startup. If you change a model class during development, delete `pos-dev.db` and it will be recreated with demo data.
**Before a real venue uses it, switch to EF Core migrations** so existing data survives schema changes.

---

## Done

### 2026-12-17
- Created the solution: `src/PosApp` (WPF UI), `src/PosApp.Core` (models, rules, data) and `tests/PosApp.Core.Tests` (xUnit).
- Created the public GitHub repo [Zerbedy/POS_Application](https://github.com/Zerbedy/POS_Application).
- Data model: `Staff`, `Categories`, `Products`, `Tabs`, `TabLines`, `Payments`, `AuditEvents`.
- `TabService`: open a tab, add items, void items (audited), take cash, card or split payments with change. A tab closes automatically when fully paid.
- `StaffService`: PIN sign-in with lockout, first-run admin setup, and admins adding staff with PIN rules.
- Demo bar menu (beer, cider, spirits, wine, soft drinks, food) seeded in development builds.
- 22 unit tests, all passing.

---

## To do

### Version 1
- [ ] Sign-in screen (number pad)
- [ ] First-run setup screen (create the admin)
- [ ] Main order screen: categories, product buttons, current tab, Cash and Card buttons
- [ ] Open tabs list: switch between tabs
- [ ] Payment screen: amount tendered, change due
- [ ] Manager approval for voids (manager enters PIN)
- [ ] Discounts (audited)
- [ ] Shifts and cash-up: opening float, counted cash, shortage or overage per shift
- [ ] Admin screens: edit menu and staff on the till
- [ ] Reports and CSV/Excel export
- [ ] Switch to EF Core migrations

### Later
- Receipt and kitchen printers
- Card terminal integration
- Stock control
- Cloud sync and multiple tills

---

## How to pick up again

1. Open `PosApplication.slnx` in Visual Studio, or run `dotnet build` in this folder.
2. Read **Where we are right now** at the top of this file.
3. Run `dotnet test` to confirm everything still passes.
4. If working with Claude Code, it reads `CLAUDE.md` automatically, which points it here.
