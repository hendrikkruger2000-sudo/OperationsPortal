using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OperationsDashboardApp
{
    public partial class ActiveShipmentsControl : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private readonly string _username;

        public ActiveShipmentsControl(DbContextOptions<AppDbContext> options, string username)
        {
            InitializeComponent();
            _options = options;
            _username = username;
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext(_options))
            {
                var data = db.Collections
                             .Where(c => c.ShipmentUpdate == "Collected")
                             .Select(c => new
                             {
                                 c.ShipmentReference,
                                 c.CollectionCompanyName,
                                 c.DeliveryCountry,
                                 c.ShipmentType,
                                 c.IncoTerm,
                                 c.CollectionDate,
                                 c.ShipmentUpdate
                             })
                             .ToList();

                dgvShipments.ItemsSource = data;
            }
        }

        private void BtnAllocate_Click(object sender, RoutedEventArgs e)
        {
            if (dgvShipments.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Please select a shipment first.",
                    "Allocation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            dynamic selected = dgvShipments.SelectedItem;
            string reference = selected.ShipmentReference;

            using (var db = new AppDbContext(_options))
            {
                var shipment = db.Collections.FirstOrDefault(c => c.ShipmentReference == reference);
                if (shipment != null)
                {
                    shipment.ShipmentUpdate = "Allocated";
                    shipment.AllocatedTo = _username;

                    // Generate PDF (if you have a generator class)
                    ShipmentPdfGenerator.GenerateShipmentPdf(shipment, $"Shipment_{shipment.Id}.pdf");

                    db.SaveChanges();

                    System.Windows.MessageBox.Show($"Shipment {reference} allocated to {_username}.",
                        "Allocation Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }

            LoadData(); // refresh grid
        }
    }
}
