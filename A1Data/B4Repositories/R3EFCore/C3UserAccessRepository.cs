using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B6DTOs;
using Microsoft.EntityFrameworkCore;

namespace Iryna501.A1Data.B4Repositories.R3EFCore
{
    public class C3UserAccessRepository : CBaseRepository<E3UserAccess>, I3UserAccessRepository
    {
        public C3UserAccessRepository(AppDbContext context) : base(context) { }

        public async Task<E3UserAccess?> GetByLoginAsync(string login)
        {
            return await _context.Accesses
                .Include(a => a.User)
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Login == login);
        }

        public async Task<IEnumerable<T3UserAccessDto>> GetAccessesByRoleAsync(string roleId)
        {
            return await _context.Accesses
                .Where(a => a.RoleId == roleId)
                .Select(a => new T3UserAccessDto
                {
                    AccessId = a.Id,
                    Login = a.Login,
                    UserId = a.UserId,
                    UserName = a.User.Name
                })
                .ToListAsync();
        }
    }
}

