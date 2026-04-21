using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OperationsDashboard
{
    public class JobBookControl : UserControl
    {
        private Label lblTitle;
        private DataGridView dgvJobBook;
        private readonly DbContextOptions<AppDbContext> _options;

        public JobBookControl(DbContextOptions<AppDbContext> options)
        {
            _options = options;
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            Dock = DockStyle.Fill;

            // Title
            lblTitle = new Label
            {
                Text = "Job Book",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10)
            };
            DashboardStyles.StyleHeaderLabel(lblTitle);

            // Grid
            dgvJobBook = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            DashboardStyles.StyleGrid(dgvJobBook);

            // Define columns
            dgvJobBook.AutoGenerateColumns = false;
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentReference", HeaderText = "Reference Number" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FileRef", HeaderText = "File Reference Number" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AllocatedTo", HeaderText = "Username" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionCompanyName", HeaderText = "Client Name" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionCountry", HeaderText = "Origin" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeliveryCountry", HeaderText = "Destination" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentType", HeaderText = "Type" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Service", HeaderText = "Service" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionDate", HeaderText = "Collection Date", DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" } });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeliveryDate", HeaderText = "Delivery Date", DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" } });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeliveryTime", HeaderText = "Delivery Time" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Person", HeaderText = "Person" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "WaybillNumber", HeaderText = "Waybill Number" });
            dgvJobBook.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceNumber", HeaderText = "Invoice Number" });

            // Layout
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(dgvJobBook, 0, 1);

            Controls.Add(layout);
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
                        c.Service,          // ensure this property exists in your model
                        c.CollectionDate,
                        c.DeliveryDate,
                        c.DeliveryTime,
                        c.Person,
                        c.WaybillNumber,
                        c.InvoiceNumber
                    })
                    .ToList();

                dgvJobBook.DataSource = data;
            }
        }
    }
}
