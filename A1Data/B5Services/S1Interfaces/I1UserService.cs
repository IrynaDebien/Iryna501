using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B5Services.S1Interfaces
{
    public interface I1UserService
    {
        Task<IEnumerable<E1User>> GetAllAsync();
        Task<E1User> GetByIdAsync(Guid id);
        Task<E1User?> GetByIdWithAccessesAsync(Guid id);

        Task<E1User?> GetByEmailAsync(string email);
        Task AddAsync(E1User user);
        Task UpdateAsync(E1User user);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<E1User>> GetWithDetailsAsync();
        Task<bool> DeleteOwnProfileAsync(Guid userId);

    }
}
