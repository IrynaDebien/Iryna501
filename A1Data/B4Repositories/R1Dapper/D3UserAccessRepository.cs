using System.Data;
using Dapper;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B6DTOs;

namespace Iryna501.A1Data.B4Repositories.R1Dapper
{
    public class D3UserAccessRepository : I3UserAccessRepository
    {
        private readonly IDbConnection _connection;

        public D3UserAccessRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<E3UserAccess?> GetByLoginAsync(string login)
        {
            var sql = @"SELECT a.Id, a.Login, a.UserId, a.RoleId, a.Salt, a.Dk,
                               u.Id AS UserId, u.Name, u.Email, u.Birthdate, u.RegisteredAt, u.DeletedAt,
                               r.Id AS RoleId, r.Description, r.CanCreate, r.CanRead, r.CanUpdate, r.CanDelete
                        FROM Accesses a
                        JOIN Users u ON u.Id = a.UserId
                        JOIN Roles r ON r.Id = a.RoleId
                        WHERE a.Login = @Login";

            var result = await _connection.QueryAsync<E3UserAccess, E1User, E2UserRole, E3UserAccess>(
                sql,
                (access, user, role) =>
                {
                    access.User = user;
                    access.Role = role;
                    return access;
                },
                new { Login = login },
                splitOn: "UserId,RoleId"
            );

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<T3UserAccessDto>> GetAccessesByRoleAsync(string roleId)
        {
            var sql = @"SELECT a.Id AS AccessId, a.Login, a.UserId, u.Name AS UserName
                        FROM Accesses a
                        JOIN Users u ON u.Id = a.UserId
                        WHERE a.RoleId = @RoleId";

            return await _connection.QueryAsync<T3UserAccessDto>(sql, new { RoleId = roleId });
        }

        public async Task<IEnumerable<E3UserAccess>> GetAllAsync()
        {
            var sql = @"SELECT Id, Login, UserId, RoleId, Salt, Dk FROM Accesses";
            return await _connection.QueryAsync<E3UserAccess>(sql);
        }

        public async Task<E3UserAccess?> GetByIdAsync(Guid id)
        {
            var sql = @"SELECT Id, Login, UserId, RoleId, Salt, Dk FROM Accesses WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<E3UserAccess>(sql, new { Id = id });
        }

        public async Task AddAsync(E3UserAccess entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var sql = @"INSERT INTO Accesses (Id, Login, UserId, RoleId, Salt, Dk)
                        VALUES (@Id, @Login, @UserId, @RoleId, @Salt, @Dk)";

            await _connection.ExecuteAsync(sql, entity);
        }

        public async Task UpdateAsync(E3UserAccess entity)
        {
            var sql = @"UPDATE Accesses
                        SET Login = @Login, UserId = @UserId, RoleId = @RoleId, Salt = @Salt, Dk = @Dk
                        WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var sql = @"DELETE FROM Accesses WHERE Id = @Id";
            await _connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
