namespace Iryna501.A1Data.B6DTOs
{
    public class T2UserRoleDto
    {
        public string RoleId { get; set; } = null!;
        public string Description { get; set; } = null!;
        public List<T3UserAccessDto> Accesses { get; set; } = new();
    }
}
