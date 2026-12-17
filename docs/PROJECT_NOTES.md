# Project notes

Running notes on what's been built, what's being worked on, and what comes next.
Update this at the end of every work session so anyone (including Claude) can pick up where we left off.

**Last updated:** 2026-12-17

---

## Where we are right now

**Current step:** The sign-in and order screens work end to end. Sign in, tap drinks onto a tab, void an item with a reason, and pay by cash (with change) or card. The app is dark by default, with a light theme one tap away.

**Next step:** Pick from the version 1 list below. Suggested order:
1. **First-run setup screen.** A release build has no staff and can't be signed into until this exists.
2. **Manager approval for voids.** A bartender's void needs a manager PIN.
3. **Shifts and cash-up.** This is the feature that makes the app stand out.

**Known gaps:**
- Each tap adds its own line, so a round of 5 lagers shows 5 lines.
- Card always pays the full balance. Splits work by taking part in cash first.
- Empty tabs can't be cancelled or renamed yet.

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
| MVVM with CommunityToolkit.Mvvm | Screens (XAML) only display. What happens on a tap lives in view models, and business rules live in Core services. This is the standard WPF pattern and keeps the logic testable. |
| Dark theme by default, light available | Dark is easier on the eyes in a dim bar. Colours live in `Themes/Dark.xaml` and `Themes/Light.xaml` with identical keys. `ThemeManager` swaps them while the app runs. |
| Theme saved per till, not in the database | A bar till might run dark while the office PC runs light. Saved in `%LocalAppData%\PosApp\settings.json`. |
| Money in the computer's regional format | Shows R128,00 on a South African PC and £ in the UK, with no hard-coded currency. |
| Tapping a product with no tab open starts one | Makes a quick sale two taps: product, then Cash or Card. |

### How the screens are built

| Where | What |
|---|---|
| `src/PosApp/Themes/` | `Dark.xaml` and `Light.xaml` hold the colours. `Controls.xaml` holds the button, list and dialog styles. |
| `src/PosApp/Views/` | The screens: `SignInView` (number pad) and `OrderView` (tabs, menu, current tab, dialogs). |
| `src/PosApp/ViewModels/` | What each screen does. `MainViewModel` handles the top bar and switching screens. |
| `src/PosApp/Services/` | `ThemeManager` and `DeviceSettings`. |

To add a theme colour, add the same key to both `Dark.xaml` and `Light.xaml`, then use it with `{DynamicResource KeyName}`.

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
- Admin role, first-run admin logic, PIN rules and lockout. Development admin PIN `000000`.
- Moved PosApp to the top of the solution so Visual Studio starts the right project.
- **Sign-in screen:** big number pad. It also works with a keyboard (digits, Backspace, Esc, Enter). Development builds show the demo PINs at the bottom.
- **Order screen:**
  - open tabs on the left, plus a New tab button;
  - coloured category pills and product buttons in the middle;
  - the current tab on the right, with a To pay total and Cash and Card buttons.
- **Voids:** tap an item, then Void item, then pick a reason. The item stays visible, crossed out with the reason.
- **Cash:** quick amounts (Exact plus the next round notes) or a keypad. It shows change due.
- **Theme:** the toggle in the top bar switches dark and light and is remembered.
- Clicked through the whole flow in the running app and checked screenshots. 30 unit tests, all passing.

---

## To do

### Version 1
- [x] Sign-in screen (number pad)
- [ ] First-run setup screen (create the admin)
- [x] Main order screen: categories, product buttons, current tab, Cash and Card buttons
- [x] Open tabs list: switch between tabs
- [x] Payment screen: amount tendered, change due
- [ ] Settings screen (admin): move the theme choice there, along with venue name etc.
- [ ] Quantity: group repeated taps into one line ("5 × Draught Lager")
- [ ] Rename or cancel a tab
- [ ] Split card payments (enter an amount)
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

1. Open `PosApplication.slnx` in Visual Studio (not the folder). **PosApp** must be the startup project: right-click it and choose Set as Startup Project. Press F5.
2. Read **Where we are right now** at the top of this file.
3. Run `dotnet test` to confirm everything still passes.
4. If working with Claude Code, it reads `CLAUDE.md` automatically, which points it here.
