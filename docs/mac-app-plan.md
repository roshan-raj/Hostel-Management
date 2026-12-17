# Plan: a Mac version of Hostel Management

The Windows app is WPF, and WPF only runs on Windows. This page is the plan for
adding a Mac app later without writing the hostel logic twice.

## What can already be shared

Everything that isn't a screen lives in **`src/HostelManagement.Core`**, a plain
.NET 10 class library with no Windows dependency:

| Part | What it does |
| --- | --- |
| `Domain/` | Room, Student, MessExpense and AppUser entities |
| `Data/` | EF Core + SQLite database, migrations, demo data |
| `Services/` | Every business rule (free beds, unique USN, room moves, mess totals, sign-in) |
| `Security/` | PBKDF2 password hashing |

The 44 tests in `tests/HostelManagement.Core.Tests` already run on Linux in CI, so
the same library is known to work off Windows. The database is a single SQLite
file, which reads the same on Windows and macOS.

What's Windows-only is `src/HostelManagement.Wpf`: the XAML views, styles and the
small `WindowNavigator` / `DialogService` / `SnapshotRunner` helpers. The view
models in that project use CommunityToolkit.Mvvm and don't touch WPF types much,
so most of them can move too (see step 2 below).

## The three options

### 1. Avalonia UI (recommended)

[Avalonia](https://avaloniaui.net/) is a cross-platform UI framework with XAML
that looks and works very like WPF. It runs on Windows, macOS and Linux.

- **Reuse:** all of `HostelManagement.Core`, and nearly all view models as they are.
- **Work:** rewrite the five screens in Avalonia XAML. Bindings, styles and data
  templates translate closely; the WPF Fluent brushes map to Avalonia's Fluent theme.
- **Feels like a Mac app?** Good, not perfect. It draws its own controls rather
  than using AppKit ones, but supports the macOS menu bar, dark mode and
  full-screen.
- **Bonus:** the same Avalonia app also runs on Windows, so later you could drop
  WPF and keep one UI project for both.

### 2. .NET MAUI with Mac Catalyst

MAUI is Microsoft's cross-platform UI. On the Mac it runs as an iPad-style app
through Mac Catalyst.

- **Reuse:** all of `HostelManagement.Core`.
- **Work:** rewrite every screen in MAUI XAML, which differs more from WPF than
  Avalonia does (different controls and layout).
- **Downsides:** Mac Catalyst apps feel like iPad apps on a Mac, desktop
  features (data grids, keyboard-heavy editing, multiple windows) are weaker, and
  MAUI's focus is phones. For a data-entry desktop app like this it's the weakest fit.

### 3. Native SwiftUI

A separate Mac app written in Swift.

- **Reuse:** none of the C# code. The rules in `Services/` would have to be
  rewritten in Swift (or the core turned into a local web API that the Swift app
  calls, which adds a server to run and secure).
- **Upside:** the most Mac-like result.
- **Downside:** two codebases to keep in step forever, and every bug fix twice.

## Recommendation

Go with **Avalonia**. It keeps the C# core and tests shared, needs only the screens
rewritten, and leaves the door open to one UI for both platforms.

## Steps when we start

1. **Add `src/HostelManagement.Mac`** as an Avalonia app targeting `net10.0`,
   referencing `HostelManagement.Core`. Add it to `HostelManagement.slnx`.
2. **Move the view models into a shared project**, for example
   `src/HostelManagement.Presentation` (net10.0, CommunityToolkit.Mvvm only), and
   put small interfaces in front of the platform bits they use today:
   `IDialogService` (already an interface), navigation and the dispatcher. WPF and
   Avalonia each provide their own implementation.
3. **Port the screens** one at a time: sign-in, dashboard, rooms, students, mess.
   Copy the layout and spacing from the WPF views so the two apps look like siblings.
4. **Database location:** `HostelDatabase.DefaultPath` already uses
   `Environment.SpecialFolder.LocalApplicationData`, which on macOS resolves to
   `~/Library/Application Support`, so no change is needed.
5. **CI:** add a `macos-latest` job that builds the Mac app and publishes
   `osx-arm64` and `osx-x64` builds.
6. **Packaging:** wrap the build as a `.app` bundle in a `.dmg`. To open without
   Gatekeeper warnings it has to be signed and notarized, which needs an Apple
   Developer account (a paid yearly membership). Without one, the app still runs
   after right-click → Open. That choice is yours when we get there.

## What you'll need

- A Mac (Apple silicon or Intel) to test on. Building can happen in CI.
- The .NET 10 SDK on that Mac.
- Optionally the Apple Developer membership for signing (step 6).
