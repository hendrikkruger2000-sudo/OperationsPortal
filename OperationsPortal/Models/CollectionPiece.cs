using System.ComponentModel.DataAnnotations;

namespace OperationsPortal.Models
{
    public class CollectionPiece
    {
        public int Id { get; set; }

        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public int Quantity { get; set; }

        // Foreign key to Collection
        public int CollectionId { get; set; }
        public Collection Collection { get; set; }
    }
}