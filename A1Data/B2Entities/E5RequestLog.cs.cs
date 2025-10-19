namespace Iryna501.A1Data.B2Entities
{
    public class E5RequestLog
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Уникальный идентификатор записи
        public DateTime Timestamp { get; set; }        // Время запроса
        public string? Url { get; set; }               // Адрес запроса (например, "/Home/Privacy")
        public string? Username { get; set; }          // Логин пользователя (если авторизован)
        public int StatusCode { get; set; }            // HTTP-статус ответа (например, 200, 404)
        public string? Method { get; set; }           // Метод запроса: GET, POST и т.д.
        public string? IpAddress { get; set; }        // IP-адрес клиента
        public int DurationMs { get; set; }           // Время выполнения запроса в миллисекундах
    }
}
