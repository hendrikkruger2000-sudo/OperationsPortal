using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using PdfiumViewer;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms; // PdfViewer
using System.Windows.Forms.Integration;

namespace OperationsDashboardApp
{
    public partial class CollectionsControl : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private PdfViewer pdfViewer;

        public CollectionsControl(DbContextOptions<AppDbContext> options)
        {
            InitializeComponent();
            _options = options;
            LoadData();

            // Initialize PdfViewer inside WindowsFormsHost
            pdfViewer = new PdfViewer { Dock = DockStyle.Fill };
            pdfHost.Child = pdfViewer;
        }

        private void LoadData()
        {
            using (var db = new AppDbContext(_options))
            {
                var data = db.Collections
                    .Where(c => c.ShipmentUpdate == "Collection Booked")
                    .Select(c => new CollectionDto
                    {
                        ShipmentReference = c.ShipmentReference,
                        CollectionCompanyName = c.CollectionCompanyName,
                        CollectionCountry = c.CollectionCountry,
                        DeliveryCountry = c.DeliveryCountry,
                        ShipmentType = c.ShipmentType,
                        IncoTerm = c.IncoTerm,
                        CollectionDate = c.CollectionDate,
                        ShipmentUpdate = c.ShipmentUpdate
                    })
                    .ToList();

                dgvCollections.ItemsSource = data;
            }
        }

        private void ViewWaybill_Click(object sender, RoutedEventArgs e)
        {
            if (dgvCollections.SelectedItem is CollectionDto selected)
            {
                string reference = selected.ShipmentReference;
                string waybillPath = $@"C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal\wwwroot\waybills\{reference}.pdf";

                if (System.IO.File.Exists(waybillPath))
                {
                    pdfViewer.Document?.Dispose();
                    pdfViewer.Document = PdfDocument.Load(waybillPath);

                    dgvCollections.Visibility = Visibility.Collapsed;
                    pdfHost.Visibility = Visibility.Visible;
                    btnBack.Visibility = Visibility.Visible;
                }
                else
                {
                    System.Windows.MessageBox.Show($"Waybill file not found: {waybillPath}", "Error");
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            pdfViewer.Document?.Dispose();
            pdfHost.Visibility = Visibility.Collapsed;
            dgvCollections.Visibility = Visibility.Visible;
            btnBack.Visibility = Visibility.Collapsed;
        }
        private void MarkCollected_Click(object sender, RoutedEventArgs e)
        {
            if (dgvCollections.SelectedItem is CollectionDto selected)
            {
                using (var db = new AppDbContext(_options))
                {
                    var shipment = db.Collections.FirstOrDefault(c => c.ShipmentReference == selected.ShipmentReference);
                    if (shipment != null)
                    {
                        shipment.ShipmentUpdate = "Collected"; // update status
                        db.SaveChanges();
                    }
                }

                // Refresh grid
                LoadData();
            }
        }

    }
}
