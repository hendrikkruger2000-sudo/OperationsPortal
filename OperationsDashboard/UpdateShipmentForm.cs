using System;
using System.Windows.Forms;
using OperationsPortal.Models;

namespace OperationsDashboard
{
    public partial class UpdateShipmentForm : Form
    {
        private Collection _shipment;

        public UpdateShipmentForm(Collection shipment)
        {
            _shipment = shipment;
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            txtRef.Text = _shipment.ShipmentReference;

            

            // Waybill and update text
            txtWaybill.Text = _shipment.WaybillNumber ?? string.Empty;
            txtUpdate.Text = _shipment.ShipmentUpdate ?? string.Empty;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            // Save waybill and update text
            _shipment.WaybillNumber = txtWaybill.Text;
            _shipment.ShipmentUpdate = txtUpdate.Text;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}