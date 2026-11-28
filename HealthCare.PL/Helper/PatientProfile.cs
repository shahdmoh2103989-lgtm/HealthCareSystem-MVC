using AutoMapper;
using HealthCare.DAL.Models;
using HealthCare.PL.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HealthCare.PL.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientViewModel>()
                .ReverseMap();
        }
    }
}