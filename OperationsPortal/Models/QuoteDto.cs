namespace OperationsPortal.Models
{
    public class QuoteDto
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string PickupAddress { get; set; }
        public string DeliveryAddress { get; set; }
        public string ShipmentDetails { get; set; }

        public List<QuotePiece> Pieces { get; set; } = new();
    }
}
