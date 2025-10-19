using System.Data;
using Dapper;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;


namespace Iryna501.A1Data.B4Repositories.R1Dapper
{
    public class D1UserRepository : I1UserRepository
    {
        private readonly IDbConnection _connection;

        public D1UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<E1User>> GetAllAsync()
        {
            var sql = @"SELECT Id, Name, Email, Birthdate, RegisteredAt, DeletedAt FROM Users";
            return await _connection.QueryAsync<E1User>(sql);
        }

        public async Task<E1User?> GetByIdAsync(Guid id)
        {
            var sql = @"SELECT Id, Name, Email, Birthdate, RegisteredAt, DeletedAt FROM Users WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<E1User>(sql, new { Id = id });
        }

        public async Task AddAsync(E1User entity)
        {
            var sql = @"INSERT INTO Users (Id, Name, Email, Birthdate, RegisteredAt, DeletedAt)
                        VALUES (@Id, @Name, @Email, @Birthdate, @RegisteredAt, @DeletedAt)";
            await _connection.ExecuteAsync(sql, entity);
        }

        public async Task UpdateAsync(E1User entity)
        {
            var sql = @"UPDATE Users
                SET Name = @Name,
                    Email = @Email,
                    Birthdate = @Birthdate,
                    DeletedAt = @DeletedAt
                WHERE Id = @Id";

            Console.WriteLine($"🧪 Обновление пользователя: {entity.Email} | DeletedAt: {entity.DeletedAt}");

            await _connection.ExecuteAsync(sql, new
            {
                entity.Id,
                entity.Name,
                entity.Email,
                entity.Birthdate,
                entity.DeletedAt
            });
        }


        public async Task DeleteAsync(Guid id)
        {
            var sql = @"DELETE FROM Users WHERE Id = @Id";
            await _connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<E1User>> GetWithDetailsAsync()
        {
            var sql = @"SELECT u.Id, u.Name, u.Email, u.Birthdate, u.RegisteredAt, u.DeletedAt
                        FROM Users u
                        LEFT JOIN Accesses a ON a.UserId = u.Id";

            return await _connection.QueryAsync<E1User>(sql);
        }

        public async Task<E1User?> GetByEmailAsync(string email)
        {
            var sql = @"SELECT Id, Name, Email, Birthdate, RegisteredAt, DeletedAt
                        FROM Users
                        WHERE LOWER(Email) = LOWER(@Email)";
            return await _connection.QueryFirstOrDefaultAsync<E1User>(sql, new { Email = email });
        }

        public async Task<E1User?> GetByIdWithAccessesAsync(Guid id)
        {
            var sql = @"
        SELECT 
            u.Id, u.Name, u.Email, u.Birthdate, u.RegisteredAt, u.DeletedAt,
            a.Id, a.UserId, a.RoleId,
            r.Id, r.Name, r.Description
        FROM Users u
        LEFT JOIN Accesses a ON a.UserId = u.Id
        LEFT JOIN Roles r ON r.Id = a.RoleId
        WHERE u.Id = @Id";

            var userDict = new Dictionary<Guid, E1User>();

            var result = await _connection.QueryAsync<E1User, E3UserAccess, E2UserRole, E1User>(
                sql,
                (user, access, role) =>
                {
                    if (!userDict.TryGetValue(user.Id, out var currentUser))
                    {
                        currentUser = user;
                        currentUser.Accesses = new List<E3UserAccess>();
                        userDict.Add(currentUser.Id, currentUser);
                    }

                    if (access != null)
                    {
                        access.Role = role;
                        currentUser.Accesses.Add(access);
                    }

                    return currentUser;
                },
                new { Id = id },
                splitOn: "Id,Id"
            );

            return result.FirstOrDefault();
        }

    }
}
