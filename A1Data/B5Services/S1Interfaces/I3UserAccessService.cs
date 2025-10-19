using Iryna501.A1Data.B6DTOs;
using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B5Services.S1Interfaces
{
    public interface I3UserAccessService
    {
        Task<IEnumerable<T3UserAccessDto>> GetAccessesByRoleAsync(string roleId);
        Task<E3UserAccess?> GetByLoginAsync(string login);
        Task AddAsync(E3UserAccess access);
        Task UpdateAsync(E3UserAccess access);

    }
}
