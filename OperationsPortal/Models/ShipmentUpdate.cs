using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OperationsPortal.Models
{
    [Table("ShipmentUpdate")]   // ✅ maps to your existing SQL table named "Update"
    public class ShipmentUpdate
    {
        [Key]
        public int Id { get; set; }

        public string ShipmentReference { get; set; }
        public DateTime UpdateDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public string AllocatedTo { get; set; }
        public string Weight { get; set; }
        public string Dimensions { get; set; }
        public string WaybillNumber { get; set; }
        public string UpdateText { get; set; }
    }
}