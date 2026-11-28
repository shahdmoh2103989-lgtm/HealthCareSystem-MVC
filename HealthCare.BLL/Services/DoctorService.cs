using HealthCare.BLL.Interfaces;
using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Doctor>> CreateAsync(Doctor doctor)
        {
            await _unitOfWork.Doctors.CreateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

            return Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Doctors.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<Result<PaginatedList<Doctor>>> GetAllAsync(
            int pageIndex, int pageSize)
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync();

            var paginatedList = PaginatedList<Doctor>.Create(
                doctors, pageIndex, pageSize);

            return Result<PaginatedList<Doctor>>.Success(paginatedList);
        }

        public async Task<Result<Doctor>> GetByIdAsync(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetAsync(id);

            return doctor is null
                ? Result<Doctor>.Failure("Doctor is not found.")
                : Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> UpdateAsync(Doctor doctor)
        {
            _unitOfWork.Doctors.Update(doctor);
            await _unitOfWork.SaveChangesAsync();

            return Result<Doctor>.Success(doctor);
        }
    }
}