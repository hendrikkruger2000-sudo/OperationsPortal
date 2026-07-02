using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Forms;
using iText.Forms.Fields;
using iText.Kernel.Pdf.Action;
using PdfiumViewer;
using System.Windows.Forms; // PdfViewer
using System.Windows.Forms.Integration; // WindowsFormsHost

// Aliases to avoid ambiguity
using iTextPdfDocument = iText.Kernel.Pdf.PdfDocument;
using PdfiumPdfDocument = PdfiumViewer.PdfDocument;

namespace OperationsDashboardApp
{
    public partial class QuoteRequests : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private Quote _selectedQuote;
        private PdfViewer _pdfViewer;

        public QuoteRequests(DbContextOptions<AppDbContext> options)
        {
            InitializeComponent();
            _options = options;
            LoadQuotes();

            // Initialize PdfiumViewer for inline PDF display
            _pdfViewer = new PdfViewer { Dock = DockStyle.Fill };
            quotePdfHost.Child = _pdfViewer;
        }

        // Load all quotes for the grid
        private void LoadQuotes()
        {
            using (var db = new AppDbContext(_options))
            {
                var quotes = db.Quotes
                    .Select(q => new QuoteDto
                    {
                        Id = q.Id,
                        QuoteNumber = q.QuoteNumber,
                        CollectionCompanyName = q.CollectionCompanyName,
                        CollectionCity = q.CollectionCity,
                        DeliveryCity = q.DeliveryCity,
                        ShipmentType = q.ShipmentType,
                        IncoTerm = q.IncoTerm,
                        CollectionDate = q.CollectionDate,
                        AirFreightRate = q.AirFreightRate,
                        RoadFreightRate = q.RoadFreightRate,
                        SeaFreightRate = q.SeaFreightRate,
                        CustomsClearanceRate = q.CustomsClearanceRate,
                        DeliveryRate = q.DeliveryRate,
                        CollectionRate = q.CollectionRate,
                        FuelSurcharge = q.FuelSurcharge,
                        CustomsVATs = q.CustomsVATs,
                        CustomsDuties = q.CustomsDuties,
                        Insurance = q.Insurance,
                        Packaging = q.Packaging,
                        DGDeclaration = q.DGDeclaration
                    })
                    .ToList();

                QuotesGrid.ItemsSource = quotes;
            }
        }

        // View Documents (MSDS + Commercial Invoice)
        private void ViewDocuments_Click(object sender, RoutedEventArgs e)
        {
            if (QuotesGrid.SelectedItem is QuoteDto selected)
            {
                using (var db = new AppDbContext(_options))
                {
                    var quote = db.Quotes.FirstOrDefault(q => q.Id == selected.Id);
                    if (quote == null) return;

                    var files = new List<string>();

                    // Force correct root folder to the OperationsPortal project
                    string rootFolder = Path.GetFullPath(
                        @"C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal"
                    );
                    string uploadsFolder = Path.Combine(rootFolder, "wwwroot");

                    // Debug: show resolved root and raw DB values
                    System.Windows.MessageBox.Show(
                        $"RootFolder: {rootFolder}\nUploadsFolder: {uploadsFolder}\n" +
                        $"MSDSPath (raw): {quote.MSDSPath}\nInvoicePath (raw): {quote.CommercialInvoicePath}",
                        "Debug Paths");

                    // MSDS
                    if (!string.IsNullOrWhiteSpace(quote.MSDSPath))
                    {
                        string msdsFullPath = Path.Combine(uploadsFolder, quote.MSDSPath.TrimStart('/').Replace("/", "\\"));
                        bool exists = File.Exists(msdsFullPath);
                        System.Windows.MessageBox.Show($"Checking MSDS: {msdsFullPath}\nExists: {exists}", "Debug MSDS");
                        if (exists) files.Add(msdsFullPath);
                    }

                    // Invoice
                    if (!string.IsNullOrWhiteSpace(quote.CommercialInvoicePath))
                    {
                        string invoiceFullPath = Path.Combine(uploadsFolder, quote.CommercialInvoicePath.TrimStart('/').Replace("/", "\\"));
                        bool exists = File.Exists(invoiceFullPath);
                        System.Windows.MessageBox.Show($"Checking Invoice: {invoiceFullPath}\nExists: {exists}", "Debug Invoice");
                        if (exists) files.Add(invoiceFullPath);
                    }

                    if (files.Count == 0)
                    {
                        System.Windows.MessageBox.Show("No documents uploaded for this quote.",
                                                       "Info",
                                                       MessageBoxButton.OK,
                                                       MessageBoxImage.Information);
                        return;
                    }

                    string quotesFolder = Path.Combine(uploadsFolder, "quotes");
                    Directory.CreateDirectory(quotesFolder);

                    string outputPath = Path.Combine(quotesFolder, $"QuoteDocs_{quote.QuoteNumber}.pdf");
                    DocumentPdfGenerator.GenerateDocumentsPdf(files, outputPath);

                    LoadPdfInline(outputPath);
                }
            }
        }


        // View Quote PDF
        private void ViewQuote_Click(object sender, RoutedEventArgs e)
        {
            if (QuotesGrid.SelectedItem is QuoteDto selected)
            {
                // Use the same root resolution as ConfirmRates_Click
                string rootFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                string pdfPath = Path.Combine(rootFolder, "wwwroot", "quotes", $"Quote_{selected.QuoteNumber}.pdf");

                if (!File.Exists(pdfPath))
                {
                    System.Windows.MessageBox.Show("Quote PDF not found. Please generate it first.",
                                                   "Error",
                                                   MessageBoxButton.OK,
                                                   MessageBoxImage.Error);
                    return;
                }

                // Load into inline viewer
                using (var fs = new FileStream(pdfPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    var ms = new MemoryStream();
                    fs.CopyTo(ms);
                    ms.Position = 0;

                    _pdfViewer.Document?.Dispose();
                    _pdfViewer.Document = PdfiumPdfDocument.Load(ms);
                }

                QuotesGrid.Visibility = Visibility.Collapsed;
                gridQuotePdf.Visibility = Visibility.Visible;
            }
        }


        // Helper to load PDF inline
        private void LoadPdfInline(string pdfPath)
        {
            using (var fs = new FileStream(pdfPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;

                _pdfViewer.Document?.Dispose();
                _pdfViewer.Document = PdfiumPdfDocument.Load(ms);
            }

            QuotesGrid.Visibility = Visibility.Collapsed;
            gridQuotePdf.Visibility = Visibility.Visible;
        }

        // Back button handler
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            gridQuotePdf.Visibility = Visibility.Collapsed;
            QuotesGrid.Visibility = Visibility.Visible;
        }

        // Double-click handler: show details inline
        private void QuotesGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (QuotesGrid.SelectedItem is QuoteDto selected)
            {
                using (var db = new AppDbContext(_options))
                {
                    _selectedQuote = db.Quotes
                        .Include(q => q.Pieces)
                        .FirstOrDefault(q => q.Id == selected.Id);

                    if (_selectedQuote != null)
                    {
                        DetailsPanel.DataContext = new { SelectedQuote = _selectedQuote };
                        QuotesGrid.Visibility = Visibility.Collapsed;
                        DetailsPanel.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        // Confirm button: save rates and generate PDF
        private void ConfirmRates_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedQuote == null) return;

            using (var db = new AppDbContext(_options))
            {
                db.Update(_selectedQuote);
                db.SaveChanges();

                try
                {
                    string rootFolder = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                    string quotesFolder = System.IO.Path.Combine(rootFolder, "wwwroot", "quotes");

                    if (!Directory.Exists(quotesFolder))
                        Directory.CreateDirectory(quotesFolder);

                    string pdfPath = System.IO.Path.Combine(quotesFolder, $"Quote_{_selectedQuote.QuoteNumber}.pdf");

                    using (var writer = new PdfWriter(pdfPath))
                    using (var pdf = new iTextPdfDocument(writer))
                    {
                        var doc = new Document(pdf);

                        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                        var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                        doc.Add(new Paragraph($"Quote #{_selectedQuote.QuoteNumber}")
                            .SetFont(boldFont)
                            .SetFontSize(18)
                            .SetFontColor(ColorConstants.BLUE)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                        doc.Add(new Paragraph($"Collection: {_selectedQuote.CollectionCompanyName}, {_selectedQuote.CollectionCity}")
                            .SetFont(boldFont).SetFontSize(12).SetFontColor(ColorConstants.DARK_GRAY));
                        doc.Add(new Paragraph($"Delivery: {_selectedQuote.DeliveryCity}")
                            .SetFont(boldFont).SetFontSize(12).SetFontColor(ColorConstants.DARK_GRAY));
                        doc.Add(new Paragraph($"Shipment Type: {_selectedQuote.ShipmentType} | Incoterm: {_selectedQuote.IncoTerm}")
                            .SetFont(boldFont).SetFontSize(12).SetFontColor(ColorConstants.DARK_GRAY));
                        doc.Add(new Paragraph($"Collection Date: {_selectedQuote.CollectionDate:dd MMM yyyy}")
                            .SetFont(boldFont).SetFontSize(12).SetFontColor(ColorConstants.DARK_GRAY));

                        doc.Add(new Paragraph("\nRates")
                            .SetFont(boldFont).SetFontSize(16).SetFontColor(ColorConstants.BLUE));

                        var table = new Table(2).UseAllAvailableWidth();
                        AddRateRow(table, "Air Freight", _selectedQuote.AirFreightRate, boldFont, normalFont);
                        AddRateRow(table, "Road Freight", _selectedQuote.RoadFreightRate, boldFont, normalFont);
                        AddRateRow(table, "Sea Freight", _selectedQuote.SeaFreightRate, boldFont, normalFont);
                        AddRateRow(table, "Customs Clearance", _selectedQuote.CustomsClearanceRate, boldFont, normalFont);
                        AddRateRow(table, "Delivery", _selectedQuote.DeliveryRate, boldFont, normalFont);
                        AddRateRow(table, "Collection", _selectedQuote.CollectionRate, boldFont, normalFont);
                        AddRateRow(table, "Fuel Surcharge", _selectedQuote.FuelSurcharge, boldFont, normalFont);
                        AddRateRow(table, "Customs VATs", _selectedQuote.CustomsVATs, boldFont, normalFont);
                        AddRateRow(table, "Customs Duties", _selectedQuote.CustomsDuties, boldFont, normalFont);
                        AddRateRow(table, "Insurance", _selectedQuote.Insurance, boldFont, normalFont);
                        AddRateRow(table, "Packaging", _selectedQuote.Packaging, boldFont, normalFont);
                        AddRateRow(table, "DG Declaration", _selectedQuote.DGDeclaration, boldFont, normalFont);

                        doc.Add(table);

                        // Interactive Accept button
                        var form = PdfAcroForm.GetAcroForm(pdf, true);
                        var rect = new iText.Kernel.Geom.Rectangle(200, 100, 200, 40);

                        var button = new PushButtonFormFieldBuilder(pdf, "acceptButton")
                            .SetWidgetRectangle(rect)
                            .SetCaption("ACCEPT QUOTE")
                            .CreatePushButton();

                        form.AddField(button);

                        form.GetField("acceptButton")
                            .SetAdditionalAction(PdfName.D,
                                PdfAction.CreateJavaScript("app.alert('Quote Accepted!');"));

                        doc.Close();
                    }

                    System.Windows.MessageBox.Show($"PDF generated at: {pdfPath}", "Success");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"PDF generation failed: {ex.Message}", "Error");
                }
            }

            System.Windows.MessageBox.Show("Rates saved successfully!", "Success");
            DetailsPanel.Visibility = Visibility.Collapsed;
            QuotesGrid.Visibility = Visibility.Visible;
            _selectedQuote = null;
            LoadQuotes();
        }

        // Cancel button
        private void CancelRates_Click(object sender, RoutedEventArgs e)
        {
            DetailsPanel.Visibility = Visibility.Collapsed;
            QuotesGrid.Visibility = Visibility.Visible;
            _selectedQuote = null;
        }

        // Helper to safely parse decimals
        private decimal? ParseDecimal(string input)
        {
            if (decimal.TryParse(input, out var result))
                return result;
            return null;
        }

        // Helper to add rows to the PDF table
        private void AddRateRow(Table table, string label, decimal? value, PdfFont boldFont, PdfFont normalFont)
        {
            table.AddCell(new Cell().Add(
                new Paragraph(label)
                    .SetFont(boldFont)
                    .SetFontSize(11)
                    .SetFontColor(ColorConstants.DARK_GRAY)));

            table.AddCell(new Cell().Add(
                new Paragraph(value.HasValue ? $"{value:C}" : "-")
                    .SetFont(normalFont)
                    .SetFontSize(11)));
        }
    }

    // DTO for grid binding
    public class QuoteDto
    {
        public int Id { get; set; }
        public string QuoteNumber { get; set; }
        public string CollectionCompanyName { get; set; }
        public string CollectionCity { get; set; }
        public string DeliveryCity { get; set; }
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }

        public decimal? AirFreightRate { get; set; }
        public decimal? RoadFreightRate { get; set; }
        public decimal? SeaFreightRate { get; set; }
        public decimal? CustomsClearanceRate { get; set; }
        public decimal? DeliveryRate { get; set; }
        public decimal? CollectionRate { get; set; }
        public decimal? FuelSurcharge { get; set; }
        public decimal? CustomsVATs { get; set; }
        public decimal? CustomsDuties { get; set; }
        public decimal? Insurance { get; set; }
        public decimal? Packaging { get; set; }
        public decimal? DGDeclaration { get; set; }

        // Optional: paths for uploaded docs
        public string MSDSPath { get; set; }
        public string CommercialInvoicePath { get; set; }
    }
}
