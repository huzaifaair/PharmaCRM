using CRM_V5_API.NewDB.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public interface IQualificationRepository
    {
        Task<IEnumerable<Qualification>> GetAllAsync();
        Task<Qualification?> GetByIdAsync(int id);
        Task AddAsync(Qualification qualification);
        Task UpdateAsync(Qualification qualification);
        Task DeleteAsync(int id);
    }
}
