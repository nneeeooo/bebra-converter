# Output Naming Rules

Output paths are constructed deterministically by `Form1.BuildOutputPath(...)` (`bebra_app/Form1.cs`).

## Path Formula

```text
<outDir>\<prefix><baseName><pagePart><dimPart><countPart><extension>
```

| Segment | Rule |
| --- | --- |
| `outDir` | `<sourceDir>\druk` when **Create Folder** is checked (created automatically if missing); otherwise `<sourceDir>` |
| `prefix` | `"print_"` when `((!createFolder && renameOnly) || hasDims)` is true **and** `baseName` does not already contain `"print_"`; otherwise `""` |
| `baseName` | `Path.GetFileNameWithoutExtension(ogPath)` |
| `pagePart` | `"_<pageNum>"` (1-based) when `multipagePdf` is true; otherwise `""` |
| `dimPart` | `""` if `baseName` already contains `<W>x<H>` (Latin `x`) or `<W>х<H>` (Cyrillic `х`); otherwise `"_<W>x<H>"` |
| `countPart` | `"_<count>sht"` when `count > 1`; otherwise `""` (`sht` = шт., pieces/copies) |
| `extension` | `".tif"` in normal conversion mode; original `Path.GetExtension(ogPath)` in `Rename Only` mode |

## Why `print_` Prefix Exists

When an input filename already includes its exact millimeter dimensions (for example, `poster_100x200.tif`) or when running `Rename Only` without `Create Folder`, saving into the same directory without a prefix could collide with and overwrite the source file. Prepending `print_` prevents accidental clobbering while avoiding duplicate `print_print_` prefixes.

## Cyrillic vs Latin Dimension Check

Print-shop files in Ukrainian/Russian workflows often use the Cyrillic letter `х` (`U+0445`) instead of Latin `x` (`U+0078`) in dimensions like `100х200`. `BuildOutputPath` checks both:

```csharp
bool hasDims = name.Contains($"{widthMm}х{heightMm}") || name.Contains($"{widthMm}x{heightMm}");
```

If either is present, dimensions are not appended a second time.

## Examples

Assume source directory `C:\Jobs`, dimensions `100x200` mm (or `210x297` mm for PDF):

| Input File | Mode | Create Folder | Count | Output Path |
| --- | --- | --- | --- | --- |
| `flyer.png` | Convert | Off | `1` | `C:\Jobs\flyer_100x200.tif` |
| `flyer.png` | Convert | Off | `5` | `C:\Jobs\flyer_100x200_5sht.tif` |
| `flyer.png` | Convert | On | `1` | `C:\Jobs\druk\flyer_100x200.tif` |
| `poster_100x200.tif` | Convert | Off | `1` | `C:\Jobs\print_poster_100x200.tif` |
| `poster_100х200.tif` | Convert | Off | `1` | `C:\Jobs\print_poster_100х200.tif` |
| `banner.jpg` | Rename Only | Off | `4` | `C:\Jobs\print_banner_100x200_4sht.jpg` |
| `poster_100x200.jpg` | Rename Only | Off | `2` | `C:\Jobs\print_poster_100x200_2sht.jpg` |
| `print_poster_100x200.jpg` | Rename Only | Off | `1` | `C:\Jobs\print_poster_100x200.jpg` |
| `book.pdf` (page 3 of N) | Convert | Off | `1` | `C:\Jobs\book_3_210x297.tif` |
