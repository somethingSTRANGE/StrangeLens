# Changelog

All notable changes to Strange Lens are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.5.0] - 2026-11-30

### Changes

- **Much smaller download:** the release zip is about 17 MB instead of 145 MB. Strange Lens now uses the .NET 10 Desktop Runtime and Windows App Runtime installed on your PC instead of carrying its own copies, and no longer includes unused Windows App SDK components.
- **New requirements:** the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) and the [Windows App Runtime](https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads) 2.2 or newer. If either is missing, a prompt offers to open its download page. See Requirements in the README.
- **Three files to keep together:** `StrangeLens.exe`, `StrangeLens.Settings.exe`, and the new `StrangeLens.Settings.pri`.
- **Settings and About open faster the first time** (about 1.3 s instead of 2.6 s) and unpack 38 MB to the temp folder instead of 241 MB.

### Fixes

- **Old temporary files are cleaned up.** Each earlier version left about 241 MB in `%TEMP%\.net\StrangeLens.Settings` that was never removed. Settings now deletes files left by other versions when it opens.
- **No more empty `Logs` folder** next to `StrangeLens.exe`.
- **Settings and About open without a security prompt.** Opening them from a freshly downloaded copy showed an "Open File - Security Warning" (Unknown Publisher) every time. Windows still asks once when you first run `StrangeLens.exe` itself.

## [1.4.0] - 2026-11-29

### What's new

- **Bigger lens:** width and height now go up to 800 px (was 400).
- **New default size:** 200×200 (was 150×160). Sizes are now in steps of 50 px, so the Width and Height lists are much shorter.

### Fixes

- **Settings and About now show their own icon in the title bar** instead of the generic Windows app icon, including when Strange Lens starts with Windows. The icon has also been redrawn so it stays sharp at small sizes.

### Notes

- If your saved lens size isn't a multiple of 50 it rounds down on first launch (e.g. 380 → 350). Reselect a size in Settings if needed.
- Internal cleanup: removed unused legacy settings files; code style pass.

## [1.3.0] - 2026-08-06

### What's new

- **Distraction Free mode:** press Ctrl+Alt+Shift+D while the lens has focus to hide the grid, crosshair and Info panel and switch to smooth bicubic scaling. Press it again to return to the normal view. What it hides, and the scaling it uses, can be changed in the `DistractionFree` block of `settings.json`.

### Notes

- Internal cleanup: removed unused theme configuration from the settings file.

## [1.2.0] - 2026-07-11

### What's new

- **New Settings and About windows**, rebuilt with WinUI 3. They follow the Windows light or dark theme and accent color, and render cleanly when moved between displays with different scaling.
- **Settings changes apply immediately** to a running lens.
- **Settings and About close with Strange Lens** when it exits.
- **Clear message if `StrangeLens.Settings.exe` is missing**, instead of failing silently.
- **Release zip now includes the licenses and README.**

### Changes

- **Lens width and height are now set in Settings only.** The `[` `]` and `;` `'` shortcuts were removed; magnification stays adjustable from the lens.
- **The release now has two executables,** `StrangeLens.exe` and `StrangeLens.Settings.exe`. Keep both in the same folder.

## [1.1.1] - 2026-07-07

### Fixes

- **High-DPI displays:** the lens is positioned correctly, precision mode works, and the Lens and Info panels are scaled correctly.
- **Settings and About layout and text** render correctly on displays with mixed scaling.

### Notes

- README rewritten with features, installation, usage, shortcuts, troubleshooting and privacy.

## [1.1.0] - 2026-07-05

### What's new

- **Start with Windows:** a new tray menu option to launch Strange Lens at login.

## [1.0.0] - 2026-07-05

First release.

- Pixel-precise screen magnifier with adjustable size and zoom, and a crosshair that always falls between pixels.
- Color picker showing Hex, RGB, HSL, 12-bit and web-safe values, each with a copy shortcut.
- Measurement mode with an anchor point.
- Precision mouse mode for slower, finer cursor movement.
- Global keyboard shortcuts and system tray integration.

[Unreleased]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.5.0...HEAD
[1.5.0]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.4.0...v1.5.0
[1.4.0]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.2.0...v1.3.0
[1.2.0]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/somethingSTRANGE/StrangeLens/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/somethingSTRANGE/StrangeLens/releases/tag/v1.0.0
