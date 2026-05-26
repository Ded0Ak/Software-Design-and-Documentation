using System;
using System.IO;
using Xunit;
using HardwareStore.Services;

namespace HardwareStore.Tests
{
    public class ReceiptExporterTests : IDisposable
    {
        private readonly string _testFilePath = "test_receipt.txt";

        public void Dispose()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Fact]
        public void ExportReceipt_ShouldCreateFileWithCorrectContent_WhenPathIsValid()
        {
            var exporter = new ReceiptExporter();
            var expectedContent = "Order ID: 1234\nTotal: 24700 UAH";

            exporter.ExportReceipt(_testFilePath, expectedContent);

            Assert.True(File.Exists(_testFilePath));
            var actualContent = File.ReadAllText(_testFilePath);
            Assert.Equal(expectedContent, actualContent);
        }

        [Fact]
        public void ExportReceipt_ShouldThrowArgumentException_WhenPathIsEmpty()
        {
            var exporter = new ReceiptExporter();
            var content = "Order ID: 1234";
            var emptyPath = "";

            var exception = Assert.Throws<ArgumentException>(() =>
                exporter.ExportReceipt(emptyPath, content)
            );

            Assert.Contains("filePath", exception.ParamName);
        }
    }
}