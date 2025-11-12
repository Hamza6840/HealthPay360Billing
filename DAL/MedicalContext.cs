using HealthPay360Billing.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HealthPay360Billing.DAL
{
    public class MedicalContext : DbContext

    {
        public MedicalContext(DbContextOptions<MedicalContext> opt) : base(opt)
        {
            
        }

        public DbSet<InsuranceClaims> Claims { get; set; }

        public DbSet<InsuranceProvider> providers { get; set; }

        public DbSet<Patient> Patient { get; set; }
        public DbSet<InsuranceClaims> InsuranceClaims { get; set; }

        public DbSet<ClaimItem> ClaimItems { get; set; }

        public DbSet<Payment> payments { get; set; }

        public DbSet<InsuranceCompany> insuranceCompanies { get; set; }

        public DbSet<User> users { get; set; }





    }
}
