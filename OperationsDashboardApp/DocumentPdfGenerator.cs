using System;
using System.IO;
using System.Collections.Generic;
using iText.Kernel.Pdf;
using iText.IO.Image;
using iText.Layout;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

// Alias to avoid PdfDocument conflicts
using iTextPdfDocument = iText.Kernel.Pdf.PdfDocument;

public static class DocumentPdfGenerator
{
    private static string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "documents_log.txt");

    private static void Log(string message)
    {
        File.AppendAllText(logFile, $"[{DateTime.Now}] {message}{Environment.NewLine}");
    }

    public static string GenerateDocumentsPdf(IEnumerable<string> filePaths, string outputPath)
    {
        var tempFiles = new List<string>();
        Log("=== Starting Documents PDF Generation ===");

        foreach (var path in filePaths)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Log($"Skipped: no file at {path}");
                continue;
            }

            string convertedPdf = Path.GetTempFileName() + ".pdf";
            string ext = Path.GetExtension(path).ToLowerInvariant();

            try
            {
                if (ext == ".pdf")
                {
                    tempFiles.Add(path);
                    Log($"Added PDF directly: {path}");
                }
                else if (ext == ".docx" || ext == ".doc")
                {
                    ConvertWordToPdf(path, convertedPdf);
                    tempFiles.Add(convertedPdf);
                    Log($"Converted Word -> PDF: {path}");
                }
                else if (ext == ".xlsx")
                {
                    ConvertExcelToPdf(path, convertedPdf);
                    tempFiles.Add(convertedPdf);
                    Log($"Converted Excel -> PDF: {path}");
                }
                else if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                {
                    ConvertImageToPdf(path, convertedPdf);
                    tempFiles.Add(convertedPdf);
                    Log($"Converted Image -> PDF: {path}");
                }
                else
                {
                    Log($"Skipped unsupported file type: {ext}");
                }
            }
            catch (Exception ex)
            {
                Log($"[ERROR] Converting {path} failed: {ex.Message}");
            }
        }

        // --- Merge all PDFs ---
        using (var finalWriter = new PdfWriter(outputPath))
        using (var finalPdf = new iTextPdfDocument(finalWriter))
        {
            foreach (var file in tempFiles)
            {
                using (var srcPdf = new iTextPdfDocument(new PdfReader(file)))
                {
                    srcPdf.CopyPagesTo(1, srcPdf.GetNumberOfPages(), finalPdf);
                }
                Log($"Merged {file} into final PDF.");
            }
        }

        Log($"=== Documents PDF complete: {outputPath} ===");
        return outputPath;
    }

    // --- Conversion Helpers ---
    private static void ConvertWordToPdf(string inputPath, string outputPath)
    {
        try
        {
            Type wordType = Type.GetTypeFromProgID("Word.Application");
            dynamic wordApp = Activator.CreateInstance(wordType);

            wordApp.Visible = false;
            wordApp.DisplayAlerts = 0;

            dynamic doc = wordApp.Documents.Open(inputPath, ReadOnly: true, Visible: false);
            doc.ExportAsFixedFormat(outputPath, 17); // 17 = wdExportFormatPDF
            doc.Close(false);
            wordApp.Quit();
        }
        catch (Exception ex)
        {
            Log($"[ERROR] Word conversion failed: {ex.Message}");
        }
    }

    private static void ConvertExcelToPdf(string inputPath, string outputPath)
    {
        using (var writer = new PdfWriter(outputPath))
        using (var pdf = new iTextPdfDocument(writer))
        using (var doc = new Document(pdf))
        using (var excelDoc = SpreadsheetDocument.Open(inputPath, false))
        {
            var sheets = excelDoc.WorkbookPart?.Workbook?.Sheets;
            if (sheets == null)
            {
                doc.Add(new iText.Layout.Element.Paragraph("[Empty Excel document]"));
                return;
            }

            foreach (Sheet sheet in sheets)
            {
                var wsPart = (WorksheetPart)excelDoc.WorkbookPart.GetPartById(sheet.Id);
                var rows = wsPart.Worksheet.Descendants<Row>();
                foreach (Row row in rows)
                {
                    var cells = new List<string>();
                    foreach (Cell cell in row.Descendants<Cell>())
                    {
                        cells.Add(cell.InnerText);
                    }
                    doc.Add(new iText.Layout.Element.Paragraph(string.Join(" | ", cells)));
                }
            }
        }
    }

    private static void ConvertImageToPdf(string inputPath, string outputPath)
    {
        using (var writer = new PdfWriter(outputPath))
        using (var pdf = new iTextPdfDocument(writer))
        using (var doc = new Document(pdf))
        {
            var imgData = ImageDataFactory.Create(inputPath);
            var img = new iText.Layout.Element.Image(imgData).SetAutoScale(true);
            doc.Add(img);
        }
    }
}
