using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Implementations
{
    public class AppointmentRepository
        : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}