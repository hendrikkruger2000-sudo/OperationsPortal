using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OperationsDashboard
{
    public partial class ShipmentUpdatesControl : UserControl
    {
        private readonly string _username;
        private readonly DbContextOptions<AppDbContext> _options;

        private DataGridView dgvUpdates;
        private Button btnUpdate;

        public ShipmentUpdatesControl(DbContextOptions<AppDbContext> options, string username)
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
            var lblTitle = new Label
            {
                Text = "Shipment Updates",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 50,
                Padding = new Padding(10)
            };
            DashboardStyles.StyleHeaderLabel(lblTitle);

            // Grid
            dgvUpdates = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            DashboardStyles.StyleGrid(dgvUpdates);

            // Button
            btnUpdate = new Button { Text = "Update Shipment", AutoSize = true, Margin = new Padding(10) };
            DashboardStyles.StyleButton(btnUpdate, primary: true);
            btnUpdate.Click += BtnUpdate_Click;

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10)
            };
            buttonPanel.Controls.Add(btnUpdate);

            // Layout
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Grid
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // Button

            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(dgvUpdates, 0, 1);
            layout.Controls.Add(buttonPanel, 0, 2);

            Controls.Clear();
            Controls.Add(layout);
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
                    UpdateDate = c.LastUpdated ?? c.CollectionDate,   // ✅ show save timestamp
                    Notes = c.ShipperNotes,
                    Status = c.ShipmentUpdate
                }).ToList();


                dgvUpdates.DataSource = gridData;

                // Hide the Id column from the user
                if (dgvUpdates.Columns.Contains("Id"))
                {
                    dgvUpdates.Columns["Id"].Visible = false;
                }
            }
        }


        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUpdates.CurrentRow == null)
            {
                MessageBox.Show("Please select a shipment first.");
                return;
            }

            int id = (int)dgvUpdates.CurrentRow.Cells["Id"].Value;

            using (var db = new AppDbContext(_options))
            {
                var shipment = db.Collections.Include(c => c.Pieces)
                                             .FirstOrDefault(s => s.Id == id);

                if (shipment != null)
                {
                    var detailControl = new ShipmentUpdateDetailControl(_options, shipment)
                    {
                        Dock = DockStyle.Fill
                    };

                    Controls.Clear();
                    Controls.Add(detailControl);
                }
            }
        }
    }
}
