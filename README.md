# <img src="app.ico" width="32" height="32" alt="BEBRA converter"> BEBRA converter

**B**atch **E**xport, **B**order & **R**aster **A**utomation — Windows desktop (WinForms, .NET Framework 4.8, PerMonitorV2 DPI-aware) print-prepress image converter built with Magick.NET.

![BEBRA converter screenshot](docs/screenshot.png)

## Features
- Drag-and-drop queue with natural filename sorting for `.tif`/`.tiff`, `.pdf`, `.jpg`/`.jpeg`, `.png`, `.webp`, and `.bmp`
- Exports LZW-compressed `.tif` files with per-file `Count` (`_Nsht`), `DPI`, and `Transparency`
- Optional gray `Cut marks` (`border` or `corners`) with configurable `Gray` level
- Automatic mm-dimension and `druk` subfolder / `print_` prefix naming, plus `Rename Only` mode
- Image metadata inspector (dimensions in mm, color space, DPI, compression, ICC profile, layers)

## Requirements
- Windows x64, .NET Framework 4.8
- [Ghostscript](https://www.ghostscript.com/) installed for PDF rasterization

## Build & Test
```powershell
dotnet build bebra-app.slnx -c Release
dotnet test bebra-app.slnx -c Release
```

## Libraries
- [Magick.NET](https://github.com/dlemstra/Magick.NET) 15.1 (`Apache-2.0`)
- [NaturalSort.Extension](https://github.com/tompazourek/NaturalSort.Extension) 4.4 (`MIT`)
- [Ghostscript](https://www.ghostscript.com/) (`AGPL-3.0`)

## License
MIT — see [LICENSE](LICENSE). © 2026 [Andrii Lytvyn](https://andriilytvyn.pp.ua).
