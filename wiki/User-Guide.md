# User Guide

## Requirements

- Windows `x64` with `.NET Framework 4.8`
- [Ghostscript](https://www.ghostscript.com/) installed on the system (only required for `.pdf` files)

## Typical Workflow

1. Launch **BEBRA converter** (`bebra-app.exe`).
2. Drag and drop one or more supported files (`.tif`, `.tiff`, `.pdf`, `.jpg`, `.jpeg`, `.png`, `.webp`, `.bmp`) anywhere onto the window.
   - Files are sorted automatically using **natural sort** (`1.tif`, `2.tif`, `10.tif` instead of `1`, `10`, `2`).
3. Select one or multiple files in the queue list (`Ctrl+Click` or `Shift+Click`) to adjust their per-file settings:
   - **Count**, **DPI**, **Gray**, **Cut marks**, and **Transparency** apply to all currently selected entries.
4. Choose global run options:
   - **Create Folder** — writes outputs into a `druk` subfolder next to each source file.
   - **Rename Only** — copies files with standardized prepress names without re-encoding.
5. Click **Run** to process only the selected items, or **Bulk Run** to process the entire queue.

## UI Controls Reference

### Top Bar (Per-File Settings)

| Control | Range / Options | Default | Effect |
| --- | --- | --- | --- |
| **Count** | `1` – `500` | `1` | Appends `_<N>sht` to output filename when `> 1` |
| **DPI** | `300`, `150`, `100`, `72`, `50` | Source DPI | Target DPI for raster resampling or PDF rasterization (select from dropdown to apply) |
| **Gray** | `0.1` – `1.0` (step `0.1`) | `0.8` | Darkness of cut marks (`1.0` = solid black, `0.1` = light gray) |
| **Cut marks** | `border` / `corners` / `none` | `none` | Draws a full border or 4 mm corner crop marks |

### Queue & Checkboxes

| Control | Scope | Behavior |
| --- | --- | --- |
| **File List** | Queue | Multi-select enabled (`MultiExtended`). Press `Delete` to remove selected items. Click empty area to clear selection. |
| **Transparency** | Per-file | Preserves alpha channel on `.tif`, `.pdf`, `.png`, and `.webp` (if image is not fully opaque). Ignored for `.jpg`/`.bmp`. |
| **Create Folder** | Global | Outputs into `<sourceDir>\druk\`. |
| **Rename Only** | Global | Copies original files with prepress naming; skips Magick.NET processing. |

### Metadata Inspector & Bottom Actions

Selecting a file populates the monospace info box with `GetMagickInfo`:
- `size` (in `мм`)
- `color` (color space)
- `dpi` (resolved PPI)
- `compression`
- `format`

| Button | Action |
| --- | --- |
| **About** (icon) | Opens the About dialog (version, author link, library credits) |
| **Clear** | Empties the queue and resets controls |
| **More Info** | Loads the full file to append ICC `profile` description and `layers` count (`[NEEDS FLATTENING]` if `> 1`) |
| **Bulk Run** | Runs all queued files sequentially with `[i/N] filename` status bar progress |
| **Run** | Runs only the currently selected files |

## Troubleshooting

- **"TIFF contains multiple layers — Flatten using Photoshop and reupload"**: Multi-layer TIFFs are intentionally rejected to avoid unexpected layer blending in RIP software. Flatten the TIFF first and re-drop it.
- **PDF conversion fails**: Verify Ghostscript (`x64`) is installed and accessible to Magick.NET.
- **"File ... not found"**: A queued file was moved or deleted before clicking `Run` / `Bulk Run`. Remove it (`Delete`) or `Clear` the queue.
- **Duplicate filenames ignored on drop**: Queue deduplication matches by filename (`Path.GetFileName`), so two files with the exact same name from different folders cannot be in the same batch at once.
- **Image has `0` DPI metadata**: Automatically falls back to `72` DPI for millimeter dimension calculations and cut marks.
