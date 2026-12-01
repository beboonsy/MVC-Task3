using AutoMapper;
using Task3.DAL.Models;
using Task3.ViewModels;

namespace Task3.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentViewModel>().ReverseMap();
        }
    }
}
