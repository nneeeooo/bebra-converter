using System;
using System.IO;
using Xunit;

namespace bebra_app.Tests
{
    public class OutputPathTests : IDisposable
    {
        private readonly string _tempDir;

        public OutputPathTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "bebra-path-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Fact]
        public void BuildOutputPath_AppendsDimensionsAndCount()
        {
            string input = Path.Combine(_tempDir, "flyer.png");
            string result = Form1.BuildOutputPath(input, 100, 200, count: 5, createFolder: false, extension: ".tif");

            Assert.Equal(Path.Combine(_tempDir, "flyer_100x200_5sht.tif"), result);
        }

        [Fact]
        public void BuildOutputPath_CreateFolder_CreatesDrukSubfolder()
        {
            string input = Path.Combine(_tempDir, "flyer.png");
            string result = Form1.BuildOutputPath(input, 50, 90, count: 1, createFolder: true, extension: ".tif");

            Assert.Equal(Path.Combine(_tempDir, "druk", "flyer_50x90.tif"), result);
            Assert.True(Directory.Exists(Path.Combine(_tempDir, "druk")));
        }

        [Theory]
        [InlineData("poster_100x200.tif", "print_poster_100x200.tif")]
        [InlineData("poster_100х200.tif", "print_poster_100х200.tif")]
        public void BuildOutputPath_ExistingDimensions_NotDuplicated_AddsSinglePrefix(string fileName, string expected)
        {
            string input = Path.Combine(_tempDir, fileName);
            string result = Form1.BuildOutputPath(input, 100, 200, count: 1, createFolder: false, extension: ".tif");

            Assert.Equal(Path.Combine(_tempDir, expected), result);
        }

        [Fact]
        public void BuildOutputPath_RenameOnly_WithDims_NoDuplicatePrefixAndPreservesExtension()
        {
            string input = Path.Combine(_tempDir, "poster_100x200.jpg");
            string result = Form1.BuildOutputPath(input, 100, 200, count: 2, createFolder: false, extension: ".jpg", renameOnly: true);

            Assert.Equal(Path.Combine(_tempDir, "print_poster_100x200_2sht.jpg"), result);
        }

        [Fact]
        public void BuildOutputPath_RenameOnly_AlreadyHasPrintPrefix_DoesNotDuplicate()
        {
            string input = Path.Combine(_tempDir, "print_poster_100x200.jpg");
            string result = Form1.BuildOutputPath(input, 100, 200, count: 1, createFolder: false, extension: ".jpg", renameOnly: true);

            Assert.Equal(Path.Combine(_tempDir, "print_poster_100x200.jpg"), result);
        }

        [Fact]
        public void BuildOutputPath_MultipagePdf_AppendsPageNumber()
        {
            string input = Path.Combine(_tempDir, "book.pdf");
            string result = Form1.BuildOutputPath(input, 210, 297, count: 1, createFolder: false, extension: ".tif", multipagePdf: true, pageNum: 3);

            Assert.Equal(Path.Combine(_tempDir, "book_3_210x297.tif"), result);
        }
    }
}
