using Iryna501.A1Data.B2Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Iryna501.A1Data.B3EntityConfigurations
{
    public class C4TimestampConfiguration : IEntityTypeConfiguration<E4Timestamp>
    {
        public void Configure(EntityTypeBuilder<E4Timestamp> builder)
        {
            builder.ToTable("Timestamps");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.UnixSeconds).IsRequired();
            builder.Property(t => t.UnixMilliseconds).IsRequired();
            builder.Property(t => t.EpochTime).IsRequired().HasColumnType("datetime");
            builder.Property(t => t.UserId).IsRequired();
            builder.Property(t => t.EventType).IsRequired().HasMaxLength(50);
            builder.Property(t => t.IpAddress).HasMaxLength(100);
            builder.Property(t => t.UserAgent).HasMaxLength(300);

        }
    }
}
