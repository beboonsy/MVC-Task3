using AutoMapper;
using Task3.DAL.Models;
using Task3.ViewModels;

namespace Task3.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientViewModel>().ReverseMap();
        }
    }
}
