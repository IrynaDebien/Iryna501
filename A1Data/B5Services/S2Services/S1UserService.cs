using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B5Services.S1Interfaces;

namespace Iryna501.A1Data.B5Services.S2Services
{
    public class S1UserService : I1UserService
    {
        private readonly I1UserRepository _userRepository;

        public S1UserService(I1UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<E1User>> GetAllAsync()
            => await _userRepository.GetAllAsync();

        public async Task<E1User> GetByIdAsync(Guid id)
            => await _userRepository.GetByIdAsync(id);

        public async Task<E1User?> GetByIdWithAccessesAsync(Guid id)
    => await _userRepository.GetByIdWithAccessesAsync(id);

        public async Task AddAsync(E1User user)
            => await _userRepository.AddAsync(user);

        public async Task UpdateAsync(E1User user)
            => await _userRepository.UpdateAsync(user);

        public async Task DeleteAsync(Guid id)
            => await _userRepository.DeleteAsync(id);

        public async Task<IEnumerable<E1User>> GetWithDetailsAsync()
            => await _userRepository.GetWithDetailsAsync();

        public async Task<E1User?> GetByEmailAsync(string email)
            => await _userRepository.GetByEmailAsync(email);

        public async Task<bool> DeleteOwnProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.DeletedAt.HasValue)
                return false;

            user.DeletedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            return true;
        }


    }
}
