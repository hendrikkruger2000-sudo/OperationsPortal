using System.Linq;
using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;

namespace OperationsDashboardApp
{
    public partial class JobBookControl : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public JobBookControl(DbContextOptions<AppDbContext> options)
        {
            InitializeComponent();
            _options = options;
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext(_options))
            {
                var data = db.Collections
                    .Select(c => new
                    {
                        c.ShipmentReference,
                        c.FileRef,
                        c.AllocatedTo,
                        c.CollectionCompanyName,
                        c.CollectionCountry,
                        c.DeliveryCountry,
                        c.ShipmentType,
                        c.Service,
                        c.CollectionDate,
                        c.DeliveryDate,
                        c.DeliveryTime,
                        c.Person,
                        c.WaybillNumber,
                        c.InvoiceNumber
                    })
                    .ToList();

                dgvJobBook.ItemsSource = data;
            }
        }
    }
}
