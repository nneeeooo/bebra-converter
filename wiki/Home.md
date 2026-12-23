# BEBRA converter Wiki

**BEBRA converter** is a Windows desktop (`.NET Framework 4.8`, `x64`, WinForms, `PerMonitorV2` DPI-aware) print-prepress image converter powered by [Magick.NET](https://github.com/dlemstra/Magick.NET) `15.1.1` (`Q16-HDRI-OpenMP-x64`) and [NaturalSort.Extension](https://github.com/tompazourek/NaturalSort.Extension) `4.4.1`.

It automates repetitive print-shop prepress tasks: batch-converting raster images and PDFs into LZW-compressed `.tif` files, normalizing DPI and alpha channels, drawing gray cut marks, inspecting print metadata, and renaming outputs with millimeter dimensions and copy counts.

## Wiki Contents

| Page | Description |
| --- | --- |
| [User Guide](User-Guide.md) | Everyday usage, UI controls, multi-select, metadata inspection, and troubleshooting |
| [Prepress Pipeline](Prepress-Pipeline.md) | Format dispatch, DPI resolution, resampling, transparency, cut marks, and PDF rasterization |
| [Output Naming Rules](Output-Naming-Rules.md) | Exact filename generation rules (`druk` folder, `print_` prefix, mm dimensions, `_Nsht` count, PDF pages) |
| [Architecture](Architecture.md) | Repository layout, component interactions, threading model, memory limits, and WinForms Designer rules |
| [Development and Testing](Development-and-Testing.md) | Local build/test setup, xUnit test suite breakdown, and codebase audit / known edge cases |
| [Release and Packaging](Release-and-Packaging.md) | Versioning, `CHANGELOG.md` conventions, NSIS installer, portable zip, and GitHub Actions CI |

## Quick Summary

- **Runtime:** Windows `x64`, `.NET Framework 4.8`
- **External dependency:** [Ghostscript](https://www.ghostscript.com/) (required only for PDF/AI rasterization)
- **Supported inputs:** `.tif`, `.tiff`, `.pdf`, `.jpg`, `.jpeg`, `.png`, `.webp`, `.bmp` (plus `.ai` if recognized by Magick.NET on PDF dispatch)
- **Primary output:** Single-layer, LZW-compressed `.tif` (or original format copy in `Rename Only` mode)
- **Current version:** `0.1.1`
- **License:** MIT (`© 2026 Andrii Lytvyn`)
