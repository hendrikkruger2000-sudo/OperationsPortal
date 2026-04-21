using System;

namespace OperationsPortal.Models
{
    public class WaybillViewModel
    {
        public int CollectionId { get; set; }
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }
        public string ShipperNotes { get; set; }

        // Collection
        public string CollectionCompanyName { get; set; }
        public string CollectionStreet { get; set; }
        public string CollectionStreetNumber { get; set; }
        public string CollectionSuburb { get; set; }
        public string CollectionCity { get; set; }
        public string CollectionPostalCode { get; set; }
        public string CollectionCountry { get; set; }
        public string CollectionRegion { get; set; }
        public string CollectionContactName { get; set; }
        public string CollectionContactNumber { get; set; }
        public string CollectionEmails { get; set; }

        // Delivery
        public string DeliveryCompanyName { get; set; }
        public string DeliveryStreet { get; set; }
        public string DeliveryStreetNumber { get; set; }
        public string DeliverySuburb { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string DeliveryCountry { get; set; }
        public string DeliveryRegion { get; set; }
        public string DeliveryContactName { get; set; }
        public string DeliveryContactNumber { get; set; }
        public string DeliveryEmails { get; set; }

        // Barcode (only for Local/Export)
        public string BarcodeValue { get; set; }
    }
}