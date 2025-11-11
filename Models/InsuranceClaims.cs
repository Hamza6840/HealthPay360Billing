using System.ComponentModel.DataAnnotations;

namespace HealthPay360Billing.Models
{
    public class InsuranceClaims
    {
        [Key]
        public int ClaimId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public DateTime DateOfService { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // e.g. Submitted, Paid, Denied
        public string DiagnosisCode { get; set; } = string.Empty;

        // Foreign Keys
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int ProviderId { get; set; }
        public InsuranceProvider? Provider { get; set; }

        public int InsuranceId { get; set; }
        public InsuranceCompany? Insurance { get; set; }

        // Relationships
        //public ICollection<ClaimItem>? ClaimItems { get; set; }

        public List<ClaimItem> ClaimItems { get; set; }

       // public ICollection<Payment>? Payments { get; set; }

        public List<Payment> payments { get; set; } 
             
    }
}
