using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B4Repositories.R1Dapper;
using Microsoft.EntityFrameworkCore;

namespace Iryna501.A1Data.B4Repositories.R3EFCore
{
    public class C1UserRepository : CBaseRepository<E1User>, I1UserRepository
    {
        public C1UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<E1User>> GetWithDetailsAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<E1User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
        public async Task<E1User?> GetByIdWithAccessesAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Accesses)
                    .ThenInclude(a => a.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

    }
}
