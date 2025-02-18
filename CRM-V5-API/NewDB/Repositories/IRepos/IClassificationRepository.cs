using CRM_V5_API.NewDB.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public interface IClassificationRepository
    {
        Task<IEnumerable<Classification>> GetAllAsync();
        Task<Classification?> GetByIdAsync(int id);
        Task AddAsync(Classification classification);
        Task UpdateAsync(Classification classification);
        Task DeleteAsync(int id);
    }
}
