using System;
using System.IO;

namespace HardwareStore.Services
{
    public class ReceiptExporter
    {
        public void ExportReceipt(string filePath, string receiptContent)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

            File.WriteAllText(filePath, receiptContent);
        }
    }
}