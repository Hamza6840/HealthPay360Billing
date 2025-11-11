using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Insurance, Cash, etc.
        public string? Notes { get; set; }

        // Foreign Key
        public int ClaimId { get; set; }
        public InsuranceClaims? Claim { get; set; }
    }
}
