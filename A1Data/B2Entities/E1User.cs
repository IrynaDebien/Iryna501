namespace Iryna501.A1Data.B2Entities
{
    public class E1User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime? Birthdate { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public List<E3UserAccess> Accesses { get; set; } = new();
        // 🔧 Вычисляемое свойство

    }
}

