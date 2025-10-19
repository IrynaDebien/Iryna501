using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B4Repositories.R2Interfaces
{
    public interface I1UserRepository : IBaseRepository<E1User>
    {
        Task<IEnumerable<E1User>> GetWithDetailsAsync();
        Task<E1User?> GetByEmailAsync(string email);
        Task<E1User?> GetByIdWithAccessesAsync(Guid id);


    }


}
