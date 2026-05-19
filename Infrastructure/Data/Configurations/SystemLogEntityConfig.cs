using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using XcmTriple.Core.Entities;

namespace XcmTriple.Infrastructure.Data.Configurations;

public class SystemLogEntityConfig : IEntityTypeConfiguration<SystemLog>
{
    public void Configure(EntityTypeBuilder<SystemLog> builder)
    {
        builder.ToTable("SystemLogs");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Action).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Details).HasMaxLength(2000);
        builder.HasIndex(s => s.Timestamp);
        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}