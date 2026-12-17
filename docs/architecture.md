# Architecture

```
HostelManagement.slnx
├── src/
│   ├── HostelManagement.Core/        net10.0, no UI, shared by both apps
│   │   ├── Domain/                   entities: Room, Student, MessExpense, AppUser
│   │   ├── Data/                     EF Core DbContext, SQLite, migrations, demo data
│   │   ├── Security/                 PBKDF2 password hashing
│   │   └── Services/                 business rules (one service per screen)
│   ├── HostelManagement.Presentation/  net10.0, no UI framework, shared by both apps
│   │   ├── ViewModels/               MVVM view models (CommunityToolkit.Mvvm)
│   │   └── Services/                 command-line options, start-up wiring, dialog interface
│   ├── HostelManagement.Wpf/         net10.0-windows, the Windows app
│   │   ├── Views/                    XAML windows and pages
│   │   ├── Services/                 navigation, dialogs, screenshots
│   │   ├── Converters/               small XAML value converters
│   │   └── Themes/Styles.xaml        shared styles on top of WPF's Fluent theme
│   └── HostelManagement.Mac/         net10.0, the Mac app (Avalonia)
│       ├── Views/                    Avalonia windows and pages, mirroring the WPF ones
│       ├── Services/                 navigation, dialogs, headless screenshots
│       ├── Converters.cs             small XAML value converters
│       └── Themes/                   colours, styles and vector icons on Avalonia's Fluent theme
├── tests/
│   ├── HostelManagement.Core.Tests/          xUnit v3 tests for the core, on real SQLite
│   └── HostelManagement.Presentation.Tests/  tests for the shared view models
├── scripts/package-mac.sh            builds "Hostel Management.app" and its .dmg
└── legacy/                           the original 2018 WinForms app, unchanged
```

## How a screen works

1. A view (for example `Wpf/Views/RoomsView.xaml` or `Mac/Views/RoomsView.axaml`)
   binds to its view model (`Presentation/ViewModels/RoomsViewModel.cs`). Both apps
   use the same view model.
2. The view model calls a core service (`RoomService`) and shows the result, or
   the `HostelRuleException` message when a rule says no (for example "There is
   already a room 101.").
3. The service opens a short-lived `HostelDbContext` from `IDbContextFactory`,
   checks the rules, saves, and disposes the context.

The view models never talk to the database directly or reference a UI framework,
and the services never reference the view models. That split is what lets the Mac
app reuse everything but the screens (see [mac-app-plan.md](mac-app-plan.md)).

## Startup

Each app's `App` class reads the command-line options and calls the shared
`AppServices.BuildAsync`, which applies any pending database migrations and builds
the dependency-injection container. The app adds its own dialog and window helpers,
then shows the sign-in window. If no account exists yet, the sign-in window asks you
to create one.

## Database

- SQLite, one file. By default `%LOCALAPPDATA%\HostelManagement\hostel.db` on
  Windows and `~/Library/Application Support/HostelManagement/hostel.db` on a Mac.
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

The Mac app uses Avalonia's Fluent theme and follows the Mac's light or dark mode.
Its colours, cards and icons are defined in `Mac/Themes/`, matching the Windows
app's layout. Icons are vector paths, since the Segoe icon font isn't on a Mac, and
the Inter font is bundled so text looks the same everywhere.
