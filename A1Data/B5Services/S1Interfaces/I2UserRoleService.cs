using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B5Services.S1Interfaces
{
    public interface I2UserRoleService
    {
        Task<IEnumerable<T2UserRoleDto>> GetUserRolesWithDetailsAsync();
    }
}
