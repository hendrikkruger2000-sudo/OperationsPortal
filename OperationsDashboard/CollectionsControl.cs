using Microsoft.EntityFrameworkCore;
using OperationsDashboard;
using OperationsPortal.Models;
using PdfiumViewer;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OperationsPortal
{
    public class CollectionsControl : UserControl
    {
        private Label lblTitle;
        private DataGridView dgvCollections;
        private TableLayoutPanel layout;
        private readonly DbContextOptions<AppDbContext> _options;

        public CollectionsControl(DbContextOptions<AppDbContext> options)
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
                Text = "Collections",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Padding = new Padding(10)
            };
            DashboardStyles.StyleHeaderLabel(lblTitle);

            // Grid
            dgvCollections = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            DashboardStyles.StyleGrid(dgvCollections);

            // Define columns manually
            dgvCollections.AutoGenerateColumns = false;
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentReference", Name = "ShipmentReference", HeaderText = "Reference", Width = 150 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionCompanyName", HeaderText = "Client", Width = 120 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionCountry", HeaderText = "Origin", Width = 120 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeliveryCountry", HeaderText = "Destination", Width = 120 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentType", HeaderText = "Type", Width = 120 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IncoTerm", HeaderText = "Inco Terms", Width = 120 });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CollectionDate", HeaderText = "Date", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" } });
            dgvCollections.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ShipmentUpdate", HeaderText = "Status", Width = 100 });

            // Waybill button column
            var btnColumn = new DataGridViewButtonColumn
            {
                HeaderText = "Waybill",
                Text = "View",
                UseColumnTextForButtonValue = true,
                Width = 100
            };
            dgvCollections.Columns.Add(btnColumn);

            dgvCollections.CellContentClick += DgvCollections_CellContentClick;

            // Layout
            layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Content

            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(dgvCollections, 0, 1);

            Controls.Clear();
            Controls.Add(layout);
        }

        private void LoadData()
        {
            using (var db = new AppDbContext(_options))
            {
                var data = db.Collections
                    .Where(c => c.ShipmentUpdate == "Collection Booked")
                    .Select(c => new
                    {
                        c.ShipmentReference,
                        c.CollectionCompanyName,
                        c.CollectionCountry,
                        c.DeliveryCountry,
                        c.ShipmentType,
                        c.IncoTerm,
                        c.CollectionDate,
                        c.ShipmentUpdate
                    })
                    .ToList();

                dgvCollections.DataSource = data;
            }
        }

        private void DgvCollections_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCollections.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var reference = dgvCollections.Rows[e.RowIndex].Cells["ShipmentReference"].Value?.ToString();

                if (!string.IsNullOrEmpty(reference))
                {
                    string waybillPath = $@"C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal\wwwroot\waybills\{reference}.pdf";

                    if (System.IO.File.Exists(waybillPath))
                    {
                        ShowWaybill(waybillPath);
                    }
                    else
                    {
                        MessageBox.Show($"Waybill file not found: {waybillPath}");
                    }
                }
            }
        }

        private void ShowWaybill(string waybillPath)
        {
            var pdfViewer = new PdfViewer { Dock = DockStyle.Fill };
            var document = PdfDocument.Load(waybillPath);
            pdfViewer.Document = document;

            var btnBack = new Button { Text = "Back", AutoSize = true, Margin = new Padding(10) };
            DashboardStyles.StyleButton(btnBack, primary: false);

            btnBack.Click += (s, e) =>
            {
                layout.Controls.RemoveAt(1); // remove viewer
                layout.Controls.Add(dgvCollections, 0, 1); // restore grid
            };

            var viewerPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            viewerPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            viewerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            viewerPanel.Controls.Add(btnBack, 0, 0);
            viewerPanel.Controls.Add(pdfViewer, 0, 1);

            layout.Controls.RemoveAt(1); // remove grid
            layout.Controls.Add(viewerPanel, 0, 1); // add viewer
        }
    }
}
