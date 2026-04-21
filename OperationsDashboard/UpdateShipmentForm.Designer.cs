namespace OperationsDashboard
{
    partial class UpdateShipmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtRef;
        private TextBox txtLength;
        private TextBox txtWidth;
        private TextBox txtHeight;
        private TextBox txtWeight;
        private NumericUpDown numPieces;
        private TextBox txtWaybill;
        private TextBox txtUpdate;
        private Button btnSave;
        private Label lblRef, lblLength, lblWidth, lblHeight, lblWeight, lblPieces, lblWaybill, lblUpdate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtRef = new TextBox { ReadOnly = true, Left = 120, Top = 20, Width = 200 };
            this.txtLength = new TextBox { Left = 120, Top = 60, Width = 200 };
            this.txtWidth = new TextBox { Left = 120, Top = 100, Width = 200 };
            this.txtHeight = new TextBox { Left = 120, Top = 140, Width = 200 };
            this.txtWeight = new TextBox { Left = 120, Top = 140, Width = 200 };
            this.numPieces = new NumericUpDown { Left = 120, Top = 180, Width = 200, Minimum = 1, Maximum = 999 };
            this.txtWaybill = new TextBox { Left = 120, Top = 220, Width = 200 };
            this.txtUpdate = new TextBox { Left = 120, Top = 260, Width = 200, Height = 80, Multiline = true };

            this.lblRef = new Label { Text = "REF#", Left = 20, Top = 20, Width = 100 };
            this.lblLength = new Label { Text = "Length", Left = 20, Top = 60, Width = 100 };
            this.lblWidth = new Label { Text = "Width", Left = 20, Top = 100, Width = 100 };
            this.lblHeight = new Label { Text = "Height", Left = 20, Top = 140, Width = 100 };
            this.lblWeight = new Label { Text = "Weight", Left = 20, Top = 140, Width = 100 };
            this.lblPieces = new Label { Text = "Pieces", Left = 20, Top = 180, Width = 100 };
            this.lblWaybill = new Label { Text = "Waybill#", Left = 20, Top = 220, Width = 100 };
            this.lblUpdate = new Label { Text = "Update", Left = 20, Top = 260, Width = 100 };

            this.btnSave = new Button { Text = "Save", Left = 120, Top = 360, Width = 100 };
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            this.Controls.AddRange(new Control[] {
                txtRef, txtLength, txtWidth, txtHeight, numPieces, txtWaybill, txtUpdate,
                lblRef, lblLength, lblWidth, lblHeight, lblPieces, lblWaybill, lblUpdate,
                btnSave
            });

            this.Text = "Update Shipment";
            this.ClientSize = new System.Drawing.Size(360, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
        }
    }
}