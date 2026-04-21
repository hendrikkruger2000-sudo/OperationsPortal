using System.ComponentModel.DataAnnotations;

namespace OperationsPortal.Models
{
    public class OpsUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}