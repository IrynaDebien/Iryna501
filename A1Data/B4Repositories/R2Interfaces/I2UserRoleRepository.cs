using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B4Repositories.R2Interfaces
{
    public interface I2UserRoleRepository : IBaseRepository<E2UserRole>
    {
        Task<IEnumerable<T2UserRoleDto>> GetUserRolesWithDetailsAsync();
    }
}
