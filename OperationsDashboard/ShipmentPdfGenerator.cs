using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using OperationsPortal.Models;

// iText namespaces
using iText.Kernel.Pdf;
using iText.Layout.Properties;
using iText.IO.Image;

// OpenXML for Excel
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

// Aliases to avoid PdfDocument conflicts
using iTextPdfDocument = iText.Kernel.Pdf.PdfDocument;

public static class ShipmentPdfGenerator
{
    private static string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shipment_log.txt");

    private static void Log(string message)
    {
        File.AppendAllText(logFile, $"[{DateTime.Now}] {message}{Environment.NewLine}");
    }

    public static void GenerateShipmentPdf(Collection shipment, string outputPath)
    {
        // Run the whole generator off the UI thread
        Task.Run(() =>
        {
            var tempFiles = new List<string>();
            Log("=== Starting Shipment PDF Generation ===");

            // --- FRONT COVER PDF ---
            string frontCoverPdf = Path.GetTempFileName() + ".pdf";
            using (var writer = new PdfWriter(frontCoverPdf))
            using (var pdf = new iTextPdfDocument(writer))
            using (var doc = new iText.Layout.Document(pdf))
            {
                doc.Add(new iText.Layout.Element.Paragraph("Shipment Collection Report")
                    .SetFontSize(20)
                    .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                doc.Add(new iText.Layout.Element.Paragraph($"Shipment Reference: {shipment.ShipmentReference}"));
                doc.Add(new iText.Layout.Element.Paragraph($"File Reference: {shipment.FileRef}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Waybill Number: {shipment.WaybillNumber}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Service: {shipment.Service}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Delivery Date: {shipment.DeliveryDate}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Delivery Time: {shipment.DeliveryTime}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Person: {shipment.Person}"));
                doc.Add(new iText.Layout.Element.Paragraph($"Updates: {shipment.ShipmentUpdate}"));
            }
            tempFiles.Add(frontCoverPdf);
            Log("Front cover created.");

            // --- FIXED ORDER DOCUMENTS ---
            var orderedDocs = new List<(string label, string path)>
            {
                ("MAWB", shipment.MAWBPath),
                ("HAWB", shipment.HAWBPath),
                ("DGD", shipment.DGDPath),
                ("Commercial Invoice", shipment.CommercialInvoicePath),
                ("Customs Release", shipment.CustomsReleasePath),
                ("SAD Documents", shipment.SADPath),
                ("Other Docs", shipment.OtherDocsPath)
            };

            foreach (var (label, path) in orderedDocs)
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    Log($"Skipped {label}: no file.");
                    continue;
                }

                string convertedPdf = Path.GetTempFileName() + ".pdf";
                string ext = Path.GetExtension(path).ToLowerInvariant();

                try
                {
                    if (ext == ".pdf")
                    {
                        tempFiles.Add(path);
                        Log($"Added {label} PDF directly.");
                    }
                    else if (ext == ".docx" || ext == ".doc")
                    {
                        ConvertWordToPdf(path, convertedPdf);
                        if (File.Exists(convertedPdf))
                        {
                            tempFiles.Add(convertedPdf);
                            Log($"Converted {label} Word -> PDF.");
                        }
                        else
                        {
                            Log($"[ERROR] {label} Word conversion failed, no PDF created.");
                        }
                    }
                    else if (ext == ".xlsx")
                    {
                        ConvertExcelToPdf(path, convertedPdf);
                        tempFiles.Add(convertedPdf);
                        Log($"Converted {label} Excel -> PDF.");
                    }
                    else if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        ConvertImageToPdf(path, convertedPdf);
                        tempFiles.Add(convertedPdf);
                        Log($"Converted {label} Image -> PDF.");
                    }
                    else
                    {
                        Log($"Skipped {label}: unsupported file type {ext}");
                    }
                }
                catch (Exception ex)
                {
                    Log($"[ERROR] Converting {label} failed: {ex.Message}");
                }
            }

            // --- BACK COVER PDF ---
            string backCoverPdf = Path.GetTempFileName() + ".pdf";
            using (var writer = new PdfWriter(backCoverPdf))
            using (var pdf = new iTextPdfDocument(writer))
            using (var doc = new iText.Layout.Document(pdf))
            {
                doc.Add(new iText.Layout.Element.Paragraph("Costs Summary")
                    .SetFontSize(20)
                    .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                doc.Add(new iText.Layout.Element.Paragraph("(To be added later)"));
            }
            tempFiles.Add(backCoverPdf);
            Log("Back cover created.");

            // --- CONCATENATE ALL PDFs ---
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

            Log($"=== Shipment PDF complete: {outputPath} ===");
        });
    }

    // --- Conversion Helpers ---
    private static void ConvertWordToPdf(string inputPath, string outputPath)
    {
        try
        {
            Type wordType = Type.GetTypeFromProgID("Word.Application");
            dynamic wordApp = Activator.CreateInstance(wordType);

            wordApp.Visible = false;
            wordApp.DisplayAlerts = 0; // wdAlertsNone

            dynamic doc = wordApp.Documents.Open(inputPath, ReadOnly: true, Visible: false);

            // 17 = wdExportFormatPDF
            doc.ExportAsFixedFormat(outputPath, 17);

            doc.Close(false);
            wordApp.Quit();
        }
        catch (Exception ex)
        {
            Log($"[ERROR] DOCX conversion failed: {ex.Message}");
        }
    }

    private static void ConvertExcelToPdf(string inputPath, string outputPath)
    {
        using (var writer = new PdfWriter(outputPath))
        using (var pdf = new iTextPdfDocument(writer))
        using (var doc = new iText.Layout.Document(pdf))
        using (var excelDoc = SpreadsheetDocument.Open(inputPath, false))
        {
            var sheets = excelDoc.WorkbookPart?.Workbook?.Sheets;
            if (sheets == null)
            {
                doc.Add(new iText.Layout.Element.Paragraph("[Empty Excel document]"));
                Log($"Excel {inputPath} was empty.");
                return;
            }

            foreach (DocumentFormat.OpenXml.Spreadsheet.Sheet sheet in sheets)
            {
                var wsPart = (WorksheetPart)excelDoc.WorkbookPart.GetPartById(sheet.Id);
                var rows = wsPart.Worksheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>();
                foreach (DocumentFormat.OpenXml.Spreadsheet.Row row in rows)
                {
                    var cells = new List<string>();
                    foreach (DocumentFormat.OpenXml.Spreadsheet.Cell cell in row.Descendants<DocumentFormat.OpenXml.Spreadsheet.Cell>())
                    {
                        cells.Add(cell.InnerText);
                    }
                    doc.Add(new iText.Layout.Element.Paragraph(string.Join(" | ", cells)));
                }
            }
            Log($"Excel {inputPath} converted to PDF {outputPath}");
        }
    }

    private static void ConvertImageToPdf(string inputPath, string outputPath)
    {
        using (var writer = new PdfWriter(outputPath))
        using (var pdf = new iTextPdfDocument(writer))
        using (var doc = new iText.Layout.Document(pdf))
        {
            var imgData = iText.IO.Image.ImageDataFactory.Create(inputPath);
            var img = new iText.Layout.Element.Image(imgData).SetAutoScale(true);
            doc.Add(img);
        }
        Log($"Image {inputPath} converted to PDF {outputPath}");
    }
}
