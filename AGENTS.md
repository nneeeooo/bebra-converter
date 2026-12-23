# AGENTS.md

## Overview
**BEBRA converter** — .NET Framework 4.8 (`net48`, `x64`, `PerMonitorV2` DPI-aware) WinForms print-prepress image converter (TIFF, PDF, JPG, PNG, WebP, BMP) using `Magick.NET-Q16-HDRI-OpenMP-x64` (`15.1.1`) and `NaturalSort.Extension` (`4.4.1`). Source was recovered from the shipped `bebra-app.exe`.

Full project documentation lives in `wiki/` (`wiki/Home.md`).

## Repository Layout
- `bebra-app.slnx` — solution file (app + xUnit tests).
- `bebra-app.csproj` — SDK-style `WinExe` (`net48`, `x64`, `LangVersion 14.0`, `AllowUnsafeBlocks`). `<RootNamespace />` is intentionally empty so `.resx` files embed as `bebra_app.*.resources`; excludes `tests\**` and `og\**`.
- `App.config` / `app.manifest` — `.NET Framework 4.8` startup config and `PerMonitorV2` high-DPI declarations.
- `bebra_app/` — `Program.cs`, `Form1.cs` / `Form1.resx`, `About.cs` / `About.resx`, `ImageEntry.cs`, `Utils.cs`.
- `bebra_app.Properties/` — `Resources.cs` / `Resources.resx`, `Settings.cs`.
- `Properties/AssemblyInfo.cs` — assembly metadata (`GenerateAssemblyInfo` is `False`) and `[assembly: InternalsVisibleTo("bebra-app.Tests")]`.
- `tests/bebra-app.Tests/` — xUnit test project (`net48`, `x64`): `UtilsTests.cs`, `OutputPathTests.cs`, `ConversionTests.cs`.
- `installer.nsi` — NSIS LZMA installer script (`x64`, admin install to `$PROGRAMFILES64\BEBRA converter`).
- `.github/workflows/release.yml` — tag (`v*`) / `workflow_dispatch` CI: test, NSIS setup exe, portable zip, changelog extraction, GitHub Release.
- `wiki/` — GitHub Wiki-ready Markdown documentation (`Home.md`, `_Sidebar.md`, `Architecture.md`, `Prepress-Pipeline.md`, `Output-Naming-Rules.md`, `User-Guide.md`, `Development-and-Testing.md`, `Release-and-Packaging.md`).
- `og/` — gitignored original shipped binaries (`bebra-app.exe`, `Magick.*.dll`, `NaturalSort.Extension.dll`, `gs10040w64.exe`).

## Build, Test & Runtime
- Build:
  - `dotnet build bebra-app.slnx -c Debug`
  - `dotnet build bebra-app.slnx -c Release`
  - Uses `Microsoft.NETFramework.ReferenceAssemblies.net48`, `System.Resources.Extensions` (`GenerateResourceUsePreserializedResources=true`), `Magick.NET-Q16-HDRI-OpenMP-x64` (`15.1.1`), and `NaturalSort.Extension` (`4.4.1`).
- Test:
  - `dotnet test bebra-app.slnx -c Release` (currently `23` xUnit tests).
- Installer (local):
  - `makensis /DVERSION=0.1.1 /DBUILD_DIR=bin\Release\net48 installer.nsi`
- Runtime:
  - `Magick.Native-Q16-HDRI-OpenMP-x64.dll` is provided automatically by the NuGet package.
  - PDF/AI rasterization (`handlePdfAsync`) requires Ghostscript (`og/gs10040w64.exe`) installed on the host machine and is not covered by automated unit tests.

## Architecture & Pipeline Invariants
- **Threading:** Never add `.ConfigureAwait(false)` on UI-side awaits in `Form1`. Run Magick.NET / file I/O inside `Task.Run(...)` using plain data from `ImageEntry` and update WinForms controls only on the UI thread. Always restore UI controls and `Text = formTitle` in a `finally` block.
- **Per-file settings:** `Form1.Entries` is indexed 1:1 with `listBoxEntries.Items`. Always read `Count`, `Density`, `AddCorners`, `AddBorder`, `GrayLevel`, and `Transparency` from the `ImageEntry` parameter — never from live UI controls during batch execution.
- **UI re-entrancy guard:** Set `bullshitLock = true` while hydrating controls in `listBoxEntries_SelectedIndexChanged` and guard all per-file control handlers with `bullshitLock` (and `!radioButtonX.Checked` on radio buttons) so selection changes never overwrite entry state.
- **Native disposal:** Always wrap `MagickImage` and `MagickImageCollection` in `using` blocks so native ImageMagick handles release immediately (especially on multi-layer TIFF early return).
- **DPI safety:** Always resolve DPI through `Utils.ResolveDpi(...)` (which converts units to PPI and defaults `<= 0` to `72.0`) before calling `Utils.pxToMm` or `Utils.mmToPx` to avoid `Infinity` filenames and `0`-px cut marks.
- **Output naming (`BuildOutputPath`):**
  - `Create Folder` writes to `<sourceDir>\druk\`.
  - Detect existing dimensions with both Latin `x` (`U+0078`) and Cyrillic `х` (`U+0445`).
  - Prepend `print_` once (never `print_print_`) when `(!createFolder && renameOnly) || hasDims`.
  - `Rename Only` must preserve `Path.GetExtension(item.Path)`; conversion always outputs `.tif` (`LZW`, `WriteLayers = false`).
- **Cut marks (`Utils.AddGrayCorners` / `Utils.AddGrayBorder`):** Use CMYK K-only color by default; convert via `Utils.KToRgb` when `image.ColorSpace` is `sRGB` or `Adobe98`. Disable stroke antialiasing. Thickness thresholds: `<600` DPI = `1px`, `600–899` = `2px`, `>=900` = `3px`.
- **Multi-layer TIFFs:** Reject (`layers.Count > 1`) with a flatten warning rather than silently flattening.
- **Testability:** Keep pure prepress, naming, and format-handling helpers `internal static` on `Form1` or `public static` on `Utils` so `bebra-app.Tests` can test them without WinForms UI.

## WinForms Designer Rules
- Keep `.resx` files in the same folder as their matching `.cs` files (`Form1.resx`, `About.resx`, `Resources.resx`).
- Keep classic block `namespace ... { ... }` syntax in `Form1.cs`, `About.cs`, and `Resources.cs`, and `public` `get { return ...; }` properties in `Resources.cs`, so Visual Studio's `net48` WinForms Designer (`CodeDomSerializer`) parses them cleanly.
- Keep `private IContainer components = null;` initialized in forms to avoid `CS0649`.

## Known Edge Cases
- `comboBoxDensity` only wires `SelectedIndexChanged` (`Form1.cs:667`) and uses culture-sensitive `double.Parse` (`Form1.cs:565`); typed custom DPI values do not apply.
- `buttonMoreInfo_Click` (`Form1.cs:439-459`) runs synchronously on the UI thread without `try/catch/finally` or a `SelectedIndex >= 0` check.
- `Form1_DragDrop` deduplicates by `Path.GetFileName(item)` (`Form1.cs:113`), so identically named files from different directories cannot share a queue.
- `Form1_DragEnter` overwrites `e.Effect` per file (`Form1.cs:93-103`), reflecting only the last dragged file's extension.

## Release & Version Bump Checklist
When releasing `vX.Y.Z`:
1. Update the version string in `bebra_app/Form1.cs` (`formTitle` and `InitializeComponent`), `bebra_app/About.cs` (`label1.Text`), `installer.nsi` (default `VERSION`), and `.github/workflows/release.yml` (default `workflow_dispatch` input).
2. Maintain `CHANGELOG.md` at the repo root in Keep a Changelog format with `## [X.Y.Z] - YYYY-MM-DD` headings (matching tag `vX.Y.Z`), grouped under `### Added`, `### Fixed`, `### Changed`, and `### Removed` using concise, user-facing bullets (no internal commit hashes).
3. Update relevant pages in `wiki/` if behavior, controls, naming rules, or build/release steps changed.
4. Run `dotnet test bebra-app.slnx -c Release` and verify all tests pass before tagging and pushing `vX.Y.Z`.
5. `.github/workflows/release.yml` automatically extracts the matching `[X.Y.Z]` section from `CHANGELOG.md` as the GitHub Release body (falling back to GitHub auto-generated notes if missing).
