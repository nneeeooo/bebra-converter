using System;
using System.IO;
using System.Threading.Tasks;
using ImageMagick;
using Xunit;

namespace bebra_app.Tests
{
    public class ConversionTests : IDisposable
    {
        private readonly string _tempDir;

        public ConversionTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "bebra-conv-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        private static ImageEntry MakeEntry(string path, int count = 1, bool transparency = false, bool corners = false, bool border = false)
        {
            return new ImageEntry
            {
                Path = path,
                Color = ColorSpace.sRGB,
                Density = new Density(300, DensityUnit.PixelsPerInch),
                Count = count,
                AddCorners = corners,
                AddBorder = border,
                GrayLevel = 0.8f,
                Transparency = transparency
            };
        }

        [Fact]
        public async Task HandleTiffAsync_MultilayerTiff_ReturnsTrueAndReleasesHandle()
        {
            string path = Path.Combine(_tempDir, "multi.tif");
            using (MagickImageCollection col = new MagickImageCollection())
            {
                col.Add(new MagickImage(MagickColors.White, 100, 100));
                col.Add(new MagickImage(MagickColors.Black, 100, 100));
                col.Write(path);
            }

            bool needsFlatten = await Form1.handleTiffAsync(MakeEntry(path), createFolder: false);
            Assert.True(needsFlatten);

            File.Delete(path);
            Assert.False(File.Exists(path));
        }

        [Fact]
        public async Task HandleTiffAsync_SingleLayer_WritesLzwTifWithCount()
        {
            string path = Path.Combine(_tempDir, "card.tif");
            using (MagickImage img = new MagickImage(MagickColors.White, 1181, 591))
            {
                img.Density = new Density(300, DensityUnit.PixelsPerInch);
                img.Write(path);
            }

            bool needsFlatten = await Form1.handleTiffAsync(MakeEntry(path, count: 3, corners: true), createFolder: true);
            Assert.False(needsFlatten);

            string expectedOut = Path.Combine(_tempDir, "druk", "card_100x50_3sht.tif");
            Assert.True(File.Exists(expectedOut));

            MagickImageInfo outInfo = new MagickImageInfo(expectedOut);
            Assert.Equal(MagickFormat.Tiff, outInfo.Format);
            Assert.Equal(CompressionMethod.LZW, outInfo.Compression);
        }

        [Fact]
        public async Task HandleRasterAsync_PngWithAndWithoutTransparency_RespectsEntrySetting()
        {
            string path = Path.Combine(_tempDir, "logo.png");
            using (MagickImage img = new MagickImage(MagickColors.Transparent, 720, 720))
            {
                img.Density = new Density(0);
                img.Write(path);
            }

            ImageEntry entryWithAlpha = MakeEntry(path, transparency: true);
            entryWithAlpha.Density = new Density(0);
            await Form1.handleRasterAsync(entryWithAlpha, createFolder: false);
            string outWithAlpha = Path.Combine(_tempDir, "logo_254x254.tif");
            Assert.True(File.Exists(outWithAlpha));
            using (MagickImage res = new MagickImage(outWithAlpha))
            {
                Assert.True(res.HasAlpha);
            }

            File.Delete(outWithAlpha);

            ImageEntry entryNoAlpha = MakeEntry(path, transparency: false);
            entryNoAlpha.Density = new Density(0);
            await Form1.handleRasterAsync(entryNoAlpha, createFolder: false);
            Assert.True(File.Exists(outWithAlpha));
            using (MagickImage res = new MagickImage(outWithAlpha))
            {
                Assert.False(res.HasAlpha);
            }
        }

        [Fact]
        public async Task HandleRasterAsync_Bmp_ConvertsToTif()
        {
            string path = Path.Combine(_tempDir, "sample.bmp");
            using (MagickImage img = new MagickImage(MagickColors.Red, 300, 300))
            {
                img.Density = new Density(300, DensityUnit.PixelsPerInch);
                img.Write(path);
            }

            await Form1.handleRasterAsync(MakeEntry(path), createFolder: false);

            string[] outputs = Directory.GetFiles(_tempDir, "sample_*.tif");
            Assert.Single(outputs);
            Assert.Equal(MagickFormat.Tiff, new MagickImageInfo(outputs[0]).Format);
        }

        [Fact]
        public void HandleRenameOnly_Jpg_PreservesExtension()
        {
            string path = Path.Combine(_tempDir, "banner.jpg");
            using (MagickImage img = new MagickImage(MagickColors.Blue, 1181, 1181))
            {
                img.Density = new Density(300, DensityUnit.PixelsPerInch);
                img.Write(path);
            }

            Form1.handleRenameOnly(MakeEntry(path, count: 4), createFolder: false);

            string expectedOut = Path.Combine(_tempDir, "print_banner_100x100_4sht.jpg");
            Assert.True(File.Exists(expectedOut));
        }
    }
}
