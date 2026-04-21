using System.ComponentModel.DataAnnotations;

namespace OperationsPortal.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(100)]
        public string Password { get; set; } // For demo only — hash in production!
    }
}