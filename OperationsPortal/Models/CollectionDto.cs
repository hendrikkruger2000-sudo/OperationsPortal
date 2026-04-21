namespace OperationsPortal.Models
{
    public class CollectionDto
    {
        public string ShipmentReference { get; set; }
        public string CollectionCompanyName { get; set; }
        public string CollectionCountry { get; set; }
        public string DeliveryCountry { get; set; }
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }
        public string ShipmentUpdate { get; set; }
        public bool IsRemovable { get; set; }
    }

}
