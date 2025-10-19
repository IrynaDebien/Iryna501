using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B4Repositories.R1Dapper;
using Iryna501.A1Data.B6DTOs;
using Microsoft.EntityFrameworkCore;


namespace Iryna501.A1Data.B4Repositories.R3EFCore
{
    public class C2UserRoleRepository : CBaseRepository<E2UserRole>, I2UserRoleRepository
    {
        public C2UserRoleRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<T2UserRoleDto>> GetUserRolesWithDetailsAsync()
        {
            var roles = await _context.Roles.ToListAsync();

            var result = new List<T2UserRoleDto>();

            foreach (var role in roles)
            {
                var accesses = await _context.Accesses
                    .Where(a => a.RoleId == role.Id)
                    .Select(a => new T3UserAccessDto
                    {
                        AccessId = a.Id,
                        Login = a.Login,
                        UserId = a.UserId,
                        UserName = a.User.Name
                    })
                    .ToListAsync();

                result.Add(new T2UserRoleDto
                {
                    RoleId = role.Id,
                    Description = role.Description,
                    Accesses = accesses
                });
            }

            return result;
        }
    }

}
