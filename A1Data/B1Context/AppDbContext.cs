using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B3EntityConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Iryna501.A1Data.B1Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<E1User> Users { get; set; } = null!;
        public DbSet<E2UserRole> Roles { get; set; } = null!;
        public DbSet<E3UserAccess> Accesses { get; set; } = null!;
        public DbSet<E4Timestamp> Timestamps { get; set; }
        public DbSet<E5RequestLog> RequestLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new C1UserConfiguration());
            modelBuilder.ApplyConfiguration(new C2UserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new C3UserAccessConfiguration());
            modelBuilder.ApplyConfiguration(new C4TimestampConfiguration());
            modelBuilder.ApplyConfiguration(new C5RequestLogConfiguration());


        }
    }
}
