using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class ClaimItem
    {
        [Key]
        public int ClaimItemId { get; set; }
        public string ProcedureCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Quantity { get; set; }

        // Foreign Key
        public int ClaimId { get; set; }
        public InsuranceClaims? Claim { get; set; }
    }
}
