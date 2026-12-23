# Prepress Pipeline

Every file processed in normal mode (when `Rename Only` is unchecked) passes through format dispatch, prepress transformation, and LZW TIFF serialization.

## Pipeline Flow

```mermaid
flowchart LR
    File["Input File"] --> Check{"File.Exists?"}
    Check -- No --> ErrMissing["MessageBox error & stop batch"]
    Check -- Yes --> Mode{"Rename Only?"}
    Mode -- Yes --> Copy["handleRenameOnly (File.Copy)"]
    Mode -- No --> Probe["new MagickImageInfo(path)"]
    Probe --> Tif["Tif / Tiff"]
    Probe --> Pdf["Pdf / Ai"]
    Probe --> Raster["Jpeg / Jpg / Png / WebP / Bmp"]
    Tif --> Layers{"layers.Count > 1?"}
    Layers -- Yes --> ErrLayer["MessageBox: Flatten in Photoshop & stop batch"]
    Layers -- No --> PrepTif["ApplyPrepress(alpha: true, resample: true)"]
    Pdf --> Ghost["MagickImageCollection (8-bit, TrimBox+CropBox, entry.Density)"]
    Ghost --> PrepPdf["Per page: ApplyPrepress(alpha: true, resample: false)"]
    Raster --> PrepRas["ApplyPrepress(alpha: PNG/WebP only, resample: true)"]
    PrepTif --> Save["saveImageAsync (.tif, LZW, WriteLayers=false)"]
    PrepPdf --> Save
    PrepRas --> Save
```

## 1. Format Dispatch

Although drag-and-drop filters by 8 file extensions (`.tiff`, `.tif`, `.png`, `.jpeg`, `.jpg`, `.bmp`, `.pdf`, `.webp`), execution inspects the actual file header via `new MagickImageInfo(item.Path)` and dispatches on `fileInfo.Format`:

| `MagickFormat` | Handler | Transparency Allowed | Resample Enabled |
| --- | --- | --- | --- |
| `Tif`, `Tiff` | `handleTiffAsync` | Yes (when `entry.Transparency` is checked) | Yes |
| `Pdf`, `Ai` | `handlePdfAsync` | Yes (when `entry.Transparency` is checked) | No (rasterized directly at `entry.Density`) |
| `Png`, `WebP` | `handleRasterAsync` | Yes (when `entry.Transparency` is checked) | Yes |
| `Jpeg`, `Jpg`, `Bmp` | `handleRasterAsync` | No (alpha always forced off) | Yes |

### Multi-Layer TIFF Guard
`handleTiffAsync` loads the file into a `MagickImageCollection`. If `layers.Count > 1`, it immediately disposes the collection, returns `true`, and `RunEntriesAsync` displays:

> `TIFF contains multiple layers`
> `Flatten using Photoshop and reupload`

The current batch stops at that file.

### PDF / AI Rasterization
`handlePdfAsync` requires **Ghostscript** to be installed on the machine. It reads the document with:
- `Depth = 8u` (8 bits per channel)
- `Density = entry.Density` (renders vector pages directly at target DPI, so `resample: false`)
- `PdfReadDefines { UseTrimBox = true, UseCropBox = true }`

If the PDF has more than one page (`layers.Count > 1`), each page is processed and saved separately with a 1-based page suffix (`_1`, `_2`, ...).

## 2. Prepress Transformations (`ApplyPrepress`)

Applied in strict order to each `IMagickImage<float>`:

1. **Alpha / Transparency:**
   - If `entry.Transparency && allowTransparency`: sets alpha active (`AlphaAction.Set`), then strips alpha if the image is fully opaque (`AlphaAction.OffIfOpaque`).
   - Otherwise: disables alpha (`AlphaAction.Off`).
2. **Output format & compression:**
   - `image.Settings.Format = MagickFormat.Tif`
   - `image.Settings.Compression = CompressionMethod.LZW`
3. **Resampling:**
   - If `resample && entry.Density.X > 0 && image.Density.X != entry.Density.X`: calls `image.Resample(entry.Density.X, entry.Density.Y)` to scale pixel dimensions to match the requested DPI while preserving physical size.
4. **Density metadata:**
   - If `entry.Density.X > 0`: assigns `image.Density = entry.Density`.
5. **Cut marks (optional):**
   - Resolves effective DPI via `Utils.ResolveDpi(image.Density, entry.Density)`.
   - Draws `AddGrayCorners` if `entry.AddCorners`, or `AddGrayBorder` if `entry.AddBorder`.

## 3. DPI Resolution & Unit Math (`Utils`)

| Method | Formula / Behavior |
| --- | --- |
| `ResolveDpi(density, fallback)` | Converts `density` to `PixelsPerInch` and rounds `X` to 0 decimals. If `<= 0`, tries `fallback`. If still `<= 0`, defaults to `72.0`. |
| `pxToMm(px, dpi)` | If `dpi <= 0`, uses `72.0`. Returns `Math.Round(px * 25.4 / dpi)`. |
| `mmToPx(mm, dpi)` | If `dpi <= 0`, uses `72.0`. Returns `Math.Max(1, (int)Math.Floor(mm / 25.4 * dpi))`. |

Defaulting `<= 0` DPI to `72.0` prevents division-by-zero (`∞x∞` filenames and `0`-px cut marks) on images lacking DPI metadata.

## 4. Cut Marks (`AddGrayCorners` / `AddGrayBorder`)

### Stroke Thickness (`getPxThicknessByDpi`)
| Effective DPI | Stroke Width |
| --- | --- |
| `< 600` | `1 px` |
| `600` – `899` | `2 px` |
| `>= 900` | `3 px` |

### Color Calculation
- **Default (CMYK / other color spaces):** Pure K-channel black/gray `new MagickColor(0f, 0f, 0f, grayLevel * Quantum.Max, Quantum.Max)` so cut marks print on the black plate only.
- **`sRGB` or `Adobe98`:** Converted via `Utils.KToRgb(grayLevel)` where channel value is `(int)(Quantum.Max * (1f - K))` (`0.0` = white, `1.0` = black; default `0.8` = dark gray).
- Antialiasing is disabled (`DisableStrokeAntialias()`) for crisp 1–3 px hairline marks.

### Geometry
- **`corners`:** Draws 4 L-shaped corner marks of length `mmToPx(4.0, dpi)` (4 mm) along the outer image edges.
- **`border`:** Draws a single unfilled rectangle from `(0, 0)` to `(image.Width - 1, image.Height - 1)`.

## 5. Serialization (`saveImageAsync`)

Writes the processed image asynchronously using `TiffWriteDefines { WriteLayers = false }` to guarantee a flat, RIP-friendly LZW `.tif` file.

## 6. Rename Only Mode (`handleRenameOnly`)

When `Rename Only` is checked:
- Skips decoding/resampling/cut marks entirely.
- Reads dimensions and DPI from `MagickImageInfo`.
- Computes the destination path using `BuildOutputPath(..., extension: Path.GetExtension(item.Path), renameOnly: true)`.
- Copies the original file with `File.Copy(item.Path, destFileName, overwrite: true)`, preserving the original format and extension.
