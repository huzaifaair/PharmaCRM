using CRM_V5_API.NewDB.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public interface IDoctorLocationRepository
    {
        Task<IEnumerable<DoctorLocation>> GetAllAsync();
        Task<DoctorLocation?> GetByIdAsync(int id);
        Task AddAsync(DoctorLocation doctorLocation);
        Task UpdateAsync(DoctorLocation doctorLocation);
        Task DeleteAsync(int id);
    }
}
