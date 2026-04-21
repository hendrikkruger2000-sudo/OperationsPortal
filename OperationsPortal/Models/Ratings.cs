using System;
using System.ComponentModel.DataAnnotations;

namespace OperationsPortal.Models
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }       // Who submitted

        [Required]
        [Range(1, 5)]
        public int Score { get; set; }         // 1–5 stars

        public string Comment { get; set; }    // Optional text

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}