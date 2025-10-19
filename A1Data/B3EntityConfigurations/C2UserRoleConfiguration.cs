using Iryna501.A1Data.B2Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Iryna501.A1Data.B3EntityConfigurations
{
    public class C2UserRoleConfiguration : IEntityTypeConfiguration<E2UserRole>
    {
        public void Configure(EntityTypeBuilder<E2UserRole> builder)
        {
            builder.HasKey(r => r.Id);

            builder.HasData(
                new E2UserRole
                {
                    Id = "Admin",
                    Description = "System Administrator",
                    CanCreate = true,
                    CanRead = true,
                    CanUpdate = true,
                    CanDelete = true
                },
                new E2UserRole
                {
                    Id = "Guest",
                    Description = "Limited Access",
                    CanCreate = false,
                    CanRead = false,
                    CanUpdate = false,
                    CanDelete = false
                },
                new E2UserRole
                {
                    Id = "Editor",
                    Description = "Content Manager",
                    CanCreate = false,
                    CanRead = true,
                    CanUpdate = true,
                    CanDelete = true
                }
            );
        }
    }
}
