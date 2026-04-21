using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System.Windows; // WPF
using System.Windows.Controls; // WPF controls
using System.Windows.Forms; // WinForms PdfViewer
using System.Windows.Forms.Integration; // WindowsFormsHost
using PdfiumViewer;

namespace OperationsDashboardApp
{
    public partial class FilesControl : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private PdfViewer _pdfViewer;

        public FilesControl(DbContextOptions<AppDbContext> options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options), "DbContextOptions was null in FilesControl constructor");

            if (!options.Extensions.Any())
                throw new InvalidOperationException("DbContextOptions has no provider configured in FilesControl");

            InitializeComponent();
            _options = options;
            LoadShipments();

            // Initialize PdfiumViewer explicitly as WinForms control
            _pdfViewer = new PdfViewer { Dock = DockStyle.Fill };
            pdfHost.Child = _pdfViewer;
        }

        private void LoadShipments()
        {
            using (var db = new AppDbContext(_options))
            {
                dgvShipments.ItemsSource = db.Collections.ToList();
            }
        }

        private void ViewPdf_Click(object sender, RoutedEventArgs e)
        {
            var shipment = (sender as System.Windows.Controls.Button)?.DataContext as Collection;
            if (shipment == null) return;

            var docsDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "wwwroot", "documents");
            Directory.CreateDirectory(docsDir);

            var outputPath = Path.Combine(docsDir, $"Shipment_{shipment.ShipmentReference}.pdf");

            // Regenerate the PDF file
            ShipmentPdfGenerator.GenerateShipmentPdf(shipment, outputPath);

            if (File.Exists(outputPath))
            {
                // ✅ Load into memory stream so file is not locked
                using (var fs = new FileStream(outputPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    var ms = new MemoryStream();
                    fs.CopyTo(ms);
                    ms.Position = 0;

                    _pdfViewer.Document?.Dispose();
                    _pdfViewer.Document = PdfDocument.Load(ms);
                }

                gridList.Visibility = Visibility.Collapsed;
                gridPdf.Visibility = Visibility.Visible;
            }
            else
            {
                System.Windows.MessageBox.Show($"PDF not found: {outputPath}",
                                               "Error",
                                               MessageBoxButton.OK,
                                               MessageBoxImage.Error);
            }
        }



        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Hide PDF, show list again
            gridPdf.Visibility = Visibility.Collapsed;
            gridList.Visibility = Visibility.Visible;
        }
    }
}
