# Release and Packaging

Releases are automated via GitHub Actions (`.github/workflows/release.yml`) and produce two `win-x64` artifacts: an NSIS installer and a portable ZIP archive.

## Release Artifacts

| Artifact | Filename Pattern | Contents |
| --- | --- | --- |
| **Windows Installer** | `bebra-converter-<version>-setup.exe` | LZMA-compressed NSIS installer (`Program Files\BEBRA converter`, Start Menu & Desktop shortcuts, Add/Remove Programs registry entry, `Uninstall.exe`) |
| **Portable Archive** | `bebra-converter-<version>-win-x64.zip` | `bebra-app.exe`, `bebra-app.exe.config`, and all runtime `*.dll` files (including `Magick.Native-Q16-HDRI-OpenMP-x64.dll`) |

## Release Workflow (`.github/workflows/release.yml`)

Triggered by pushing a `v*` tag (e.g. `v0.1.2`) or manually via `workflow_dispatch` with a `version` input:

```mermaid
flowchart LR
    Trigger["Push tag vX.Y.Z or workflow_dispatch"] --> Test["dotnet test bebra-app.slnx -c Release"]
    Test --> NSIS["makensis installer.nsi"]
    NSIS --> Zip["Compress-Archive portable zip"]
    Zip --> Notes["Extract [X.Y.Z] from CHANGELOG.md"]
    Notes --> GH["Create GitHub Release + upload artifacts"]
```

### Release Notes Extraction
The workflow scans `CHANGELOG.md` for `## [X.Y.Z]` and extracts everything until the next `## [` heading as `release-notes.md`. If no matching section exists, it falls back to GitHub's auto-generated release notes.

## NSIS Installer (`installer.nsi`)

- **Compression:** Solid LZMA (`SetCompressor /SOLID lzma`)
- **Elevation:** `RequestExecutionLevel admin` (installs to `$PROGRAMFILES64\BEBRA converter`)
- **Registry:** Sets `SetRegView 64` and registers under `HKLM\Software\Microsoft\Windows\CurrentVersion\Uninstall\BEBRA converter` with `NoModify=1`, `NoRepair=1`.
- **Overrides:** Accepts `/DVERSION=<ver>` and `/DBUILD_DIR=<dir>` on the `makensis` command line.

### Building the Installer Locally

```powershell
dotnet build bebra-app.slnx -c Release
makensis /DVERSION=0.1.1 /DBUILD_DIR=bin\Release\net48 installer.nsi
```

## Release Checklist

Before pushing a new tag `vX.Y.Z`:

1. Update the version string in:
   - `bebra_app/Form1.cs` (`formTitle` and `InitializeComponent`)
   - `bebra_app/About.cs` (`label1.Text`)
   - `installer.nsi` (default `VERSION`)
   - `.github/workflows/release.yml` (default `workflow_dispatch` input)
   - Optionally `Properties/AssemblyInfo.cs` (`AssemblyVersion` / `AssemblyFileVersion`)
2. Add a `## [X.Y.Z] - YYYY-MM-DD` section to `CHANGELOG.md` grouped under `### Added`, `### Fixed`, `### Changed`, `### Removed`.
3. Run `dotnet test bebra-app.slnx -c Release` and verify all tests pass.
4. Commit, tag `vX.Y.Z`, and push the tag to trigger the Release workflow.
