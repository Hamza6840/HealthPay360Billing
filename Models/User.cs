using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Biller";

        public string UserFatherName { get; set; }
    }
}
