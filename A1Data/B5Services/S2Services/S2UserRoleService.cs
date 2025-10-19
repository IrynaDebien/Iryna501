using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B5Services.S2Services
{
    public class S2UserRoleService : I2UserRoleService
    {
        private readonly I2UserRoleRepository _repository;

        public S2UserRoleService(I2UserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<T2UserRoleDto>> GetUserRolesWithDetailsAsync()
        {
            return await _repository.GetUserRolesWithDetailsAsync();
        }
    }

}
