# TODO

Findings from `/ponytail-review`.

## Must fix

- [x] **1. Background thread touches UI controls and can crash during Run / Bulk Run** (`bebra_app/Form1.cs:L395-412`, `L433-457`, `L290-313`)
  - **Problem:** `ConfigureAwait(false)` moves execution to a threadpool thread before touching WinForms controls (`toolStripStatusLabel1`, `enableControl()`, `listBoxEntries.Focus()`, `checkBoxTransparency`), throwing `InvalidOperationException` in Debug.
  - **Fix:** Remove `.ConfigureAwait(continueOnCapturedContext: false)` on UI-side awaits and run heavy Magick work in `Task.Run(...)` using plain data from `ImageEntry`.

- [x] **2. Per-file settings are ignored during Bulk Run and multi-select Run** (`bebra_app/Form1.cs:L220`, `L246-269`, `L292-311`, `L320-343`, `L363`)
  - **Problem:** Handlers read live UI controls (`numericUpDownCount.Value`, `radioButton1.Checked`, `checkBoxTransparency.Checked`) instead of `entry.Count`, `entry.AddCorners`, `entry.AddBorder`, `entry.GrayLevel`, and `entry.Transparency`.
  - **Fix:** Pass `entry` into `saveImageAsync` and read all per-file settings from `entry`.

- [x] **3. UI locks permanently after a multi-layer TIFF or any conversion error** (`bebra_app/Form1.cs:L239-244`, `L373-412`, `L414-457`)
  - **Problem:** Early `return` on multi-layer TIFF skips `enableControl()` and leaves `layers` undisposed; `async void` handlers crash the app on any Magick exception.
  - **Fix:** Wrap both click handlers in `try/catch/finally` (restoring controls and title in `finally`) and wrap `MagickImageCollection` / `MagickImage` in `using`.

- [x] **4. Clicking `corners` or `border` can get wiped back to `none`** (`bebra_app/Form1.cs:L548-560`)
  - **Problem:** `radioButton3_CheckedChanged` lacks `!radioButton3.Checked`, so unchecking `none` clears `AddCorners` and `AddBorder` on selected entries.
  - **Fix:** Add `|| !radioButton3.Checked` to the guard on line 550.

- [x] **5. Missing-file check inspects wrong item on multi-select, and `.bmp` files are silently skipped** (`bebra_app/Form1.cs:L25`, `L380`, `L403`, `L448`)
  - **Problem:** Line 380 checks `Entries[listBoxEntries.SelectedIndex].Path` instead of `item.Path`; `.bmp` is in `supportedFormats` but never matched by format dispatch.
  - **Fix:** Check `File.Exists(item.Path)` on line 380 and add `|| fileInfo.Format == MagickFormat.Bmp` (or remove `.bmp` from `supportedFormats`).

- [x] **6. Duplicate `druk_` prefix and wrong `.tif` extension in Rename Only mode** (`bebra_app/Form1.cs:L369-370`)
  - **Problem:** Unchecked `Create Folder` with dimension-tagged filename prepends `druk_` twice (`druk_druk_*`) and forces `.tif` on non-TIFF files.
  - **Fix:** Compute prefix once (skip `druk_` if filename already starts with it) and preserve `Path.GetExtension(item.Path)`.

- [x] **7. Images with 0 DPI produce `Infinity` dimensions in filenames** (`bebra_app/Utils.cs:L9-12`, `bebra_app/Form1.cs:L217-219`, `L466-468`)
  - **Problem:** Files without DPI metadata have `Density.X == 0`, causing division by zero (`∞x∞` filenames and `0`-px cut marks).
  - **Fix:** Default `dpi <= 0` to `72` (or `entry.Density.X` when positive) before calling `pxToMm`.

## Should fix

- [x] **8. Image processing and batch dispatch are copy-pasted across 5 methods** (`bebra_app/Form1.cs:L246-346`, `L373-457`)
  - **Problem:** Same transform pipeline is duplicated across `handleTiffAsync`, `handlePdfAsync`, and `handleJpgPngWebp`; same dispatch loop is duplicated across `buttonRun_ClickAsync` and `buttonBulkRun_ClickAsync`.
  - **Fix:** Extract `ApplyPrepress(IMagickImage<float> image, ImageEntry entry, bool resample)` and `RunEntriesAsync(IList<ImageEntry> items)`.

## Nice to have

- [x] **9. Unused fields and no-op calls** (`bebra_app/Form1.cs:L31`, `L361`, `L490`, `bebra_app/About.cs:L49-51`)
  - **Problem:** Leftover `itemImageBindingSource`, `_ = $"{num}x{num2}"`, `GC.Collect(0, ...)`, and empty `About_Load`.
  - **Fix:** Remove unused discard, `GC.Collect`, and empty event handler.
