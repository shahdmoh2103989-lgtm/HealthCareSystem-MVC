using HealthCare.BLL.Implementations;
using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}