using System;
using System.Collections.Generic;

namespace OperationsPortal.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public string? QuoteNumber { get; set; }
        public string? Status { get; set; }


        // Shipment Information
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }
        public string ShipperNotes { get; set; }

        // Uploaded Documents
        public string? MSDSPath { get; set; }
        public string? CommercialInvoicePath { get; set; }

        // Dimensions
        public List<QuotePiece> Pieces { get; set; } = new();

        // Collection Details
        public string CollectionCompanyName { get; set; }
        public string CollectionStreet { get; set; }
        public string CollectionCity { get; set; }
        public string CollectionPostalCode { get; set; }
        public string CollectionCountry { get; set; }
        public string CollectionContactName { get; set; }
        public string CollectionContactNumber { get; set; }
        public string CollectionEmails { get; set; }

        // Delivery Details
        public string DeliveryCompanyName { get; set; }
        public string DeliveryStreet { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string DeliveryCountry { get; set; }
        public string DeliveryContactName { get; set; }
        public string DeliveryContactNumber { get; set; }
        public string DeliveryEmails { get; set; }

        // 🔹 New Rate Fields
        public decimal? AirFreightRate { get; set; }
        public decimal? RoadFreightRate { get; set; }
        public decimal? SeaFreightRate { get; set; }
        public decimal? CustomsClearanceRate { get; set; }
        public decimal? DeliveryRate { get; set; }
        public decimal? CollectionRate { get; set; }
        public decimal? FuelSurcharge { get; set; }
        public decimal? CustomsVATs { get; set; }
        public decimal? CustomsDuties { get; set; }
        public decimal? Insurance { get; set; }
        public decimal? Packaging { get; set; }
        public decimal? DGDeclaration { get; set; }
    }
}
