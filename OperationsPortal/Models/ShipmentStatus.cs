namespace OperationsPortal.Models
{
    public class ShipmentStatus
    {
        public string Carrier { get; set; }
        public string TrackingNumber { get; set; }
        public string CurrentStatus { get; set; }
        public string Location { get; set; }
        public string Timestamp { get; set; }
    }
}
