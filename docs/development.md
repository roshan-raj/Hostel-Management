# Development

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Windows 10 or 11 to run the WPF app, or a Mac to run the Mac app. Everything
  builds on any of Windows, macOS and Linux, and the tests run anywhere.
- Any editor: Visual Studio 2026, JetBrains Rider or VS Code with C# Dev Kit.

## Common commands

```powershell
dotnet build                                        # build everything
dotnet test                                         # run all the tests
dotnet run --project src/HostelManagement.Wpf       # run the Windows app
dotnet run --project src/HostelManagement.Wpf -- --demo   # Windows app with sample data
dotnet run --project src/HostelManagement.Mac -- --demo   # Mac app with sample data
```

The options below work the same in both apps.

### Command-line options

| Option | What it does |
| --- | --- |
| `--demo` | Uses a throwaway database in your temp folder, filled with sample rooms, students and mess purchases. Sign in as `warden` / `demo-password`. |
| `--database <path>` | Uses a different database file. |
| `--snapshots <folder>` | Renders every screen with demo data to PNG files and exits. CI uses this for screenshots. The Mac app does this headless, so it also works on Linux. |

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
  view models.
- Screen behaviour (what a button does, when the editor opens) belongs in the view
  models in `HostelManagement.Presentation`, so both apps get it. The two apps' views
  only lay things out.
- A change to a screen usually means changing both `Wpf/Views/X.xaml` and
  `Mac/Views/X.axaml`, keeping their layout alike.

## CI

`.github/workflows/ci.yml` runs on every push and pull request:

- **Linux:** builds the shared libraries and runs their tests.
- **Windows:** builds everything, runs the tests, publishes a win-x64 build and
  takes screenshots. Both are attached to the workflow run as artifacts.
- **macOS:** builds the Mac app, packages `Hostel Management.app` for Apple silicon
  in a `.dmg` with `scripts/package-mac.sh`, starts the app from the `.dmg` to take
  its screenshots, and attaches the `.dmg` and the screenshots as artifacts.

## Releases

`.github/workflows/release.yml` publishes a release. Start it either way:

- **From the browser or a phone:** open the repo's **Actions** tab, pick **Release**,
  press **Run workflow**, keep the branch on `master`, type the version (for example
  `v2.0.0`) and press **Run workflow** again. The workflow creates the tag itself.
- **From a terminal:** push a version tag.

  ```powershell
  git tag v2.0.0
  git push origin v2.0.0
  ```

A version with a suffix, such as `v2.1.0-beta.1`, is published as a pre-release. The
run stops early if the version is malformed, if a manual run isn't on `master`, or if
that version already has a release.

It runs the tests, then builds in parallel:

- a self-contained single-file `HostelManagement.exe` for win-x64, zipped with the
  README and licence;
- `Hostel Management.app` for Apple silicon Macs, in a `.dmg`. Intel Macs aren't supported.

A last job attaches both files to a GitHub Release named after the tag. Nothing
is signed with a paid certificate: see the README for the one-time step on each
platform.
