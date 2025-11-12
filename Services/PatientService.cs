using HealthPay360Billing.Models;
using HealthPay360Billing.Repository;

namespace HealthPay360Billing.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatientAsync();
        Task<Patient> GetPatientById(int Id);

        Task<Patient> RegisterOrLoginPatient();
    }
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository; 
        }

        public async Task<List<Patient>> GetAllPatientAsync()
        {
            var result = await _patientRepository.GetAllPatientAsync();
            return result;  
        }

        public async Task<Patient> GetPatientById(int Id)
        {
            var result = await _patientRepository.GetPatientById(Id);
            return result;  
        }

        public Task<Patient> RegisterOrLoginPatient()
        {
            throw new NotImplementedException();
        }
    }
}
