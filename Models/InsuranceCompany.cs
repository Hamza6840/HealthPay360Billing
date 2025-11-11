using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class InsuranceCompany
    {
        [Key]
        public int InsuranceId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Address { get; set; } = string.Empty;

        // Relationships
        public List<InsuranceClaims> claims { get; set; }
    }
}
