# Hostel Management

A desktop app for running a small hostel: rooms and beds, students, and the monthly
mess (food) budget. It runs on **Windows** and **Mac**, and everything stays on your
own computer in a single database file.

Originally written in 2018 with WinForms and SQL Server. Rebuilt in 2026 on
**.NET 10**: a WPF app with the modern Windows 11 (Fluent) look, and an Avalonia app
for the Mac, both sharing the same data, rules and screen logic. The 2018 code is
kept in [`legacy/`](legacy).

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
- Follows Windows **light and dark mode** and your accent colour, and the Mac's
  light and dark mode.

## Screenshots

### Before and after

The 2018 WinForms app on the left, the 2026 rebuild on the right. The old screens
are shown without data because they need the old SQL Server database.

| 2018 | 2026 |
| --- | --- |
| ![2018 login](docs/screenshots/before/login.png) | ![2026 sign-in](docs/screenshots/sign-in.png) |
| ![2018 home menu](docs/screenshots/before/welcome.png) | ![2026 dashboard](docs/screenshots/dashboard.png) |
| ![2018 rooms](docs/screenshots/before/rooms.png) | ![2026 rooms](docs/screenshots/rooms-edit.png) |
| ![2018 students](docs/screenshots/before/students.png) | ![2026 students](docs/screenshots/students-add.png) |
| ![2018 mess](docs/screenshots/before/mess.png) | ![2026 mess](docs/screenshots/mess.png) |

The new screenshots are rendered from the sample data by CI (`--snapshots`), and
each CI run uploads a fresh set as the `screenshots` artifact.

### Mac

The same screens in the Mac app, rendered by the Mac app's own `--snapshots` switch.

| | |
| --- | --- |
| ![Mac sign-in](docs/screenshots/mac/sign-in.png) | ![Mac dashboard](docs/screenshots/mac/dashboard.png) |
| ![Mac rooms](docs/screenshots/mac/rooms-edit.png) | ![Mac students](docs/screenshots/mac/students-add.png) |
| ![Mac mess](docs/screenshots/mac/mess.png) | ![Mac students list](docs/screenshots/mac/students.png) |

## Run it from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

On Windows 10 or 11:

```powershell
git clone https://github.com/roshan-raj/Hostel-Management.git
cd Hostel-Management
dotnet run --project src/HostelManagement.Wpf -- --demo
```

On a Mac:

```sh
git clone https://github.com/roshan-raj/Hostel-Management.git
cd Hostel-Management
dotnet run --project src/HostelManagement.Mac -- --demo
```

`--demo` opens a throwaway copy filled with sample data. Sign in as **warden** with
password **demo-password**. Leave `--demo` off to use your real database, which is
created on first start at `%LOCALAPPDATA%\HostelManagement\hostel.db` on Windows and
`~/Library/Application Support/HostelManagement/hostel.db` on a Mac.

## Download

Each [release](https://github.com/roshan-raj/Hostel-Management/releases) has a
download for Windows and one for the Mac. Nothing else needs installing.

### Windows

Download `HostelManagement-win-x64.zip`, unzip it and run `HostelManagement.exe`.
The exe isn't code-signed, so Windows SmartScreen may warn the first time: choose
**More info**, then **Run anyway**.

### Mac

1. Download `HostelManagement-mac-arm64.dmg`. It runs on Apple silicon Macs (M1 or
   later); Intel Macs aren't supported. If you're not sure, open the Apple menu and
   choose **About This Mac**: it says "Chip: Apple M…" on Apple silicon.
2. Open it. A window shows **Hostel Management** next to an **Applications** folder:
   drag the app onto the folder, then eject the disk image.
3. Open it. The first time, macOS says it can't check the app for malicious software
   and won't open it. That's expected: the app is shared between friends, so it
   isn't signed with a paid Apple Developer account. To allow it, once:
   - **macOS 15 Sequoia or later:** click **Done**, open **System Settings →
     Privacy & Security**, scroll down to the message about Hostel Management and
     click **Open Anyway**, then confirm with your password.
   - **macOS 14 Sonoma or earlier:** Control-click (or right-click) the app in
     Applications, choose **Open**, then **Open** again.

   After that it opens normally. If you prefer the Terminal, this does the same:

   ```sh
   xattr -dr com.apple.quarantine "/Applications/Hostel Management.app"
   ```

To try the Mac app with sample data:

```sh
open "/Applications/Hostel Management.app" --args --demo
```

## Project layout

| Folder | What's in it |
| --- | --- |
| `src/HostelManagement.Core` | Database, business rules and password hashing. No UI. |
| `src/HostelManagement.Presentation` | Screen logic (view models) shared by both apps. No UI framework. |
| `src/HostelManagement.Wpf` | The Windows app: WPF screens and styles. |
| `src/HostelManagement.Mac` | The Mac app: Avalonia screens and styles. |
| `tests/HostelManagement.Core.Tests` | Tests for every business rule. |
| `tests/HostelManagement.Presentation.Tests` | Tests for the shared screen logic. |
| `scripts/package-mac.sh` | Builds `Hostel Management.app` and its `.dmg` (used by CI). |
| `legacy/` | The original 2018 WinForms app, for reference. |
| `docs/` | Architecture, development notes, code review and the Mac plan. |

## Docs

- [Architecture](docs/architecture.md): how the pieces fit together.
- [Development](docs/development.md): build, test, command-line options, database migrations.
- [Code review](docs/code-review.md): bugs found in the 2018 version and how each is fixed.
- [Mac app](docs/mac-app-plan.md): how the Mac version was built, and what's left.

## Tech

.NET 10 · WPF with the Fluent theme (Windows) · Avalonia 12 (Mac) ·
CommunityToolkit.Mvvm · EF Core 10 on SQLite · xUnit v3 · GitHub Actions

## License

See [LICENSE](LICENSE).
