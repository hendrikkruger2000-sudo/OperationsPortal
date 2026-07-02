using System;
using System.ComponentModel.DataAnnotations;

namespace OperationsPortal.Models
{
    public class Collection
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Status { get; set; }

        // Shipment Information
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }
        public string ShipperNotes { get; set; }
        public string? UploadedDocuments { get; set; }
        public string? Documents { get; set; }

        public string? FileRef { get; set; } = "TBA";
        public string? MAWBPath { get; set; }
        public string? HAWBPath { get; set; }
        public string? DGDPath { get; set; }
        public string? CommercialInvoicePath { get; set; }
        public string? CustomsReleasePath { get; set; }
        public string? SADPath { get; set; }
        public string? OtherDocsPath { get; set; }

        // Dimensions
        public List<CollectionPiece> Pieces { get; set; } = new();



        // Collection Details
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

        // Delivery Details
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

        // ✅ New fields
        public string ShipmentUpdate { get; set; } = "Collection Booked";
        public string ShipmentReference { get; set; } = "TBA";
        public string AllocatedTo { get; set; }
        public string WaybillNumber { get; set; }
        public string? Service { get; set; }   
        public DateTime? DeliveryDate { get; set; }
        public string? DeliveryTime { get; set; }   // e.g. "14:00"
        public string? Person { get; set; }         // contact person
        public string? InvoiceNumber { get; set; }
        public DateTime? LastUpdated { get; set; }

    }
}