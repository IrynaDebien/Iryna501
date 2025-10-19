using Iryna501.A1Data.B2Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Iryna501.A1Data.B3EntityConfigurations
{
    public class C1UserConfiguration : IEntityTypeConfiguration<E1User>
    {
        public void Configure(EntityTypeBuilder<E1User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name).IsRequired();
            builder.Property(u => u.Email).IsRequired();
            builder.Property(u => u.Birthdate).IsRequired(false);
            builder.Property(u => u.RegisteredAt).IsRequired();
            builder.Property(u => u.DeletedAt).IsRequired(false);

            builder.HasData(new E1User
            {
                Id = Guid.Parse("56CE3580-628A-41A1-A703-37E39BBAD5EC"),
                Name = "Iryna",
                Email = "iryna@od.ua",
                Birthdate = new DateTime(1977, 2, 28),
                RegisteredAt = new DateTime(2025, 9, 26, 22, 10, 0, DateTimeKind.Utc)
            });
        }
    }

}