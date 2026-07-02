using System.Windows;
using OperationsPortal.Models;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace OperationsDashboardApp
{
    public partial class QuoteDetailsWindow : Window
    {
        private Quote _quote;

        public QuoteDetailsWindow(Quote quote)
        {
            InitializeComponent();
            _quote = quote;
            DataContext = _quote;
        }

        private void SaveRates_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.MessageBox.Show("SaveRates_Click fired!");

            try
            {
                // 🔹 Force PDF generation first
                string rootFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                string quotesFolder = Path.Combine(rootFolder, "wwwroot", "quotes");

                if (!Directory.Exists(quotesFolder))
                    Directory.CreateDirectory(quotesFolder);

                string pdfPath = Path.Combine(quotesFolder, "Quote_Test.pdf");

                // 🔹 Inline PDF generation
                using (var writer = new PdfWriter(pdfPath))
                using (var pdf = new PdfDocument(writer))
                {
                    var doc = new Document(pdf);
                    doc.Add(new Paragraph("HELLO WORLD PDF TEST"));
                }

                System.Windows.MessageBox.Show($"PDF generated at: {pdfPath}", "Success");
            }
            catch (Exception ex)
            {
                // 🔹 Show any error that occurs
                System.Windows.MessageBox.Show($"PDF generation failed: {ex.Message}", "Error");
            }

            // 🔹 Then do DB stuff
            using (var db = new AppDbContext())
            {
                var existing = db.Quotes.Find(_quote.Id);
                if (existing != null)
                {
                    // update fields...
                    db.SaveChanges();
                }
                else
                {
                    System.Windows.MessageBox.Show("No quote found in database for this ID!");
                }
            }

            System.Windows.MessageBox.Show("Rates saved successfully!", "Success");
            Close();
        }
    }
}
