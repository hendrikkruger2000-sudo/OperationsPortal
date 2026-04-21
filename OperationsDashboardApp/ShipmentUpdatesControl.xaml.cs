using Microsoft.EntityFrameworkCore;
using Microsoft.Office.Interop.Word;
using OperationsPortal.Models; // <-- your EF models namespace
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OperationsDashboardApp
{
    public partial class ShipmentUpdatesControl : System.Windows.Controls.UserControl
    {
        private readonly string _username;
        private readonly DbContextOptions<AppDbContext> _options;

        public ShipmentUpdatesControl(DbContextOptions<AppDbContext> options, string username)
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
                var data = db.Collections.Include(c => c.Pieces)
                                         .Where(u => u.AllocatedTo == _username)
                                         .ToList();

                var gridData = data.Select(c => new
                {
                    c.Id,
                    c.ShipmentReference,
                    TotalPieces = c.Pieces.Sum(p => p.Quantity),
                    TotalWeight = c.Pieces.Sum(p => p.Weight * p.Quantity),
                    UpdateDate = c.LastUpdated ?? c.CollectionDate,
                    Notes = c.ShipperNotes,
                    Status = c.ShipmentUpdate
                }).ToList();

                dgvUpdates.ItemsSource = gridData;
            }
        }

        private void BtnUpdate_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("BtnUpdate_Click fired");

            if (dgvUpdates.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Please select a shipment first.",
                    "Update Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            dynamic selected = dgvUpdates.SelectedItem;
            int id = selected.Id;

            using (var db = new AppDbContext(_options))
            {
                var shipment = db.Collections.Include(c => c.Pieces)
                                             .FirstOrDefault(s => s.Id == id);

                if (shipment != null)
                {
                    var detailControl = new ShipmentUpdateDetailControl(_options, shipment, _username)
                    {
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                        VerticalAlignment = System.Windows.VerticalAlignment.Stretch
                    };

                    // ✅ Replace the current control’s content directly
                    this.Content = detailControl;
                }
            }
        }
    }
}
