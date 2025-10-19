namespace Iryna501.A1Data.B6DTOs
{
    public class T5LogDto
    {
        public DateTime Timestamp { get; set; }
        public string? Url { get; set; }
        public string? Username { get; set; }
        public int StatusCode { get; set; }
        public string? Method { get; set; }
        public string? IpAddress { get; set; }
        public int DurationMs { get; set; }

        public string TimestampFormatted => Timestamp.ToString("dd.MM.yyyy HH:mm:ss");

        public string StatusLabel => StatusCode switch
        {
            >= 500 => "Ошибка сервера",
            >= 400 => "Ошибка клиента",
            >= 300 => "Редирект",
            >= 200 => "Успешно",
            _ => "Неизвестно"
        };

        public string DurationCategory => DurationMs switch
        {
            < 100 => "Мгновенно",
            < 500 => "Быстро",
            < 1000 => "Средне",
            _ => "Медленно"
        };
    }
}

