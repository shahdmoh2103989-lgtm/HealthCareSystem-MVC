using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.BLL.Implementations
{
    public class PatientRepository
        : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<Patient>> GetAllAsync(string name)
        {
            return await _dbSet
                .Where(p => p.FullName.ToLower().Contains(name.ToLower()))
                .ToListAsync();
        }
    }
}