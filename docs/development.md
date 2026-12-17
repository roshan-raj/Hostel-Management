# Development

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Windows 10 or 11 to run the WPF app. The core library and its tests also build
  and run on macOS and Linux.
- Any editor: Visual Studio 2026, JetBrains Rider or VS Code with C# Dev Kit.

## Common commands

```powershell
dotnet build                                        # build everything
dotnet test                                         # run the core tests
dotnet run --project src/HostelManagement.Wpf       # run the app
dotnet run --project src/HostelManagement.Wpf -- --demo   # run with sample data
```

### Command-line options

| Option | What it does |
| --- | --- |
| `--demo` | Uses a throwaway database in your temp folder, filled with sample rooms, students and mess purchases. Sign in as `warden` / `demo-password`. |
| `--database <path>` | Uses a different database file. |
| `--snapshots <folder>` | Renders every screen with demo data to PNG files and exits. CI uses this for screenshots. |

## Changing the database schema

The EF Core tool is pinned in `dotnet-tools.json`.

```powershell
dotnet tool restore
# edit the entities in src/HostelManagement.Core/Domain, then:
dotnet ef migrations add <Name> --project src/HostelManagement.Core --output-dir Data/Migrations
```

The app applies new migrations on its next start.

## Code rules

- Warnings are errors (`Directory.Build.props`), with the .NET analysers on.
- Package versions live in `Directory.Packages.props`.
- Business rules belong in `HostelManagement.Core/Services` with a test, not in
  view models, so the Mac app gets them for free.

## CI

`.github/workflows/ci.yml` runs on every push and pull request:

- **Linux:** builds the core and runs the tests.
- **Windows:** builds everything, runs the tests, publishes a win-x64 build and
  takes screenshots. Both are attached to the workflow run as artifacts.

## Releases

`.github/workflows/release.yml` runs when a version tag is pushed:

```powershell
git tag v2.0.0
git push origin v2.0.0
```

It runs the tests, publishes a self-contained single-file `HostelManagement.exe`
for win-x64, zips it with the README and licence, and attaches the zip to a GitHub
Release named after the tag. The exe is unsigned for now.
