# AGENTS.md

## Overview
**BEBRA converter** — .NET Framework 4.8 (`net48`, `x64`) WinForms print-prepress image converter (TIFF, PDF, JPG, PNG, WebP, BMP) using Magick.NET 15.1 (`Q16-HDRI-OpenMP-x64`) and `NaturalSort.Extension` 4.4. Source was recovered from the shipped `bebra-app.exe`.

## Repository Layout
- `bebra-app.slnx` — solution file.
- `bebra-app.csproj` — SDK-style WinForms project at repo root (`<RootNamespace />` is intentionally empty so `.resx` files embed as `bebra_app.*.resources`; excludes `tests\**` and `og\**`).
- `bebra_app/` — `Form1.cs` / `Form1.resx`, `About.cs` / `About.resx`, `ImageEntry.cs`, `Utils.cs`, `Program.cs`.
- `bebra_app.Properties/` — `Resources.cs` / `Resources.resx`, `Settings.cs`.
- `Properties/AssemblyInfo.cs` — assembly metadata (`GenerateAssemblyInfo` is `False`).
- `tests/bebra-app.Tests/` — xUnit test project (`net48`, `x64`).
- `og/` — gitignored original shipped binaries (`bebra-app.exe`, `Magick.*.dll`, `NaturalSort.Extension.dll`, `gs10040w64.exe`).

## Build & Runtime
- Build:
  - `dotnet build bebra-app.slnx -c Debug`
  - `dotnet build bebra-app.slnx -c Release`
  - Uses `Microsoft.NETFramework.ReferenceAssemblies.net48`, `System.Resources.Extensions` (`GenerateResourceUsePreserializedResources=true`), `Magick.NET-Q16-HDRI-OpenMP-x64` (`15.1.1`), and `NaturalSort.Extension` (`4.4.1`).
- Test:
  - `dotnet test bebra-app.slnx -c Release`
- Runtime:
  - `Magick.Native-Q16-HDRI-OpenMP-x64.dll` is provided automatically by the NuGet package.
  - PDF rasterization requires Ghostscript (`og/gs10040w64.exe`) installed on the machine.

## WinForms Designer Rules
- Keep `.resx` files in the same folder as their matching `.cs` files (`Form1.resx`, `About.resx`, `Resources.resx`).
- Keep classic block `namespace ... { ... }` syntax in `Form1.cs`, `About.cs`, and `Resources.cs`, and `public` `get { return ...; }` properties in `Resources.cs`, so Visual Studio's `net48` WinForms Designer (`CodeDomSerializer`) parses them cleanly.
- Keep `private IContainer components = null;` initialized in forms to avoid `CS0649`.

## Release Changelogs
- Maintain `CHANGELOG.md` at the repository root in Keep a Changelog format with `## [X.Y.Z] - YYYY-MM-DD` headings (matching tag `vX.Y.Z`).
- Group entries under `### Added`, `### Fixed`, `### Changed`, and `### Removed` using concise, user-facing bullets (describe observable behavior, not internal commit hashes).
- Add the new `## [X.Y.Z] - YYYY-MM-DD` section to `CHANGELOG.md` before pushing tag `vX.Y.Z`.
- `.github/workflows/release.yml` automatically extracts the matching `[X.Y.Z]` section from `CHANGELOG.md` as the GitHub Release body (falling back to GitHub auto-generated notes if missing).

