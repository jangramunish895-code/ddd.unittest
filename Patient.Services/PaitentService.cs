using Patient.Domain;
using Patient.Repository;
using Patient.Services.Dtos;

namespace Patient.Services
{

    public interface IPatientService{

         Task<Patien> Add(PatientDto patient);
        Task<Patien> Update(int id, PatientDto patient);
        Task<bool> Delete(int id);
        Task<List<Patien>> GetPatients();
        Task<Patien> GetPatientById(int id);
    
    }
    public class PatientService : IPatientService
    {
        private readonly IPatientRepostiory _patientRepository;
        public PatientService(IPatientRepostiory patientRepository)
        {
            _patientRepository = patientRepository;
        }
        public async Task<Patien> Add(PatientDto patient)
        {
            var newPatient = new Patien
            {
                Name = patient.Name,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber
            };
            return await _patientRepository.Add(newPatient);
        }

        public async Task<bool> Delete(int id)
        {
            var patient = await _patientRepository.GetPatientById(id);
            if (patient == null)
            {
                return false;
            }

            return await _patientRepository.Delete(patient);
        }

        public async Task<List<Patien>> GetPatients()
        {
            return await _patientRepository.GetPatients();
        }

        public async Task<Patien> Update(int id, PatientDto patient)
        {
            var existingPatient = await _patientRepository.GetPatientById(id);
            if (existingPatient == null)
            {
                return null;
            }
            existingPatient.Name = patient.Name;
            existingPatient.Email = patient.Email;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            return await _patientRepository.Update(existingPatient);
        }
        public async Task<Patien> GetPatientById(int id)
        {
            return await _patientRepository.GetPatientById(id);
        }
    }
}
