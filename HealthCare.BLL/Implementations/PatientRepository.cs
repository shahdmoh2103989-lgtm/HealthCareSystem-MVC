using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Implementations
{
    public class PatientRepository
        : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}