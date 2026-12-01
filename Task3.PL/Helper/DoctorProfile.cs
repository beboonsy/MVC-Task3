using AutoMapper;
using Task3.DAL.Models;
using Task3.ViewModels;

namespace Task3.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorViewModel>().ReverseMap();
        }
    }
}
