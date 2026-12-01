using Task3.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Task3.BLL.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<IEnumerable<Patient>> GetAllAsync(string search);
        Task<Patient?> GetWithAppointmentsAsync(int id);
    }
}
