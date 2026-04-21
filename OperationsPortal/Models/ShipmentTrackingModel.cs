using System;

namespace OperationsPortal.Models
{
    public class ShipmentTrackingModel
    {
        public string ShipmentReference { get; set; }
        public string WaybillNumber { get; set; }
        public decimal Weight { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public DateTime LastUpdated { get; set; }
        public string Update { get; set; }
    }

}
