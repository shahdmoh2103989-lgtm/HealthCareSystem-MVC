using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Implementations
{
    public class DoctorRepository
        : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}