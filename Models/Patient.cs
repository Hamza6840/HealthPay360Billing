using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace HealthPay360Billing.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Address { get; set; } = string.Empty;

        // Relationships
      //  public ICollection<Claim>? Claims { get; set; }

        public List<InsuranceClaims>? Claims { get;    set; }  
    }
}
