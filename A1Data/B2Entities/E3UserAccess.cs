namespace Iryna501.A1Data.B2Entities
{
    public class E3UserAccess
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string RoleId { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Salt { get; set; } = null!;
        public string Dk { get; set; } = null!;

        public E1User User { get; set; } = null!;
        public E2UserRole Role { get; set; } = null!;
    }

}
