using HealthPay360Billing.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HealthPay360Billing.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;   
        }

        //Get All Patient data End Point
        [HttpGet]

        public async Task<IActionResult> GetAllPatient()
        {
            var result = await _patientService.GetAllPatientAsync();    
            return Ok(result);  
        }

        [HttpGet]
        
        public async Task<IActionResult> GetPatientById(int Id)
        {
            var result = await _patientService.GetPatientById(Id);
            return Ok(result);  
        }



    }
}
