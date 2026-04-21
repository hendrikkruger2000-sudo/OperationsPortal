using Microsoft.EntityFrameworkCore;
using OperationsDashboard;
using OperationsPortal.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OperationsPortal
{
    public class ActiveShipmentsControl : UserControl
    {
        private Label lblTitle;
        private DataGridView dgvShipments;
        private Button btnAllocate;
        private TableLayoutPanel layout;
        private readonly string _username;
        private readonly DbContextOptions<AppDbContext> _options;

        public ActiveShipmentsControl(DbContextOptions<AppDbContext> options, string username)
        {
            _options = options;
            _username = username;
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            Dock = DockStyle.Fill;

            // Title
            lblTitle = new Label
            {
                Text = "Active Shipments",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Padding = new Padding(10)
            };
            DashboardStyles.StyleHeaderLabel(lblTitle);

            // Grid
            dgvShipments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            DashboardStyles.StyleGrid(dgvShipments);

            // Define columns
            dgvShipments.AutoGenerateColumns = false;
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentReference", HeaderText = "Reference", Name = "ShipmentReference", Width = 150 });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionCompanyName", HeaderText = "Client", Name = "CollectionCompanyName", Width = 120 });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeliveryCountry", HeaderText = "Destination", Name = "DeliveryCountry", Width = 120 });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentType", HeaderText = "Type", Name = "ShipmentType", Width = 120 });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IncoTerm", HeaderText = "Inco Terms", Name = "IncoTerm", Width = 120 });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionDate", HeaderText = "Date", Name = "CollectionDate", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" } });
            dgvShipments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentUpdate", HeaderText = "Status", Name = "Status", Width = 100 });

            // Allocate button
            btnAllocate = new Button { Text = "Allocate", AutoSize = true, Margin = new Padding(10) };
            DashboardStyles.StyleButton(btnAllocate, primary: true);
            btnAllocate.Click += BtnAllocate_Click;

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10)
            };
            buttonPanel.Controls.Add(btnAllocate);

            // Layout
            layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Grid
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // Button

            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(dgvShipments, 0, 1);
            layout.Controls.Add(buttonPanel, 0, 2);

            Controls.Clear();
            Controls.Add(layout);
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

                dgvShipments.DataSource = data;
            }
        }

        private void BtnAllocate_Click(object sender, EventArgs e)
        {
            if (dgvShipments.CurrentRow == null)
            {
                MessageBox.Show("Please select a shipment first.");
                return;
            }

            var reference = dgvShipments.CurrentRow.Cells["ShipmentReference"].Value.ToString();

            using (var db = new AppDbContext(_options))
            {
                var shipment = db.Collections.FirstOrDefault(c => c.ShipmentReference == reference);
                if (shipment != null)
                {
                    shipment.ShipmentUpdate = "Allocated";
                    shipment.AllocatedTo = _username;
                    ShipmentPdfGenerator.GenerateShipmentPdf(shipment, $"Shipment_{shipment.Id}.pdf");

                    db.SaveChanges();
                    MessageBox.Show($"Shipment {reference} allocated to {_username}.");
                }
            }

            LoadData(); // refresh grid
        }
    }
}
