using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OperationsPortal.Models
{
    public class CollectionRequestViewModel
    {
        public string ShipmentType { get; set; }
        public string IncoTerm { get; set; }
        public DateTime CollectionDate { get; set; }
        public string ShipperNotes { get; set; }

        // ✅ Only keep the list, drop the single DocumentFile
        [Required(ErrorMessage = "Please upload supporting documents.")]
        public List<IFormFile> DocumentFiles { get; set; } = new List<IFormFile>();

        // filename(s) after upload, populated in controller
        public string? Documents { get; set; }

        // ✅ Dimensions
        public List<CollectionPieceViewModel> Pieces { get; set; } = new();

        // Collection details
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

        // Delivery details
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
    }
}
