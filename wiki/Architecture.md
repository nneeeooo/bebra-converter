# Architecture

BEBRA converter is a compact, single-assembly WinForms desktop application whose source code was recovered from the originally shipped `bebra-app.exe` and modernized into an SDK-style `.NET Framework 4.8` (`x64`) solution with automated xUnit tests.

## Repository Layout

```text
bebra-converter/
├── bebra-app.slnx                     # Solution (app + xUnit tests)
├── bebra-app.csproj                   # Main WinExe project (net48, x64, LangVersion 14.0)
├── App.config                         # .NET 4.8 runtime + PerMonitorV2 DPI config
├── app.manifest                       # Windows 10/11 compatibility + PerMonitorV2 DPI manifest
├── app.ico                            # Application and installer icon
├── installer.nsi                      # NSIS LZMA installer script
├── CHANGELOG.md                       # Keep a Changelog release notes
├── AGENTS.md                          # Agent/contributor conventions
├── TODO.md                            # Resolved review findings ledger
├── Properties/
│   └── AssemblyInfo.cs                # Assembly metadata + InternalsVisibleTo("bebra-app.Tests")
├── bebra_app/
│   ├── Program.cs                     # [STAThread] entry point
│   ├── Form1.cs / Form1.resx          # Main UI, queue state, prepress & batch pipeline
│   ├── About.cs / About.resx          # Borderless click-to-close About dialog
│   ├── ImageEntry.cs                  # Per-file settings model
│   └── Utils.cs                       # Unit conversion, DPI resolution, cut-mark drawing
├── bebra_app.Properties/
│   ├── Resources.cs / Resources.resx  # Embedded button icons and resource strings
│   └── Settings.cs                    # Default WinForms application settings wrapper
├── tests/bebra-app.Tests/
│   ├── bebra-app.Tests.csproj         # xUnit test project (net48, x64)
│   ├── UtilsTests.cs                  # Unit conversion, DPI, thickness, KToRgb tests
│   ├── OutputPathTests.cs             # BuildOutputPath naming tests
│   └── ConversionTests.cs             # End-to-end Magick.NET conversion & rename tests
├── docs/
│   └── screenshot.png                 # README screenshot
├── wiki/                              # Project wiki documentation
└── .github/
    ├── dependabot.yml                 # Weekly GitHub Actions dependency updates
    └── workflows/release.yml          # Tag/manual build, test, NSIS, zip, and GitHub Release
```

## Component Overview

```mermaid
flowchart TD
    Program["Program.Main (STAThread)"] --> Form1["Form1 (WinForms UI + Batch Orchestrator)"]
    Form1 --> Entries["List&lt;ImageEntry&gt; (Per-file Queue State)"]
    Form1 --> About["About Dialog"]
    Form1 --> RunEntries["RunEntriesAsync (UI Thread Coordinator)"]
    RunEntries --> Rename["handleRenameOnly (Task.Run)"]
    RunEntries --> Dispatch["Format Dispatch (Task.Run)"]
    Dispatch --> Tiff["handleTiffAsync"]
    Dispatch --> Pdf["handlePdfAsync (Ghostscript)"]
    Dispatch --> Raster["handleRasterAsync"]
    Tiff --> Prepress["ApplyPrepress + saveImageAsync"]
    Pdf --> Prepress
    Raster --> Prepress
    Prepress --> Utils["Utils (DPI, px/mm, Cut Marks)"]
    Prepress --> Naming["BuildOutputPath"]
    Rename --> Naming
```

## Core Types

### `ImageEntry` (`bebra_app/ImageEntry.cs`)
Mutable per-file state stored in `Form1.Entries` and synchronized 1:1 by index with `listBoxEntries.Items`:

| Property | Type | Default on Drop | Purpose |
| --- | --- | --- | --- |
| `Path` | `string` | Dropped file path | Full source file path |
| `Color` | `ColorSpace` | `MagickImageInfo.ColorSpace` | Captured source color space |
| `Density` | `Density` | `MagickImageInfo.Density` | Target DPI (editable via DPI combobox) |
| `Count` | `int` | `1` | Print copy count (`_Nsht` suffix when `> 1`) |
| `AddCorners` | `bool` | `false` | Draw 4 mm L-shaped corner cut marks |
| `AddBorder` | `bool` | `false` | Draw full perimeter border cut mark |
| `GrayLevel` | `float` | `0.8f` | Cut-mark gray/black intensity (`0.1`–`1.0`) |
| `Transparency` | `bool` | `false` | Preserve alpha channel (TIFF, PDF, PNG, WebP) |

### `Form1` (`bebra_app/Form1.cs`)
Owns both UI event handling and the static/internal prepress pipeline:
- **Queue management:** `Form1_DragEnter`, `Form1_DragDrop`, `listBoxEntries_SelectedIndexChanged`, `listBoxEntries_KeyDown`, `listBoxEntries_MouseDown`, `buttonClear_Click`.
- **UI-to-model synchronization:** Uses a re-entrancy guard field (`bullshitLock`) so programmatically hydrating controls on selection change does not overwrite `ImageEntry` values.
- **Pipeline methods (marked `internal static` for testability via `InternalsVisibleTo`):**
  - `BuildOutputPath(...)`
  - `ApplyPrepress(...)`
  - `handleTiffAsync(...)`
  - `handleRasterAsync(...)`
  - `handleRenameOnly(...)`
- **Batch runner:** `RunEntriesAsync(IList<ImageEntry> items, bool showProgress)` drives both `Run` (selected items, no status counter) and `Bulk Run` (all items, `[i/N] filename` status counter).

### `Utils` (`bebra_app/Utils.cs`)
Pure static helper class for prepress math and Magick.NET drawing:
- `pxToMm(uint px, double dpi)` and `mmToPx(double mm, double dpi)`
- `ResolveDpi(Density density, Density fallback = null)`
- `getPxThicknessByDpi(double dpi)`
- `KToRgb(float K)`
- `AddGrayCorners(...)` and `AddGrayBorder(...)`

### `About` (`bebra_app/About.cs`)
Borderless, topmost modal dialog (`460×400`) displaying the banner image, version, tagline, clickable author URL (`https://andriilytvyn.pp.ua`), copyright (`© 2026 Andrii Lytvyn`), and third-party library credits. Clicking anywhere on the dialog closes it.

## Threading & Memory Model

- **UI thread discipline:** `RunEntriesAsync` snapshots `checkBoxRenameOnly.Checked` and `checkBoxCreateFolder.Checked` on the UI thread, disables controls, sets window title to `"Working..."`, and awaits `Task.Run(...)` without `.ConfigureAwait(false)` on the UI side so control updates (`toolStripStatusLabel1`, `enableControl()`, `listBoxEntries.Focus()`, `Text`) always resume on the WinForms synchronization context.
- **Background work:** File probing (`MagickImageInfo`), image decoding, `ApplyPrepress`, and async writes (`image.WriteAsync(...).ConfigureAwait(false)`) run on threadpool threads.
- **Resource disposal:** `MagickImageCollection` and `MagickImage` instances are wrapped in `using` blocks so unmanaged ImageMagick handles are released immediately (including when a multi-layer TIFF aborts early).
- **Memory limit:** On `Form1_Load`, `ResourceLimits.LimitMemory(new Percentage(95))` configures ImageMagick to use up to 95% of available RAM before spilling pixel cache to disk.

## High-DPI & WinForms Designer Constraints

- **High-DPI:** Configured for `PerMonitorV2` in both `app.manifest` and `App.config` (`EnableWindowsFormsHighDpiAutoResizing = true`).
- **Empty `<RootNamespace />`:** Intentionally empty in `bebra-app.csproj` so `.resx` files embed as `bebra_app.Form1.resources`, `bebra_app.About.resources`, and `bebra_app.Properties.Resources.resources`.
- **Preserialized resources:** `<GenerateResourceUsePreserializedResources>true</GenerateResourceUsePreserializedResources>` paired with `System.Resources.Extensions` allows building `.NET Framework 4.8` WinForms resources on modern .NET SDKs (`dotnet build`).
- **Designer compatibility:** `Form1.cs`, `About.cs`, and `Resources.cs` intentionally use classic block `namespace ... { ... }` syntax (not file-scoped namespaces), `Resources.cs` uses explicit `get { return ...; }` accessors, and forms initialize `private IContainer components = null;`.
