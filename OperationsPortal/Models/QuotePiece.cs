using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OperationsPortal.Models
{
    public class QuotePiece
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        [ValidateNever]
        public Quote Quote { get; set; }

        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int Quantity { get; set; }
    }
}
