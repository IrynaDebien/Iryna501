using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B5Services.S2Services
{
    public class S3UserAccessService : I3UserAccessService
    {
        private readonly I3UserAccessRepository _repository;

        public S3UserAccessService(I3UserAccessRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<T3UserAccessDto>> GetAccessesByRoleAsync(string roleId)
        {
            return await _repository.GetAccessesByRoleAsync(roleId);
        }

        public async Task<E3UserAccess?> GetByLoginAsync(string login)
        {
            return await _repository.GetByLoginAsync(login);
        }

        public async Task AddAsync(E3UserAccess access)
        {
            await _repository.AddAsync(access);
        }

        public async Task UpdateAsync(E3UserAccess access)
        {
            await _repository.UpdateAsync(access);
        }


    }
}


