# Hostel Management

A Windows desktop app for running a small hostel: rooms and beds, students, and the
monthly mess (food) budget. Everything stays on your own PC in a single database file.

Originally written in 2018 with WinForms and SQL Server. Rebuilt in 2026 on
**.NET 10 + WPF** with the modern Windows 11 (Fluent) look, safer data handling and
tests. The 2018 code is kept in [`legacy/`](legacy).

## Features

- **Dashboard:** total rooms, free beds, occupancy, students on the mess plan and
  this month's mess spending at a glance.
- **Rooms:** add and edit rooms (AC / non-AC, beds, monthly rent), see free beds,
  filter to rooms with space. A room with students in it can't be deleted by accident.
- **Students:** add students to a room with a free bed, move them between rooms,
  search by name, USN or room, and mark who takes mess food.
- **Mess:** record food purchases by month, see the month's total, search items.
- **Sign-in:** the first start asks you to create your account. Passwords are
  stored as salted PBKDF2 hashes, never as text.
- Follows Windows **light and dark mode** and your accent colour.

## Screenshots

| | |
| --- | --- |
| ![Dashboard](docs/screenshots/dashboard.png) | ![Rooms with the edit panel open](docs/screenshots/rooms-edit.png) |
| ![Students with the add panel open](docs/screenshots/students-add.png) | ![Mess purchases for the month](docs/screenshots/mess.png) |

![Sign-in](docs/screenshots/sign-in.png)

These are rendered from the sample data by CI (`--snapshots`). Each CI run uploads
a fresh set as the `screenshots` artifact.

## Run it

You need Windows 10 or 11 and the
[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/roshan-raj/Hostel-Management.git
cd Hostel-Management
dotnet run --project src/HostelManagement.Wpf -- --demo
```

`--demo` opens a throwaway copy filled with sample data. Sign in as **warden** with
password **demo-password**. Leave `--demo` off to use your real database, which
is created at `%LOCALAPPDATA%\HostelManagement\hostel.db` on first start.

Each CI run also publishes a ready-built app (`HostelManagement-win-x64` artifact).
To use it, install the
[.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) and
run `HostelManagement.exe`.

## Project layout

| Folder | What's in it |
| --- | --- |
| `src/HostelManagement.Core` | Database, business rules and password hashing. No UI, so a Mac app can reuse it. |
| `src/HostelManagement.Wpf` | The Windows app: screens, view models and styles. |
| `tests/HostelManagement.Core.Tests` | Tests for every business rule. |
| `legacy/` | The original 2018 WinForms app, for reference. |
| `docs/` | Architecture, development notes, code review and the Mac plan. |

## Docs

- [Architecture](docs/architecture.md): how the pieces fit together.
- [Development](docs/development.md): build, test, command-line options, database migrations.
- [Code review](docs/code-review.md): bugs found in the 2018 version and how each is fixed.
- [Mac app plan](docs/mac-app-plan.md): how to add a macOS version that shares the core.

## Tech

.NET 10 · WPF with the Fluent theme · CommunityToolkit.Mvvm · EF Core 10 on SQLite ·
xUnit v3 · GitHub Actions

## License

See [LICENSE](LICENSE).
