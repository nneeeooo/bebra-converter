# Development and Testing

## Prerequisites

- Windows `x64`
- .NET SDK (CI uses `.NET 10.0.x`; builds target `net48` using `Microsoft.NETFramework.ReferenceAssemblies.net48`)
- Optional: Visual Studio for WinForms Designer editing
- Optional: Ghostscript (for manual PDF conversion testing)
- Optional: NSIS (`makensis`) for building the Windows installer locally

## Build & Test Commands

```powershell
# Debug build
dotnet build bebra-app.slnx -c Debug

# Release build
dotnet build bebra-app.slnx -c Release

# Run full xUnit test suite
dotnet test bebra-app.slnx -c Release
```

## Project Configuration Details

- **`bebra-app.csproj`:**
  - `<TargetFramework>net48</TargetFramework>` and `<PlatformTarget>x64</PlatformTarget>`
  - `<LangVersion>14.0</LangVersion>`, `<AllowUnsafeBlocks>True</AllowUnsafeBlocks>`
  - `<GenerateAssemblyInfo>False</GenerateAssemblyInfo>` (metadata lives in `Properties/AssemblyInfo.cs`)
  - `<RootNamespace />` is intentionally empty so `.resx` files embed under `bebra_app.*`
  - `<GenerateResourceUsePreserializedResources>true</GenerateResourceUsePreserializedResources>` with `System.Resources.Extensions` `11.0.0`
  - `<DefaultItemExcludes>` excludes `tests\**` and `og\**`
- **Dependencies:**
  - `Magick.NET-Q16-HDRI-OpenMP-x64` `15.1.1` (includes `Magick.Native-Q16-HDRI-OpenMP-x64.dll` automatically)
  - `NaturalSort.Extension` `4.4.1`
  - `Microsoft.NETFramework.ReferenceAssemblies.net48` `1.0.3` (`PrivateAssets="all"`)

## WinForms Designer Rules

To keep Visual Studio's `net48` WinForms Designer (`CodeDomSerializer`) working cleanly:
1. Keep `.resx` files in the same folder as their matching `.cs` files (`Form1.resx`, `About.resx`, `Resources.resx`).
2. Keep classic block `namespace ... { ... }` syntax in `Form1.cs`, `About.cs`, and `Resources.cs`.
3. Keep `public` `get { return ...; }` property accessors in `Resources.cs`.
4. Keep `private IContainer components = null;` initialized in `Form1` and `About` to avoid `CS0649`.

## Automated Test Suite (`tests/bebra-app.Tests`)

`Properties/AssemblyInfo.cs` grants `InternalsVisibleTo("bebra-app.Tests")` so tests exercise internal pipeline helpers directly without launching WinForms UI.

| Test File | Tests | Coverage |
| --- | --- | --- |
| `UtilsTests.cs` | 11 cases (6 methods) | `pxToMm` (normal & `<=0` DPI fallback), `mmToPx`, `ResolveDpi` (PPI, PPCM, fallback, zero), `getPxThicknessByDpi` thresholds (`300`/`599`/`600`/`899`/`900`), `KToRgb` (`0` white, `1` black) |
| `OutputPathTests.cs` | 7 cases (6 methods) | Standard dims + count, `druk` subfolder creation, Latin `x` & Cyrillic `х` dedup + `print_` prefix, `Rename Only` extension preservation, no duplicate `print_`, multipage PDF page suffix |
| `ConversionTests.cs` | 5 cases (5 methods) | Multi-layer TIFF rejection & file handle release, single-layer TIFF LZW + `_3sht` + corners, PNG transparency on/off with `0` DPI, BMP to TIFF conversion, JPG `Rename Only` |

> Note: PDF rasterization (`handlePdfAsync`) is not covered by automated unit tests because it depends on a host Ghostscript installation.

## Codebase Audit & Known Edge Cases

The following non-blocking edge cases were identified during static analysis of `0.1.1`:

1. **Custom typed DPI ignored (`bebra_app/Form1.cs:667`):** `comboBoxDensity` allows typing up to 3 characters, but only `SelectedIndexChanged` is wired. Typing a value without picking a dropdown preset does not update `entry.Density`.
2. **Culture-sensitive DPI parsing (`bebra_app/Form1.cs:565`):** `double.Parse(comboBoxDensity.Text)` uses the current thread culture instead of `CultureInfo.InvariantCulture`.
3. **Synchronous `More Info` without error handling (`bebra_app/Form1.cs:439-459`):** `buttonMoreInfo_Click` runs on the UI thread without `try/catch/finally` (an exception leaves controls disabled) and does not guard `listBoxEntries.SelectedIndex >= 0` if selection was cleared.
4. **Basename-only deduplication (`bebra_app/Form1.cs:113`):** `Form1_DragDrop` deduplicates by `Path.GetFileName(item)`, preventing two identically named files from different directories from being queued together.
5. **Drag-enter cursor effect (`bebra_app/Form1.cs:93-103`):** `Form1_DragEnter` overwrites `e.Effect` for each file in the drop list, so the cursor reflects only the last file's validity (drop filtering still checks every file individually).
6. **Version string duplication:** `0.1.1` is hardcoded separately in `Form1.cs` (`formTitle` and `InitializeComponent`), `About.cs`, `installer.nsi`, and `.github/workflows/release.yml`, while `Properties/AssemblyInfo.cs` remains `1.0.0.0`.
7. **Unused resource:** `Resources.Moderniz` (`bebra_app.Properties/Resources.cs:70`) is not referenced anywhere in the UI.
