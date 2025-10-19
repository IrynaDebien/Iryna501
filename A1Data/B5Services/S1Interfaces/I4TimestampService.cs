using Iryna501.A1Data.B2Entities;


namespace Iryna501.A1Data.B5Services.S1Interfaces
{
    public interface I4TimestampService
    {
        long GetUnixSeconds();         // 10 цифр
        long GetUnixMilliseconds();    // 13 цифр
        DateTime GetEpochTime();
        void SaveCurrentTimestamp();
        void SaveLogin(Guid userId, string ipAddress, string userAgent);
        List<E4Timestamp> GetByUser(Guid userId);

    }
}

