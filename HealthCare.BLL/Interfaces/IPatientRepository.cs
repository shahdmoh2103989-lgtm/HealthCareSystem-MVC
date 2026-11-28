using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<IEnumerable<Patient>> GetAllAsync(string name);
    }
}