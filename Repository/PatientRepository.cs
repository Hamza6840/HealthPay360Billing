using HealthPay360Billing.DAL;
using HealthPay360Billing.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthPay360Billing.Repository
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllPatientAsync();
        Task<Patient> GetPatientById(int Id);

        Task<Patient> RegisterOrLoginPatient();
    }
    public class PatientRepository : IPatientRepository 
    {
        private readonly MedicalContext _context;
        public PatientRepository(MedicalContext context)
        {
            _context = context; 
        }

        public async Task<List<Patient>> GetAllPatientAsync()
        {
            var result = await _context.Patient.ToListAsync();
            return result;  
        }

        public async Task<Patient> GetPatientById(int Id)
        {
            var Restul = await _context.Patient.Where(x => x.PatientId == Id).FirstOrDefaultAsync();
            return Restul;
        }

        public Task<Patient> RegisterOrLoginPatient()
        {
            throw new NotImplementedException();
        }
    }
}
