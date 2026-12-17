# Architecture

```
HostelManagement.slnx
├── src/
│   ├── HostelManagement.Core/        net10.0, no UI, shared with a future Mac app
│   │   ├── Domain/                   entities: Room, Student, MessExpense, AppUser
│   │   ├── Data/                     EF Core DbContext, SQLite, migrations, demo data
│   │   ├── Security/                 PBKDF2 password hashing
│   │   └── Services/                 business rules (one service per screen)
│   └── HostelManagement.Wpf/         net10.0-windows, the Windows app
│       ├── Views/                    XAML windows and pages
│       ├── ViewModels/               MVVM view models (CommunityToolkit.Mvvm)
│       ├── Services/                 navigation, dialogs, command-line options, screenshots
│       ├── Converters/               small XAML value converters
│       └── Themes/Styles.xaml        shared styles on top of WPF's Fluent theme
├── tests/HostelManagement.Core.Tests/  xUnit v3 tests for the core, on real SQLite
└── legacy/                           the original 2018 WinForms app, unchanged
```

## How a screen works

1. A view (for example `Views/RoomsView.xaml`) binds to its view model
   (`ViewModels/RoomsViewModel.cs`).
2. The view model calls a core service (`RoomService`) and shows the result, or
   the `HostelRuleException` message when a rule says no (for example "There is
   already a room 101.").
3. The service opens a short-lived `HostelDbContext` from `IDbContextFactory`,
   checks the rules, saves, and disposes the context.

The view models never talk to the database directly, and the services never
reference WPF. That split is what lets a Mac app reuse the core (see
[mac-app-plan.md](mac-app-plan.md)).

## Startup

`App.xaml.cs` reads the command-line options, builds the dependency-injection
container, applies any pending database migrations and shows the sign-in window.
If no account exists yet, the sign-in window asks you to create one.

## Database

- SQLite, one file. By default `%LOCALAPPDATA%\HostelManagement\hostel.db`.
- Schema changes go through EF Core migrations in `Core/Data/Migrations`, applied
  automatically at startup.
- Money is stored as whole paise (an integer) so sums are exact; in code it's `decimal`.
- Room numbers, USNs and usernames are unique and case-insensitive.
- A room with students can't be deleted (foreign key `Restrict`).

## Look and feel

The app uses WPF's built-in Fluent theme (`ThemeMode="System"`), so it follows
Windows light or dark mode and the accent colour. `Themes/Styles.xaml` adds cards,
headings, banners and icon badges using the theme's own brushes, and icons come
from the Segoe Fluent Icons font that ships with Windows 11 (Segoe MDL2 Assets on
Windows 10).
