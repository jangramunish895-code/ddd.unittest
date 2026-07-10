using Patient.Domain;
using Microsoft.EntityFrameworkCore;

namespace Patient.Repository
{
    public interface IPatientRepostiory
    {
        Task<Patien> Add(Patien patient);
        Task<Patien> Update(Patien patient);
        Task<bool> Delete(Patien patient);
        Task<List<Patien>> GetPatients(Patien patient);
        Task <Patien> GetPatientById(int id);
    }
    public class PatientRepostiory : IPatientRepostiory
    {
        public AppContext _context;
        public PatientRepostiory(AppContext context)
        {
            _context = context;
        }


        public async Task<List<Patien>> GetPatients(Patien patient)
        {
            return await _context.Patients.ToListAsync();
        }

        public async Task<Patien> Update(Patien patient)
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<Patien> Add(Patien patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> Delete(Patien patient)
        {
            _context.Remove(patient);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Patien> GetPatientById(int id)
        {
            return await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
