using Iryna501.A1Data.B2Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Iryna501.A1Data.B3EntityConfigurations
{
    public class C3UserAccessConfiguration : IEntityTypeConfiguration<E3UserAccess>
    {
        public void Configure(EntityTypeBuilder<E3UserAccess> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.Login).IsUnique();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Accesses)
                   .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Role)
                   .WithMany()
                   .HasForeignKey(x => x.RoleId);

            builder.HasData(new E3UserAccess
            {
                Id = Guid.Parse("EA3C7148-442E-4B59-BC85-F508B5C77BF8"),
                UserId = Guid.Parse("56CE3580-628A-41A1-A703-37E39BBAD5EC"),
                RoleId = "Admin",
                Login = "iryna@od.ua",
                Salt = "B2F4CD79-A47F-47E6-B303-30C1FC4B4B33",
                Dk = "B7BDD2E343436510D9A81FD6F28C17E40BED4A77"
            });
        }
    }

}
