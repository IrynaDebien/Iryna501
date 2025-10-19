namespace Iryna501.A1Data.B2Entities
{
    public class E4Timestamp
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }           // ✅ Кто вошёл
        public required string EventType { get; set; }      // ✅ Тип события: "Login"
        public required string IpAddress { get; set; }      // ✅ Безопасность
        public required string UserAgent { get; set; }      // ✅ Браузер/устройство

        public long UnixSeconds { get; set; }
        public long UnixMilliseconds { get; set; }
        public DateTime EpochTime { get; set; }
    }
}
