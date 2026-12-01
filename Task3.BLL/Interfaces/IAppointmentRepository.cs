using Task3.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Task3.BLL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAllWithDetailsAsync(string? search = null);
        Task<Appointment?> GetWithDetailsAsync(int id);
    }
}
