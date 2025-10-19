using Iryna501.A1Data.B2Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Iryna501.A1Data.B3EntityConfigurations
{
    public class C5RequestLogConfiguration : IEntityTypeConfiguration<E5RequestLog>
    {
        public void Configure(EntityTypeBuilder<E5RequestLog> builder)
        {
            builder.HasKey(r => r.Id); // Первичный ключ

            builder.Property(r => r.Url)
                   .HasMaxLength(512); // Ограничение длины URL

            builder.Property(r => r.Username)
                   .HasMaxLength(128); // Ограничение длины логина

            builder.Property(r => r.StatusCode)
                   .IsRequired(); // Статус обязателен

            builder.Property(r => r.Timestamp)
                   .IsRequired(); // Время запроса обязательно

            builder.Property(r => r.Method)
                    .HasMaxLength(16);

            builder.Property(r => r.IpAddress)
                   .HasMaxLength(64);

            builder.Property(r => r.DurationMs)
                   .IsRequired();

        }
    }
}
