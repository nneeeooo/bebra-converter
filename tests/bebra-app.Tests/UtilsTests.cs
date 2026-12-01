using ImageMagick;
using Xunit;

namespace bebra_app.Tests
{
    public class UtilsTests
    {
        [Fact]
        public void PxToMm_At300Dpi_ConvertsCorrectly()
        {
            Assert.Equal(100.0, Utils.pxToMm(1181, 300.0));
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-150.0)]
        public void PxToMm_ZeroOrNegativeDpi_DefaultsTo72(double dpi)
        {
            double mm = Utils.pxToMm(720, dpi);
            Assert.False(double.IsInfinity(mm));
            Assert.Equal(254.0, mm);
        }

        [Fact]
        public void MmToPx_At300Dpi_AndZeroDpi_ReturnsPositivePixels()
        {
            Assert.Equal(1181, Utils.mmToPx(100.0, 300.0));
            Assert.Equal(283, Utils.mmToPx(100.0, 0.0));
        }

        [Fact]
        public void ResolveDpi_HandlesPpiPpcmFallbackAndZero()
        {
            Assert.Equal(300.0, Utils.ResolveDpi(new Density(300, DensityUnit.PixelsPerInch)));
            Assert.Equal(300.0, Utils.ResolveDpi(new Density(118.11, DensityUnit.PixelsPerCentimeter)));
            Assert.Equal(150.0, Utils.ResolveDpi(new Density(0), new Density(150, DensityUnit.PixelsPerInch)));
            Assert.Equal(72.0, Utils.ResolveDpi(new Density(0), new Density(0)));
        }

        [Theory]
        [InlineData(300.0, 1)]
        [InlineData(599.0, 1)]
        [InlineData(600.0, 2)]
        [InlineData(899.0, 2)]
        [InlineData(900.0, 3)]
        public void GetPxThicknessByDpi_MatchesThresholds(double dpi, int expected)
        {
            Assert.Equal(expected, Utils.getPxThicknessByDpi(dpi));
        }

        [Fact]
        public void KToRgb_ZeroIsWhite_OneIsBlack()
        {
            MagickColor white = Utils.KToRgb(0f);
            MagickColor black = Utils.KToRgb(1f);

            Assert.Equal(Quantum.Max, white.R);
            Assert.Equal(Quantum.Max, white.G);
            Assert.Equal(Quantum.Max, white.B);

            Assert.Equal(0, black.R);
            Assert.Equal(0, black.G);
            Assert.Equal(0, black.B);
        }
    }
}
