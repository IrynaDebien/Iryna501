namespace Iryna501.A1Data.B6DTOs
{
    public class T3UserAccessDto
    {
        public Guid AccessId { get; set; }           // Идентификатор доступа
        public string Login { get; set; } = string.Empty;
        public Guid UserId { get; set; }             // Идентификатор пользователя
        public string UserName { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty; // Можно добавить, если нужно описание роли
    }
}

