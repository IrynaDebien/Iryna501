using System.Data;
using Dapper;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B4Repositories.R1Dapper
{
    public class D2UserRoleRepository : I2UserRoleRepository
    {
        private readonly IDbConnection _connection;

        public D2UserRoleRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<E2UserRole>> GetAllAsync()
        {
            var sql = @"SELECT Id, Description, CanCreate, CanRead, CanUpdate, CanDelete FROM Roles";
            return await _connection.QueryAsync<E2UserRole>(sql);
        }

        public async Task<E2UserRole?> GetByIdAsync(Guid id)
        {
            var sql = @"SELECT Id, Description, CanCreate, CanRead, CanUpdate, CanDelete FROM Roles WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<E2UserRole>(sql, new { Id = id });
        }

        public async Task AddAsync(E2UserRole entity)
        {
            var sql = @"INSERT INTO Roles (Id, Description, CanCreate, CanRead, CanUpdate, CanDelete)
                        VALUES (@Id, @Description, @CanCreate, @CanRead, @CanUpdate, @CanDelete)";
            await _connection.ExecuteAsync(sql, entity);
        }

        public async Task UpdateAsync(E2UserRole entity)
        {
            var sql = @"UPDATE Roles
                        SET Description = @Description,
                            CanCreate = @CanCreate,
                            CanRead = @CanRead,
                            CanUpdate = @CanUpdate,
                            CanDelete = @CanDelete
                        WHERE Id = @Id";
            await _connection.ExecuteAsync(sql, entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var sql = @"DELETE FROM Roles WHERE Id = @Id";
            await _connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<T2UserRoleDto>> GetUserRolesWithDetailsAsync()
        {
            var sql = @"
                SELECT r.Id AS RoleId, r.Description,
                       a.Id AS AccessId, a.Login, a.UserId,
                       u.Name AS UserName
                FROM Roles r
                LEFT JOIN Accesses a ON a.RoleId = r.Id
                LEFT JOIN Users u ON u.Id = a.UserId
                ORDER BY r.Id";

            var roleMap = new Dictionary<string, T2UserRoleDto>();

            var result = await _connection.QueryAsync<T2UserRoleDto, T3UserAccessDto, T2UserRoleDto>(
                sql,
                (role, access) =>
                {
                    if (!roleMap.TryGetValue(role.RoleId, out var existingRole))
                    {
                        existingRole = role;
                        existingRole.Accesses = new List<T3UserAccessDto>();
                        roleMap[role.RoleId] = existingRole;
                    }

                    if (access != null && access.AccessId != Guid.Empty)
                    {
                        existingRole.Accesses.Add(access);
                    }

                    return existingRole;
                },
                splitOn: "AccessId"
            );

            return roleMap.Values;
        }
    }
}
