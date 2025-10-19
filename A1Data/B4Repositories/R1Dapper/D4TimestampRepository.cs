using Dapper;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using System.Data;

namespace Iryna501.A1Data.B4Repositories.R1Dapper
{
    public class D4TimestampRepository : I4TimestampRepository
    {
        private readonly IDbConnection _db;

        public D4TimestampRepository(IDbConnection db)
        {
            _db = db;
        }

        public void Save(E4Timestamp entity)
        {
            const string sql = @"
                INSERT INTO Timestamps (UnixSeconds, UnixMilliseconds, EpochTime)
                VALUES (@UnixSeconds, @UnixMilliseconds, @EpochTime)";

            _db.Execute(sql, entity);
        }

        public List<E4Timestamp> GetAll()
        {
            const string sql = "SELECT * FROM Timestamps ORDER BY Id DESC";
            return _db.Query<E4Timestamp>(sql).ToList();
        }
    }
}

