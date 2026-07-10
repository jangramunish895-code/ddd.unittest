using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patient.Services;
using Patient.Services.Dtos;

namespace Patient.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost]
        public async Task<IActionResult> AddPatient([FromBody] PatientDto patient)
        {
            var result = await _patientService.Add(patient);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var result = await _patientService.GetPatients(null);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] PatientDto patient)
        {
            var result = await _patientService.Update( id,patient);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient( int id)
        {
            var result = await _patientService.Delete(id);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var result = await _patientService.GetPatientById(id);
            return Ok(result);
        }
    }
}
