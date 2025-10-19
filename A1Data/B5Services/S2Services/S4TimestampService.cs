using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B4Repositories.R3EfCore;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B5Services.S2Services
{
    public class S4TimestampService : I4TimestampService
    {
        private readonly I4TimestampRepository _repo;

        public S4TimestampService(I4TimestampRepository repo)
        {
            _repo = repo;
        }

        public long GetUnixSeconds() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public long GetUnixMilliseconds() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        public DateTime GetEpochTime() => DateTime.UtcNow;

        public void SaveCurrentTimestamp()
        {
            var entity = new E4Timestamp
            {
                UserId = Guid.Empty, // или другой системный идентификатор
                EventType = "System",
                IpAddress = "unknown",
                UserAgent = "system",
                UnixSeconds = GetUnixSeconds(),
                UnixMilliseconds = GetUnixMilliseconds(),
                EpochTime = GetEpochTime()
            };
            _repo.Save(entity);
        }


        public void SaveLogin(Guid userId, string ipAddress, string userAgent)
        {
            var entity = new E4Timestamp
            {
                UserId = userId,
                EventType = "Login",
                IpAddress = ipAddress,
                UserAgent = userAgent,
                UnixSeconds = GetUnixSeconds(),
                UnixMilliseconds = GetUnixMilliseconds(),
                EpochTime = GetEpochTime()
            };
            _repo.Save(entity);
        }

        public List<E4Timestamp> GetByUser(Guid userId)
        {
            return _repo.GetAll().Where(t => t.UserId == userId).ToList();
        }
    }
}
