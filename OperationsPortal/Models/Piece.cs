using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OperationsPortal.Models
{
    public class Piece
    {
        [Key]
        public int Id { get; set; }

        // Foreign key to Collection
        public int CollectionId { get; set; }
        [ForeignKey("CollectionId")]
        public Collection Collection { get; set; }

        // Dimensions
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public int Quantity { get; set; }
        public bool IsRemovable { get; set; }
    }
}