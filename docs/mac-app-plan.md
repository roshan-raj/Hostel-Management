# The Mac app

The Windows app is WPF, and WPF only runs on Windows. The Mac app is a second front
end, built with [Avalonia](https://avaloniaui.net/), that shares everything except
the screens. This page explains how it was done, how it's packaged, and what's left.

## Why Avalonia

Three options were weighed before starting:

| Option | Shares the C# code? | Fit for this app |
| --- | --- | --- |
| **Avalonia** (chosen) | Core and view models | XAML very like WPF; good desktop controls (data grids, keyboard editing); follows Mac dark mode. Draws its own controls rather than using AppKit ones. |
| .NET MAUI with Mac Catalyst | Core only | Feels like an iPad app on a Mac; weaker desktop controls; every screen rewritten in a different XAML. |
| Native SwiftUI | Nothing | Most Mac-like, but every rule written twice in Swift and kept in step forever. |

Avalonia also runs on Windows and Linux, so one day the WPF app could be dropped and
a single UI kept for both.

## What's shared

```
HostelManagement.Core          data, rules, password hashing        (both apps)
HostelManagement.Presentation  view models, start-up wiring          (both apps)
HostelManagement.Wpf           WPF screens, Windows dialogs          (Windows)
HostelManagement.Mac           Avalonia screens, Mac dialogs         (Mac)
```

The view models moved out of the WPF project into `HostelManagement.Presentation`,
which references no UI framework. The few places that need a window sit behind
small seams that each app fills in:

- **`IDialogService.ConfirmAsync`:** the "Delete room 101?" question. It's async
  because Avalonia, unlike WPF, has no blocking message box.
- **`PageViewModel.Icon`:** a `PageIcon` value. Windows draws it as a Segoe Fluent
  Icons glyph; the Mac draws a vector line icon (`Themes/Icons.axaml`).
- **`AppServices.BuildAsync`:** opens the database and registers the shared
  services; each app adds its own dialog and window helpers.

So a rule or a screen behaviour fixed once is fixed on both platforms. The view
models have their own tests in `tests/HostelManagement.Presentation.Tests`.

## The Mac project

`src/HostelManagement.Mac` mirrors the WPF project:

| Path | What it is |
| --- | --- |
| `Views/` | Sign-in, main window, dashboard, rooms, students, mess, confirm and message windows. Layout and spacing are copied from the WPF views so the two apps look like siblings. |
| `Themes/Colors.axaml` | Card, sidebar, text and banner colours for light and dark mode, plus the accent colour. |
| `Themes/Styles.axaml` | Cards, headings, banners, list grids and the menu, on top of Avalonia's Fluent theme. |
| `Themes/Icons.axaml` | Line icons as vector paths (no icon font needed on the Mac). |
| `Services/` | Dialogs, switching between sign-in and main window, and the screenshot runner. |
| `Converters.cs` | Rupees, percentages, room types, month names and page icons for XAML. |

The data lives in `~/Library/Application Support/HostelManagement/hostel.db`
(`HostelDatabase.DefaultPath` uses `LocalApplicationData`, which .NET maps there on
macOS), and the command-line switches (`--demo`, `--database`, `--snapshots`) are the
same as on Windows.

### Screenshots without a Mac

`--snapshots <folder>` runs the app on Avalonia's headless platform with real Skia
drawing, so it renders every screen to PNG without opening a window. That works on
Linux and on CI runners, which is how the screens were checked before anyone opened
the app on a Mac. The Inter font is bundled, so text looks the same everywhere.

## Packaging

`scripts/package-mac.sh <version>` runs on a Mac (CI uses a macOS runner):

1. Publishes a self-contained build, so nothing else needs installing.
2. Wraps it as `Hostel Management.app` with an `Info.plist` and an `.icns` icon made
   from `Assets/app.png`.
3. Signs it **ad-hoc** (`codesign --sign -`). Apple silicon refuses to run code with
   no signature at all; ad-hoc is free and needs no account.
4. Puts it in a `.dmg` disk image with a shortcut to Applications, so installing is
   one drag. CI then opens the image and starts the app from it, as a check.

It builds for Apple silicon (`osx-arm64`) only; Intel Macs aren't supported. The
release workflow attaches the `.dmg` next to the Windows zip.

### No Apple Developer account

The app is for friends, so it isn't signed with a Developer ID or notarized, which
would need the paid Apple Developer membership. The cost of skipping it is one extra
step on the first launch: macOS says it can't check the app, and you allow it once in
**System Settings → Privacy & Security → Open Anyway** (macOS 15 and later), or by
Control-click → **Open** (macOS 14 and earlier). The README walks through it. If the
app is ever shared more widely, signing and notarizing can be added to the script
without changing the app.

## What's left

- **Try it on a real Mac.** CI builds the bundle and starts it headless, but only a
  person can check that windows, keyboard, scrolling and the menu bar feel right.
- **Mac touches:** a proper app menu (About, Quit, Edit with copy and paste), ⌘
  shortcuts such as ⌘N for "Add", and a background picture for the `.dmg` window.
