using CRM_V5_API.NewDB.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public interface ISpecialityRepository
    {
        Task<IEnumerable<Speciality>> GetAllAsync();
        Task<Speciality?> GetByIdAsync(int id);
        Task AddAsync(Speciality speciality);
        Task UpdateAsync(Speciality speciality);
        Task DeleteAsync(int id);
    }
}
