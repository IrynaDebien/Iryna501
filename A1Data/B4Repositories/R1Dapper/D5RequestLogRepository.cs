using Dapper;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using System.Data;

namespace Iryna501.A1Data.B4Repositories.R1Dapper
{
    public class D5RequestLogRepository : I5RequestLogService
    {
        private readonly IDbConnection _db;

        public D5RequestLogRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task SaveAsync(E5RequestLog log)
        {
            const string sql = @"
                INSERT INTO RequestLogs (Id, Timestamp, Url, Username, StatusCode, Method, IpAddress, DurationMs)
                VALUES (@Id, @Timestamp, @Url, @Username, @StatusCode, @Method, @IpAddress, @DurationMs)";

            await _db.ExecuteAsync(sql, log);
        }
    }
}

