using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B4Repositories.R2Interfaces
{
    public interface I3UserAccessRepository : IBaseRepository<E3UserAccess>
    {
        Task<E3UserAccess?> GetByLoginAsync(string login);
        Task<IEnumerable<T3UserAccessDto>> GetAccessesByRoleAsync(string roleId);
    }

}
