using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OperationsDashboard
{
    public partial class ShipmentUpdateDetailControl : UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private Collection currentShipment;

        // UI fields
        private TextBox txtShipmentRef;
        private TextBox txtFileRef;
        private TextBox txtWaybill;
        private TextBox txtShipmentType;
        private TextBox txtLatestUpdate;
        private TableLayoutPanel piecesTable;
        private Label lblTotals;
        private Button btnAddPiece;
        private Button btnSave;
        private Button btnCancel;

        // Upload fields
        private TextBox txtMAWB;
        private TextBox txtHAWB;
        private TextBox txtDGD;
        private TextBox txtCommercialInvoice;
        private TextBox txtCustomsRelease;
        private TextBox txtSAD;
        private TextBox txtOtherDocs;

        public ShipmentUpdateDetailControl(DbContextOptions<AppDbContext> options, Collection shipment)
        {
            _options = options;
            currentShipment = shipment;
            InitializeUI();
            LoadShipment();
        }

        private void InitializeUI()
        {
            Dock = DockStyle.Fill;

            var scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoSize = true,
                Padding = new Padding(15)
            };

            // Shipment Details Block
            var detailsCard = CreateCard("Shipment Details");
            txtShipmentRef = AddRow(detailsCard, "Shipment Reference Number", readOnly: true);
            txtFileRef = AddRow(detailsCard, "File Reference Number");
            txtWaybill = AddRow(detailsCard, "Waybill Number");
            txtShipmentType = AddRow(detailsCard, "Shipment Type");
            txtLatestUpdate = AddRow(detailsCard, "Latest Update");

            // Pieces Block
            var piecesCard = CreateCard("Pieces");
            piecesTable = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 6 };
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            piecesTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            piecesTable.Controls.Add(new Label { Text = "Length", Dock = DockStyle.Fill }, 0, 0);
            piecesTable.Controls.Add(new Label { Text = "Width", Dock = DockStyle.Fill }, 1, 0);
            piecesTable.Controls.Add(new Label { Text = "Height", Dock = DockStyle.Fill }, 2, 0);
            piecesTable.Controls.Add(new Label { Text = "Weight", Dock = DockStyle.Fill }, 3, 0);
            piecesTable.Controls.Add(new Label { Text = "Quantity", Dock = DockStyle.Fill }, 4, 0);
            piecesTable.Controls.Add(new Label { Text = "Actions", Dock = DockStyle.Fill }, 5, 0);

            lblTotals = new Label { Text = "Total Pieces: 0 | Total Weight: 0", Dock = DockStyle.Top, AutoSize = true };

            btnAddPiece = new Button { Text = "Add Piece", Dock = DockStyle.Top, Height = 30 };
            DashboardStyles.StyleButton(btnAddPiece, true);
            btnAddPiece.Click += (s, e) => AddPieceRow();

            piecesCard.Controls.Add(piecesTable);
            piecesCard.Controls.Add(lblTotals);
            piecesCard.Controls.Add(btnAddPiece);

            // Documents Block
            var docsCard = CreateCard("Documents");
            txtMAWB = AddRow(docsCard, "Upload MAWB", withBrowse: true);
            txtHAWB = AddRow(docsCard, "Upload HAWB", withBrowse: true);
            txtDGD = AddRow(docsCard, "Upload DGD", withBrowse: true);
            txtCommercialInvoice = AddRow(docsCard, "Upload Commercial Invoice", withBrowse: true);
            txtCustomsRelease = AddRow(docsCard, "Upload Customs Release", withBrowse: true);
            txtSAD = AddRow(docsCard, "Upload SAD Documents", withBrowse: true);
            txtOtherDocs = AddRow(docsCard, "Upload Other Documents", withBrowse: true);

            // Actions Bar
            var actionsCard = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true
            };
            actionsCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            actionsCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            btnSave = new Button { Text = "Save Changes", Dock = DockStyle.Fill, Height = 30 };
            DashboardStyles.StyleButton(btnSave, true);
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Fill, Height = 30 };
            DashboardStyles.StyleButton(btnCancel, false);
            btnCancel.Click += (s, e) =>
            {
                var parent = this.Parent;
                if (parent != null)
                {
                    parent.Controls.Clear();
                    parent.Controls.Add(new ShipmentUpdatesControl(_options, currentShipment.AllocatedTo) { Dock = DockStyle.Fill });
                }
            };

            actionsCard.Controls.Add(btnSave, 0, 0);
            actionsCard.Controls.Add(btnCancel, 1, 0);

            // Add blocks to layout
            layout.Controls.Add(detailsCard, 0, 0);
            layout.Controls.Add(piecesCard, 0, 1);
            layout.Controls.Add(docsCard, 0, 2);
            layout.Controls.Add(actionsCard, 0, 3);

            scrollPanel.Controls.Add(layout);
            Controls.Add(scrollPanel);
        }

        private Panel CreateCard(string title)
        {
            var card = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 0, 15)
            };
            DashboardStyles.StyleCardPanel(card);

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };
            card.Controls.Add(lblTitle);

            return card;
        }

        private TextBox AddRow(Panel parent, string label, bool readOnly = false, bool withBrowse = false)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = withBrowse ? 3 : 2, AutoSize = true };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            if (withBrowse) row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var lbl = new Label { Text = label, Dock = DockStyle.Fill, AutoSize = true };
            var textBox = new TextBox { Dock = DockStyle.Fill, ReadOnly = readOnly };
            DashboardStyles.StyleTextBox(textBox);

            row.Controls.Add(lbl, 0, 0);
            row.Controls.Add(textBox, 1, 0);

            if (withBrowse)
            {
                var btnBrowse = new Button { Text = "Browse...", Dock = DockStyle.Fill, Height = 30 };
                DashboardStyles.StyleButton(btnBrowse, true);
                btnBrowse.Click += (s, e) => UploadFile(textBox);
                row.Controls.Add(btnBrowse, 2, 0);
            }

            parent.Controls.Add(row);
            return textBox;
        }

        private void UploadFile(TextBox targetBox)
        {
            using (var ofd = new OpenFileDialog { Filter = "Supported Files|*.pdf;*.docx;*.xlsx;*.jpg;*.jpeg;*.png" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    targetBox.Text = ofd.FileName;
                }
            }
        }

        private void LoadShipment()
        {
            txtShipmentRef.Text = currentShipment.ShipmentReference;
            txtFileRef.Text = currentShipment.FileRef;
            txtWaybill.Text = currentShipment.WaybillNumber;
            txtShipmentType.Text = currentShipment.Service;
            txtLatestUpdate.Text = currentShipment.ShipmentUpdate;

            txtMAWB.Text = currentShipment.MAWBPath;
            txtHAWB.Text = currentShipment.HAWBPath;
            txtDGD.Text = currentShipment.DGDPath;
            txtCommercialInvoice.Text = currentShipment.CommercialInvoicePath;
            txtCustomsRelease.Text = currentShipment.CustomsReleasePath;
            txtSAD.Text = currentShipment.SADPath;
            txtOtherDocs.Text = currentShipment.OtherDocsPath;

            piecesTable.RowCount = 1;
            foreach (var p in currentShipment.Pieces)
            {
                AddPieceRow(p.Length, p.Width, p.Height, p.Weight, p.Quantity);
            }

            UpdateTotals();
        }
        private void UpdateTotals()
        {
            int totalPieces = currentShipment.Pieces.Sum(p => p.Quantity);
            int totalWeight = currentShipment.Pieces.Sum(p => p.Weight * p.Quantity);
            lblTotals.Text = $"Total Pieces: {totalPieces} | Total Weight: {totalWeight}";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext(_options))
            {
                var shipment = db.Collections.Include(c => c.Pieces)
                                             .FirstOrDefault(c => c.Id == currentShipment.Id);

                if (shipment != null)
                {
                    // Update shipment fields
                    shipment.FileRef = txtFileRef.Text;
                    shipment.WaybillNumber = txtWaybill.Text;
                    shipment.Service = txtShipmentType.Text;
                    shipment.ShipmentUpdate = txtLatestUpdate.Text;
                    shipment.LastUpdated = DateTime.Now;

                    // Save document paths
                    shipment.MAWBPath = txtMAWB.Text;
                    shipment.HAWBPath = txtHAWB.Text;
                    shipment.DGDPath = txtDGD.Text;
                    shipment.CommercialInvoicePath = txtCommercialInvoice.Text;
                    shipment.CustomsReleasePath = txtCustomsRelease.Text;
                    shipment.SADPath = txtSAD.Text;
                    shipment.OtherDocsPath = txtOtherDocs.Text;

                    // Clear and rebuild pieces
                    shipment.Pieces.Clear();
                    for (int i = 1; i < piecesTable.RowCount; i++)
                    {
                        var inputs = piecesTable.Controls.OfType<TextBox>()
                            .Where(tb => piecesTable.GetRow(tb) == i)
                            .ToList();

                        if (inputs.Count == 5)
                        {
                            shipment.Pieces.Add(new CollectionPiece
                            {
                                Length = Convert.ToInt32(string.IsNullOrWhiteSpace(inputs[0].Text) ? "0" : inputs[0].Text),
                                Width = Convert.ToInt32(string.IsNullOrWhiteSpace(inputs[1].Text) ? "0" : inputs[1].Text),
                                Height = Convert.ToInt32(string.IsNullOrWhiteSpace(inputs[2].Text) ? "0" : inputs[2].Text),
                                Weight = Convert.ToInt32(string.IsNullOrWhiteSpace(inputs[3].Text) ? "0" : inputs[3].Text),
                                Quantity = Convert.ToInt32(string.IsNullOrWhiteSpace(inputs[4].Text) ? "0" : inputs[4].Text)
                            });
                        }
                    }

                    db.SaveChanges();
                    UpdateTotals();
                    MessageBox.Show($"Shipment updated successfully at {shipment.LastUpdated:dd MMM yyyy HH:mm}");

                    // Generate PDF under wwwroot/documents
                    var docsDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "wwwroot", "documents");
                    Directory.CreateDirectory(docsDir);
                    var outputPath = Path.Combine(docsDir, $"Shipment_{shipment.Id}.pdf");
                    ShipmentPdfGenerator.GenerateShipmentPdf(shipment, outputPath);

                    // Navigate back
                    var parent = this.Parent;
                    if (parent != null)
                    {
                        parent.Controls.Clear();
                        parent.Controls.Add(new ShipmentUpdatesControl(_options, currentShipment.AllocatedTo) { Dock = DockStyle.Fill });
                    }
                }
            }
        }

        private void AddPieceRow(int length = 0, int width = 0, int height = 0, int weight = 0, int qty = 0)
        {
            int rowIndex = piecesTable.RowCount;

            var txtLength = new TextBox { Text = length == 0 ? "" : length.ToString(), Dock = DockStyle.Fill };
            DashboardStyles.StyleTextBox(txtLength);

            var txtWidth = new TextBox { Text = width == 0 ? "" : width.ToString(), Dock = DockStyle.Fill };
            DashboardStyles.StyleTextBox(txtWidth);

            var txtHeight = new TextBox { Text = height == 0 ? "" : height.ToString(), Dock = DockStyle.Fill };
            DashboardStyles.StyleTextBox(txtHeight);

            var txtWeight = new TextBox { Text = weight == 0 ? "" : weight.ToString(), Dock = DockStyle.Fill };
            DashboardStyles.StyleTextBox(txtWeight);

            var txtQty = new TextBox { Text = qty == 0 ? "" : qty.ToString(), Dock = DockStyle.Fill };
            DashboardStyles.StyleTextBox(txtQty);

            var btnRemove = new Button { Text = "Remove", Dock = DockStyle.Fill, Height = 30 };
            DashboardStyles.StyleButton(btnRemove, false);
            btnRemove.Click += (s, e) =>
            {
                if (piecesTable.RowCount > 2)
                {
                    for (int col = 0; col < piecesTable.ColumnCount; col++)
                    {
                        var control = piecesTable.GetControlFromPosition(col, rowIndex);
                        if (control != null) piecesTable.Controls.Remove(control);
                    }
                    piecesTable.RowCount--;
                    UpdateTotals();
                }
            };

            piecesTable.RowCount++;
            piecesTable.Controls.Add(txtLength, 0, rowIndex);
            piecesTable.Controls.Add(txtWidth, 1, rowIndex);
            piecesTable.Controls.Add(txtHeight, 2, rowIndex);
            piecesTable.Controls.Add(txtWeight, 3, rowIndex);
            piecesTable.Controls.Add(txtQty, 4, rowIndex);
            piecesTable.Controls.Add(btnRemove, 5, rowIndex);

            UpdateTotals();
        }

        private void ShowDeliveryDialog()
        {
            using (var form = new Form())
            {
                form.Text = "Delivery Details";
                form.Size = new Size(400, 300);
                form.StartPosition = FormStartPosition.CenterParent;

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 4,
                    ColumnCount = 2,
                    Padding = new Padding(10)
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

                layout.Controls.Add(new Label { Text = "Delivery Date" }, 0, 0);
                var dtDeliveryDate = new DateTimePicker { Dock = DockStyle.Fill };
                layout.Controls.Add(dtDeliveryDate, 1, 0);

                layout.Controls.Add(new Label { Text = "Delivery Time" }, 0, 1);
                var txtDeliveryTime = new TextBox { Dock = DockStyle.Fill };
                layout.Controls.Add(txtDeliveryTime, 1, 1);

                layout.Controls.Add(new Label { Text = "Person" }, 0, 2);
                var txtPerson = new TextBox { Dock = DockStyle.Fill };
                layout.Controls.Add(txtPerson, 1, 2);

                var btnOk = new Button { Text = "Save", Dock = DockStyle.Bottom };
                btnOk.Click += (s, e) =>
                {
                    using (var db = new AppDbContext(_options))
                    {
                        var shipment = db.Collections.FirstOrDefault(c => c.Id == currentShipment.Id);
                        if (shipment != null)
                        {
                            shipment.DeliveryDate = dtDeliveryDate.Value;
                            shipment.DeliveryTime = txtDeliveryTime.Text;
                            shipment.Person = txtPerson.Text;
                            shipment.ShipmentUpdate = "Delivered";
                            shipment.LastUpdated = DateTime.Now;

                            db.SaveChanges();
                        }
                    }
                    form.Close();

                    var parent = this.Parent;
                    if (parent != null)
                    {
                        parent.Controls.Clear();
                        parent.Controls.Add(new ShipmentUpdatesControl(_options, currentShipment.AllocatedTo) { Dock = DockStyle.Fill });
                    }
                };

                form.Controls.Add(layout);
                form.Controls.Add(btnOk);
                form.ShowDialog();
            }
        }
    }
}

