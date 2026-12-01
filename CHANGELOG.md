# Changelog

All notable changes to **BEBRA converter** are documented in this file.

## [0.1.1] - 2026-12-01

### Added
- Full WinForms source recovery and SDK-style `.NET Framework 4.8` (`x64`) project setup (`bebra-app.slnx`, `bebra-app.csproj`).
- `PerMonitorV2` high-DPI awareness (`app.manifest`, `App.config`) for sharp rendering on high-DPI displays.
- Top-bar field labels (`Count`, `DPI`, `Gray`, `Cut marks`) in the main window.
- Libraries credit list (`Magick.NET 15.1`, `NaturalSort.Extension 4.4`, `Ghostscript`) and full-width banner in the About dialog.
- NSIS Windows installer (`bebra-converter-0.1.1-setup.exe`) and portable `win-x64` zip (`bebra-converter-0.1.1-win-x64.zip`).
- Automated xUnit test suite (`23` tests covering `Utils`, output naming, and Magick.NET conversions).

### Fixed
- Fixed cross-thread UI access crashes during `Run` and `Bulk Run` by running Magick.NET work on background tasks and updating UI on the UI thread.
- Fixed per-file settings (`Count`, `DPI`, `Cut marks`, `Gray`, `Transparency`) being ignored in `Bulk Run` and multi-select `Run`.
- Fixed permanent UI lock and native memory leaks on multi-layer TIFF warnings or conversion errors.
- Fixed switching cut marks from `none` to `corners`/`border` resetting `AddCorners`/`AddBorder`.
- Fixed missing-file validation on multi-select `Run` and added `.bmp` conversion support.
- Fixed duplicate `print_` prefix and `.tif` extension override in `Rename Only` mode.
- Fixed division by zero (`∞x∞` dimensions) when input images have `0` DPI metadata (defaults to `72` DPI).

### Changed
- Renamed output filename prefix from `druk_` to `print_` (while keeping the `druk` subfolder).
- Updated dependencies to `Magick.NET-Q16-HDRI-OpenMP-x64` `15.1.1` (resolving known security advisories) and `NaturalSort.Extension` `4.4.1`.
- Updated copyright year to `2026` and website to `https://andriilytvyn.pp.ua`.
