using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class InsuranceProvider
    {
        [Key]
        public int ProviderId { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Address { get; set; } = string.Empty;

        public List<InsuranceClaims> Claims { get; set; }
    }
}
